using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuVolumeControl : MonoBehaviour
{
    [Header("UI引用")]
    [SerializeField] private GameObject volumePanel;        // 音量面板
    [SerializeField] private Button volumeButton;          // 音量按钮
    
    [Header("音量控制")]
    [SerializeField] private Slider menuMusicSlider;       // 菜单音乐滑块
    [SerializeField] private TextMeshProUGUI menuMusicText; // 菜单音乐显示
    [SerializeField] private Slider sfxSlider;             // 音效滑块
    [SerializeField] private TextMeshProUGUI sfxText;      // 音效显示
    
    [Header("控制按钮")]
    [SerializeField] private Button closeButton;           // 关闭按钮
    [SerializeField] private Button resetButton;           // 重置按钮
    
    void Start()
    {
        // 初始化面板
        if (volumePanel != null) volumePanel.SetActive(false);
        
        // 设置按钮
        SetupButtons();
        
        // 初始化滑块
        SetupSliders();
    }
    
    void SetupButtons()
    {
        // 音量按钮
        if (volumeButton != null)
        {
            volumeButton.onClick.AddListener(() => {
                AudioManager.Instance.PlayButtonClick();
                ToggleVolumePanel();
            });
        }
        
        // 关闭按钮
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(() => {
                AudioManager.Instance.PlayButtonClick();
                ClosePanel();
            });
        }
        
        // 重置按钮
        if (resetButton != null)
        {
            resetButton.onClick.AddListener(() => {
                AudioManager.Instance.PlayButtonClick();
                ResetVolume();
            });
        }
    }
    
    void SetupSliders()
    {
        // 菜单音乐滑块
        if (menuMusicSlider != null)
        {
            menuMusicSlider.value = AudioManager.Instance.GetMenuMusicVolume();
            menuMusicSlider.onValueChanged.AddListener(OnMenuMusicChanged);
            UpdateMenuMusicText();
        }
        
        // 音效滑块
        if (sfxSlider != null)
        {
            sfxSlider.value = AudioManager.Instance.GetSFXVolume();
            sfxSlider.onValueChanged.AddListener(OnSFXChanged);
            UpdateSFXText();
        }
    }
    
    void ToggleVolumePanel()
    {
        if (volumePanel != null)
        {
            volumePanel.SetActive(!volumePanel.activeSelf);
        }
    }
    
    void ClosePanel()
    {
        if (volumePanel != null)
        {
            volumePanel.SetActive(false);
        }
    }
    
    void OnMenuMusicChanged(float value)
    {
        AudioManager.Instance.SetMenuMusicVolume(value);
        UpdateMenuMusicText();
    }
    
    void OnSFXChanged(float value)
    {
        AudioManager.Instance.SetSFXVolume(value);
        UpdateSFXText();
    }
    
    void UpdateMenuMusicText()
    {
        if (menuMusicText != null && menuMusicSlider != null)
        {
            int percent = Mathf.RoundToInt(menuMusicSlider.value * 100);
            menuMusicText.text = $"菜单音乐: {percent}%";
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
    
    void ResetVolume()
    {
        AudioManager.Instance.ResetVolume();
        
        // 更新滑块
        if (menuMusicSlider != null)
            menuMusicSlider.value = AudioManager.Instance.GetMenuMusicVolume();
        if (sfxSlider != null)
            sfxSlider.value = AudioManager.Instance.GetSFXVolume();
        
        // 更新文本
        UpdateMenuMusicText();
        UpdateSFXText();
    }
    
    // ESC键关闭面板
    void Update()
    {
        if (volumePanel != null && volumePanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePanel();
        }
    }
}