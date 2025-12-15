using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("音频源")]
    [SerializeField] private AudioSource musicSource;      // 背景音乐
    [SerializeField] private AudioSource sfxSource;        // 音效
    
    [Header("背景音乐")]
    [SerializeField] private AudioClip mainMenuMusic;      // 主菜单音乐
    [SerializeField] private AudioClip gameMusic;          // 游戏音乐
    
    [Header("音效")]
    [SerializeField] private AudioClip buttonClickSound;   // 按钮点击音效
    
    [Header("默认音量")]
    [Range(0f, 1f)]
    [SerializeField] private float defaultMenuMusicVolume = 0.7f;
    [Range(0f, 1f)]
    [SerializeField] private float defaultGameMusicVolume = 0.6f;
    [Range(0f, 1f)]
    [SerializeField] private float defaultSFXVolume = 0.8f;
    
    // 当前音量
    private float menuMusicVolume;
    private float gameMusicVolume;
    private float sfxVolume;
    
    // 当前音乐类型
    private enum MusicType { Menu, Game }
    private MusicType currentMusicType = MusicType.Menu;
    
    void Awake()
    {
        // 单例模式
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void Initialize()
    {
        // 加载音量设置
        LoadVolume();
        
        // 初始化音频源
        if (musicSource != null)
        {
            musicSource.loop = true;
            UpdateMusicVolume();
        }
        
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
        
        // 播放初始音乐
        if (SceneManager.GetActiveScene().name.Contains("Menu") && mainMenuMusic != null)
        {
            PlayMenuMusic();
        }
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 自动切换音乐
        string sceneName = scene.name;
        
        if (sceneName.Contains("Menu"))
        {
            PlayMenuMusic();
        }
        else if (sceneName.Contains("Game") || sceneName.Contains("Sugar"))
        {
            PlayGameMusic();
        }
    }
    
    // === 音乐播放 ===
    public void PlayMenuMusic()
    {
        if (musicSource == null || mainMenuMusic == null) return;
        
        currentMusicType = MusicType.Menu;
        musicSource.clip = mainMenuMusic;
        musicSource.volume = menuMusicVolume;
        musicSource.Play();
    }
    
    public void PlayGameMusic()
    {
        if (musicSource == null || gameMusic == null) return;
        
        currentMusicType = MusicType.Game;
        musicSource.clip = gameMusic;
        musicSource.volume = gameMusicVolume;
        musicSource.Play();
    }
    
    // === 音效播放 ===
    public void PlayButtonClick()
    {
        if (sfxSource != null && buttonClickSound != null)
        {
            sfxSource.PlayOneShot(buttonClickSound);
        }
    }
    
    // === 音量控制 ===
    public void SetMenuMusicVolume(float volume)
    {
        menuMusicVolume = Mathf.Clamp01(volume);
        if (currentMusicType == MusicType.Menu && musicSource != null)
        {
            musicSource.volume = menuMusicVolume;
        }
        SaveVolume();
    }
    
    public void SetGameMusicVolume(float volume)
    {
        gameMusicVolume = Mathf.Clamp01(volume);
        if (currentMusicType == MusicType.Game && musicSource != null)
        {
            musicSource.volume = gameMusicVolume;
        }
        SaveVolume();
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
        SaveVolume();
    }
    
    // === 获取音量 ===
    public float GetMenuMusicVolume() => menuMusicVolume;
    public float GetGameMusicVolume() => gameMusicVolume;
    public float GetSFXVolume() => sfxVolume;
    
    // === 音量更新 ===
    void UpdateMusicVolume()
    {
        if (musicSource != null)
        {
            musicSource.volume = currentMusicType == MusicType.Menu ? menuMusicVolume : gameMusicVolume;
        }
    }
    
    // === 音量保存/加载 ===
    void LoadVolume()
    {
        menuMusicVolume = PlayerPrefs.GetFloat("MenuMusicVolume", defaultMenuMusicVolume);
        gameMusicVolume = PlayerPrefs.GetFloat("GameMusicVolume", defaultGameMusicVolume);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", defaultSFXVolume);
    }
    
    void SaveVolume()
    {
        PlayerPrefs.SetFloat("MenuMusicVolume", menuMusicVolume);
        PlayerPrefs.SetFloat("GameMusicVolume", gameMusicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.Save();
    }
    
    // === 重置音量 ===
    public void ResetVolume()
    {
        SetMenuMusicVolume(defaultMenuMusicVolume);
        SetGameMusicVolume(defaultGameMusicVolume);
        SetSFXVolume(defaultSFXVolume);
    }
}