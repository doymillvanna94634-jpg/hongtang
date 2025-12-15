using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameVolumeControl : MonoBehaviour
{
    [Header("UI引用")]
    [SerializeField] private GameObject volumePanel;        // 音量面板
    [SerializeField] private Button volumeButton;          // 音量按钮（点击这个显示面板）
    
    [Header("音量控制")]
    [SerializeField] private Slider gameMusicSlider;       // 游戏音乐滑块
    [SerializeField] private TextMeshProUGUI gameMusicText; // 游戏音乐显示
    [SerializeField] private Slider sfxSlider;             // 音效滑块
    [SerializeField] private TextMeshProUGUI sfxText;      // 音效显示
    
    [Header("控制按钮")]
    [SerializeField] private Button closeButton;           // 关闭按钮
    [SerializeField] private Button backToMenuButton;      // 返回菜单按钮

    [Header("退出按钮")]
    [SerializeField] private Button exitGameButton; // 在游戏场景中直接退出的按钮
    
    void Start()
    {
        // 初始化面板 - 开始时隐藏
        if (volumePanel != null)
        {
            volumePanel.SetActive(false);
        }
        // 设置按钮事件
        SetupButtons();
        
        // 初始化滑块（从AudioManager获取当前值）
        SetupSliders();

        if (exitGameButton != null)
        {
            exitGameButton.onClick.AddListener(() => {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayButtonClick();
                ExitGame();
            });
        }
    }

    void ExitGame()
    {
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    
    void SetupButtons()
    {
        // 音量按钮 - 点击显示/隐藏音量面板
        if (volumeButton != null)
        {
            volumeButton.onClick.AddListener(() => {
                // 播放点击音效
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayButtonClick();
                }
                
                // 切换面板显示状态
                ToggleVolumePanel();
            });
        }
        
        // 关闭按钮 - 关闭音量面板
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(() => {
                // 播放点击音效
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayButtonClick();
                }
                
                // 关闭面板并恢复游戏
                CloseVolumePanel();
            });
        }
        
        // 返回菜单按钮
        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.AddListener(() => {
                // 播放点击音效
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayButtonClick();
                }
                
                // 返回主菜单
                ReturnToMainMenu();
            });
        }
    }
    
    void SetupSliders()
    {
        // 初始化游戏音乐滑块
        if (gameMusicSlider != null)
        {
            // 从AudioManager获取当前值
            if (AudioManager.Instance != null)
            {
                gameMusicSlider.value = AudioManager.Instance.GetGameMusicVolume();
            }
            
            // 绑定值改变事件
            gameMusicSlider.onValueChanged.AddListener(OnGameMusicVolumeChanged);
            
            // 更新显示文字
            UpdateGameMusicText();
        }
        
        // 初始化音效滑块
        if (sfxSlider != null)
        {
            // 从AudioManager获取当前值
            if (AudioManager.Instance != null)
            {
                sfxSlider.value = AudioManager.Instance.GetSFXVolume();
            }
            
            // 绑定值改变事件
            sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            
            // 更新显示文字
            UpdateSFXText();
        }
    }
    
    void ToggleVolumePanel()
    {
        if (volumePanel != null)
        {
            bool isOpening = !volumePanel.activeSelf;
            
            // 显示或隐藏面板
            volumePanel.SetActive(isOpening);
            
            // 暂停或恢复游戏
            Time.timeScale = isOpening ? 0f : 1f;
            
            // 如果打开面板，刷新滑块值为当前音量
            if (isOpening)
            {
                RefreshSliderValues();
            }

        }
    }
    
    void CloseVolumePanel()
    {
        if (volumePanel != null && volumePanel.activeSelf)
        {
            volumePanel.SetActive(false);
            Time.timeScale = 1f; // 恢复游戏时间

        }
    }
    
    void ReturnToMainMenu()
    {
        // 恢复游戏时间
        Time.timeScale = 1f;
        
        // 返回主菜单场景（索引0）
        SceneManager.LoadScene(0);
    }
    
    void OnGameMusicVolumeChanged(float value)
    {
        // 设置游戏音乐音量
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetGameMusicVolume(value);
        }
        
        // 更新显示文字
        UpdateGameMusicText();
    }
    
    void OnSFXVolumeChanged(float value)
    {
        // 设置音效音量
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(value);
        }
        
        // 更新显示文字
        UpdateSFXText();
    }
    
    void UpdateGameMusicText()
    {
        if (gameMusicText != null && gameMusicSlider != null)
        {
            int percent = Mathf.RoundToInt(gameMusicSlider.value * 100);
            gameMusicText.text = $"游戏音乐: {percent}%";
        }
    }
    
    void UpdateSFXText()
    {
        if (sfxText != null && sfxSlider != null)
        {
            int percent = Mathf.RoundToInt(sfxSlider.value * 100);
            sfxText.text = $"游戏音效: {percent}%";
        }
    }
    
    void RefreshSliderValues()
    {
        // 刷新滑块值为当前音量
        if (AudioManager.Instance != null)
        {
            if (gameMusicSlider != null)
            {
                gameMusicSlider.value = AudioManager.Instance.GetGameMusicVolume();
            }
            
            if (sfxSlider != null)
            {
                sfxSlider.value = AudioManager.Instance.GetSFXVolume();
            }
        }
        
        // 更新显示文字
        UpdateGameMusicText();
        UpdateSFXText();
    }
    
    // 可选：仍然保留ESC键关闭面板的功能（不打开）
    void Update()
    {
        // ESC键只用于关闭面板，不用于打开
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (volumePanel != null && volumePanel.activeSelf)
            {
                CloseVolumePanel();
            }
        }
    }
}