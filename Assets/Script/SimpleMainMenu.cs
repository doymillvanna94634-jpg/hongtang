using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SimpleMainMenu : MonoBehaviour
{
    [Header("按钮引用")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button exitButton;
    
    [Header("场景设置")]
    [SerializeField] private int gameSceneIndex = 1; // 游戏场景的Build索引
    
    void Start()
    {
        // 验证场景
        ValidateScene();
        
        // 设置按钮
        SetupButtons();
    }
    
    void ValidateScene()
    {
        if (gameSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            if (startButton != null) startButton.interactable = false;
        }
    }
    
    void SetupButtons()
    {
        // 开始按钮
        if (startButton != null)
        {
            startButton.onClick.AddListener(() => {
                AudioManager.Instance.PlayButtonClick();
                SceneManager.LoadScene(gameSceneIndex);
            });
        }
        
        // 退出按钮
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(() => {
                AudioManager.Instance.PlayButtonClick();
                QuitGame();
            });
        }
    }
    
    void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}