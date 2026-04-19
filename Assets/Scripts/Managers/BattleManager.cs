using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BattleState
{
    Start = 0,
    PlayerChoice = 1,
    EnemyChoice = 2,
    Executing = 3,
    Won = 4,
    Lost = 5
}

public class BattleAction
{
    public Unit actor;
    public Unit target;
    public SkillInstance skillInstance;
}

public class BattleManager : Singleton<BattleManager>
{
    public BattleState state;
    public const bool IS_PLAYER_UNIT = true;

    [Header("Battle Positions")]
    public Transform allyPos;  // Vị trí đứng của phe ta
    public Transform enemyPos; // Vị trí đứng của địch
    public Transform vfxPos;

    [Header("Team Setup (Data)")]
    public List<UnitSO> playerTeamData; // Danh sách quái phe mình
    public List<UnitSO> enemyTeamData;  // Danh sách quái phe địch

    [Header("UI Unit Info")]
    [SerializeField] private UI_UnitInfo playerInfoUI;
    [SerializeField] private UI_UnitInfo enemyInfoUI;
    [SerializeField] private UI_EndPopup endPopup;

    [Header("Player Info")]
    [SerializeField] private PlayerWalletSO wallet;

    private Unit activePlayerUnit;
    private Unit activeEnemyUnit;

    private int currentPlayerIndex = 0;
    private int currentEnemyIndex = 0;

    private BattleAction playerAction;
    private BattleAction enemyAction;

    [SerializeField] private CanvasGroup skillCanvasGroup;
    private Coroutine fadeCoroutine;
    [SerializeField] private float fadeInDuration = 0.6f;
    [SerializeField] private float fadeOutDuration = 0.2f;
    [SerializeField] private float delayBeforeIn = 0.3f;


    [SerializeField] private UI_Skill uiSkill_1;
    [SerializeField] private UI_Skill uiSkill_2;
    [SerializeField] private UI_Skill uiSkill_3;

    void Start()
    {
        Time.timeScale = 1f;
        state = BattleState.Start;
        StartCoroutine(SetupBattle());
    }

    IEnumerator SetupBattle()
    {
        SpawnUnit(IS_PLAYER_UNIT, currentPlayerIndex);
        SpawnUnit(!IS_PLAYER_UNIT, currentEnemyIndex);

        Debug.Log($"Battle begins: {activePlayerUnit.UnitName} vs {activeEnemyUnit.UnitName}");
        yield return new WaitForSeconds(1f);

        state = BattleState.PlayerChoice;
        PlayerTurn();
    }

    void SpawnUnit(bool isPlayerTeam, int index)
    {
        if (isPlayerTeam)
        {
            UnitSO data = playerTeamData[index];
            activePlayerUnit = Instantiate(data.Prefab, allyPos.position, allyPos.rotation);
            activePlayerUnit.InitializeUnit(data);

            playerInfoUI.SetupUI(activePlayerUnit);

            uiSkill_1.SetupSkillUI(activePlayerUnit.CurrentSkills[0], 0);
            uiSkill_2.SetupSkillUI(activePlayerUnit.CurrentSkills[1], 1);
            uiSkill_3.SetupSkillUI(activePlayerUnit.CurrentSkills[2], 2);
        }
        else
        {
            UnitSO data = enemyTeamData[index];
            activeEnemyUnit = Instantiate(data.Prefab, enemyPos.position, enemyPos.rotation);
            activeEnemyUnit.InitializeUnit(data);
            enemyInfoUI.SetupUI(activeEnemyUnit);
        }
    }

    private void UpdatePlayerSkillUI()
    {
        uiSkill_1.UpdatePPUI();
        uiSkill_2.UpdatePPUI();
        uiSkill_3.UpdatePPUI();
    }

    private void ToggleSkillPanel(bool isShow)
    {
        if (skillCanvasGroup == null) return;

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);

