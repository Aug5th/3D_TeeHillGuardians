using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI_EndPopup : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Image resultImage;
    [SerializeField] private Sprite winSprite;
    [SerializeField] private Sprite loseSprite;
    
    [Header("Buttons")]
    [SerializeField] private Button btnHome;
    [SerializeField] private Button btnReplay;

    private void Awake()
    {
        btnHome.onClick.AddListener(GoToHome);
        btnReplay.onClick.AddListener(ReplayGame);
    }

    public void Show(bool isWin)
    {
        gameObject.SetActive(true);
        
        resultImage.sprite = isWin ? winSprite : loseSprite;

        Time.timeScale = 0f; 
    }

    private void GoToHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("ChooseLevel");
    }

    private void ReplayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