        float targetAlpha = isShow ? 1 : 0;
        float duration = isShow ? fadeInDuration : fadeOutDuration;
        float delay = isShow ? delayBeforeIn : 0f;

        fadeCoroutine = StartCoroutine(FadeCanvasGroup(skillCanvasGroup, targetAlpha, duration, delay));

        skillCanvasGroup.interactable = isShow;
        skillCanvasGroup.blocksRaycasts = isShow;
    }

    IEnumerator FadeCanvasGroup(CanvasGroup cg, float targetAlpha, float duration, float delay)
    {
        if (delay > 0) yield return new WaitForSeconds(delay);

        float startAlpha = cg.alpha;
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            t = t * t * (3f - 2f * t);
            cg.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }

        cg.alpha = targetAlpha;
    }

    public void SelectSkillFromUI(int skillIndex)
    {
        ToggleSkillPanel(false);
        OnPlayerSelectSkill(skillIndex);
    }

    void PlayerTurn()
    {
        ToggleSkillPanel(true);
    }

    // Called when the player clicks a skill button on the UI
    public void OnPlayerSelectSkill(int skillIndex)
    {
        if (state != BattleState.PlayerChoice) return;

        SkillInstance selectedSkill = activePlayerUnit.CurrentSkills[skillIndex];

        // Check if the skill has remaining uses (PP)
        if (selectedSkill.currentQuantity <= 0)
        {
            Debug.Log("This skill has no remaining uses!");
            return; // Prevent selection, wait for another choice
        }

        playerAction = new BattleAction { actor = activePlayerUnit, target = activeEnemyUnit, skillInstance = selectedSkill };

        state = BattleState.EnemyChoice;
        StartCoroutine(EnemyTurn());
    }

    IEnumerator EnemyTurn()
    {
        Debug.Log("Enemy is thinking...");
        yield return new WaitForSeconds(0.5f); // Simulate AI thinking time

        // Simple AI: Filter skills that have remaining uses
        List<SkillInstance> availableEnemySkills = activeEnemyUnit.CurrentSkills.FindAll(s => s.currentQuantity > 0);

        if (availableEnemySkills.Count > 0)
        {
            int randomIndex = Random.Range(0, availableEnemySkills.Count);
            enemyAction = new BattleAction { actor = activeEnemyUnit, target = activePlayerUnit, skillInstance = availableEnemySkills[randomIndex] };
        }
        else
        {
            // If AI has no skills left -> Must use Struggle (fallback skill)
            Debug.Log("Enemy has no skills left to use!");
            // Handle Struggle logic here later
        }

        state = BattleState.Executing;
        StartCoroutine(ResolveTurn());
    }

    IEnumerator ResolveTurn()
    {
        List<BattleAction> actionQueue = new List<BattleAction> { playerAction, enemyAction };

        // Sort actions by Priority first, then Speed
        actionQueue.Sort((a, b) =>
        {
            // Null checks for fallback safety
            if (a == null && b == null) return 0;
            if (a == null) return 1;
            if (b == null) return -1;

            // 1. Compare Priority
            int priorityCompare = b.skillInstance.baseSkill.priority.CompareTo(a.skillInstance.baseSkill.priority);
            if (priorityCompare != 0) return priorityCompare;

            // 2. Compare Speed
            int speedCompare = b.actor.Speed.CompareTo(a.actor.Speed);
            if (speedCompare != 0) return speedCompare;

            // 3. If tied, choose Ally
            return 1;
        });

        // Execute each action in the sorted queue
        foreach (BattleAction action in actionQueue)
        {
            if (action == null) continue;
            if (action.actor.CurrentHP <= 0) continue; // Skip if the actor is already dead

            // Deduct skill quantity (PP)
            action.skillInstance.currentQuantity--;

            if (action.actor == activePlayerUnit)
            {
                UpdatePlayerSkillUI();
            }

            float vfxDurationOffset = action.skillInstance.baseSkill.skillType != SkillType.Ultimate ? 0.7f : 0.3f;

            float attackDuration = action.actor.PlayAnimation("Attack");
            yield return new WaitForSeconds(attackDuration * vfxDurationOffset);

            if (action.skillInstance.baseSkill.vfxPrefab != null)
            {
                GameObject[] vfxPos = GameObject.FindGameObjectsWithTag("VFXSocket");
                if (vfxPos.Length > 0)
                {
                    GameObject vfxObj;
                    if(action.skillInstance.baseSkill.skillType != SkillType.Ultimate)
                    {
                        // Not clean code, but nvm, we have no time and these units are never change their position
                        Vector3 hardCodeRot = new Vector3(0, -134, 0);
                        Quaternion rotation = Quaternion.Euler(hardCodeRot);
                        vfxObj = Instantiate(action.skillInstance.baseSkill.vfxPrefab, vfxPos[0].transform.position, rotation);
                    }
                    else
                    { 
                        vfxObj = Instantiate(action.skillInstance.baseSkill.vfxPrefab, action.target.transform.position, Quaternion.identity);   
                    }
                    
                    yield return new WaitForSeconds(action.skillInstance.baseSkill.vfxDuration);
                    Destroy(vfxObj);
                }
            }
            else
            {
                yield return new WaitForSeconds(0.5f);
            }

            // Apply damage
            float hitDuration = action.target.PlayAnimation("Hit");
            yield return new WaitForSeconds(hitDuration * 0.3f);

            // if (action.target == activePlayerUnit)
            //     action.target.transform.position = allyPos.position;
            // else
            //     action.target.transform.position = enemyPos.position;

            bool isDead = action.target.TakeDamage(GetDamage(action.actor, action.skillInstance.baseSkill.power));

            if (action.target == activePlayerUnit)
            {
                playerInfoUI.UpdateHP(activePlayerUnit.CurrentHP, activePlayerUnit.MaxHP);
            }
            else if (action.target == activeEnemyUnit)
            {
                enemyInfoUI.UpdateHP(activeEnemyUnit.CurrentHP, activeEnemyUnit.MaxHP);
            }

            yield return new WaitForSeconds(2f);

            if (isDead)
            {
                Debug.Log($"{action.target.UnitName} fainted!");

                Destroy(action.target.gameObject);
                yield return new WaitForSeconds(1f);

                bool isPlayerDead = action.target == activePlayerUnit;

                if (isPlayerDead)
                {
                    currentPlayerIndex++;
                    if (currentPlayerIndex < playerTeamData.Count)
                    {
                        SpawnUnit(IS_PLAYER_UNIT, currentPlayerIndex);
                        Debug.Log($"Go, {activePlayerUnit.UnitName}!");
                    }
                    else
                    {
                        EndBattle(BattleState.Lost);
                        yield break;
                    }
                }
                else
                {
                    currentEnemyIndex++;
                    if (currentEnemyIndex < enemyTeamData.Count)
                    {
                        SpawnUnit(!IS_PLAYER_UNIT, currentEnemyIndex);
                        Debug.Log($"Enemy sent out {activeEnemyUnit.UnitName}!");
                    }
                    else
                    {
                        EndBattle(BattleState.Won);
                        yield break;
                    }
                }

                yield return new WaitForSeconds(1f);
            }
        }

        // Turn ends, back to player
        state = BattleState.PlayerChoice;
        PlayerTurn();
    }

    void TryHandleVFX()
    {
        
    }

    int GetDamage(Unit damageDealer, float dmgMultiple)
    {
        return Mathf.RoundToInt(damageDealer.Attack * dmgMultiple);
    }

    void EndBattle(BattleState finalState)
    {
        state = finalState;
        bool isWin = state == BattleState.Won;
        wallet.AddGold(isWin);
        endPopup.Show(isWin);
    }
}
