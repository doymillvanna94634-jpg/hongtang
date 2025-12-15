
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.IO;

public class SimpleChatController : MonoBehaviour
{
    [Header("UI引用")]
    public GameObject chatPanel;
    public Button toggleButton;
    public Transform messageContainer;
    public GameObject messagePrefab;
    
    [Header("对话设置")]
    public float messageDelay = 1.5f;
    public bool autoPlay = true;
    
    // 对话阶段类
    [System.Serializable]
    public class DialoguePhase
    {
        public string phaseName;
        public List<string> messages;
        public bool isCompleted = false;
        public int requiredProgress = 0;
    }
    
    [Header("对话阶段配置")]
    public List<DialoguePhase> dialoguePhases = new List<DialoguePhase>();
    
    // 当前会话的历史（只在本次游戏运行中保存）
    private List<ChatMessage> currentSessionMessages = new List<ChatMessage>();
    private int gameProgress = 0;
    private List<string> completedPhases = new List<string>();
    
    [System.Serializable]
    private class ChatMessage
    {
        public string text;
        public bool isPlayer;
        public string phaseName;
    }
    
    private bool isChatOpen = false;
    private bool isAutoPlaying = false;
    private GameObject currentChoicePanel;
    private DialoguePhase currentPhase;
    private int currentPhaseMessageIndex = 0;
    
    void Start()
    {
        
        // 检查引用
        if (chatPanel == null) Debug.LogError("chatPanel 为空！");
        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(ToggleChat);
        }
        else
        {
            Debug.LogError("toggleButton 为空！");
        }
        if (messageContainer == null) Debug.LogError("messageContainer 为空！");
        if (messagePrefab == null) Debug.LogError("messagePrefab 为空！");
        
        // 初始化默认对话阶段
        InitializeDefaultPhases();
        
        // 开始时隐藏聊天面板
        chatPanel.SetActive(false);
        isChatOpen = false;
        UpdateButtonText();
        
    }
    
    void InitializeDefaultPhases()
    {
        if (dialoguePhases.Count == 0)
        {
            // 阶段1：教程开始
            dialoguePhases.Add(new DialoguePhase
            {
                phaseName = "教程开始",
                requiredProgress = 0,
                messages = new List<string>
                {
                    "你好，我是你的向导！",
                    "让我教你如何制作红糖把",
                    "有什么问题都可以来问我",
                    "想继续听教程吗？",
                }
            });
            
            // 阶段2：学会砍树（添加这个）
            dialoguePhases.Add(new DialoguePhase
            {
                phaseName = "学会砍树",
                requiredProgress = 10,
                messages = new List<string>
                {
                    "太好了！你学会了砍甘蔗",
                    "甘蔗可以用来制作红糖",
                    "现在你可以开始把甘蔗榨汁了",
                    "请前往甘蔗榨汁机附近"
                }
            });
        }
    }
    
    // ================== 核心功能 ==================
    
    void ToggleChat()
    {
        if (!isChatOpen)
        {
            OpenChat();
        }
        else
        {
            CloseChat();
        }
    }
    
    void OpenChat()
    {
        Debug.Log("打开聊天面板");
        
        chatPanel.SetActive(true);
        isChatOpen = true;
        UpdateButtonText();
        
        // 清空显示
        ClearDisplayedMessages();
        
        // 显示本次会话的所有历史消息
        ShowSessionMessages();
        
        // 检查是否有新阶段可以播放
        CheckForNewDialoguePhase();
    }
    
    void CloseChat()
    {
        Debug.Log("关闭聊天面板");
        
        chatPanel.SetActive(false);
        isChatOpen = false;
        UpdateButtonText();
        
        StopAutoDialogue();
        DestroyChoicePanel();
        
        // 注意：不保存到文件，只在内存中保存
    }
    
    void UpdateButtonText()
    {
        Text buttonText = toggleButton.GetComponentInChildren<Text>();
        if (buttonText != null)
        {
            buttonText.text = isChatOpen ? "关闭聊天" : "打开聊天";
        }
    }
    
    // ================== 游戏进度管理 ==================
    
    // 更新游戏进度（在游戏事件中调用）
    public void UpdateGameProgress(int newProgress, string progressName = "")
    {
        Debug.Log($"游戏进度更新: {gameProgress} -> {newProgress} ({progressName})");
        gameProgress = newProgress;
        
        // 如果聊天面板开着，检查新对话
        if (isChatOpen)
        {
            CheckForNewDialoguePhase();
        }
    }
    
    // 检查是否有新的对话阶段
    void CheckForNewDialoguePhase()
    {
        // 查找还未完成的、满足进度要求的阶段
        foreach (DialoguePhase phase in dialoguePhases)
        {
            if (!completedPhases.Contains(phase.phaseName) && 
                gameProgress >= phase.requiredProgress)
            {
                Debug.Log($"发现新对话阶段: {phase.phaseName}");
                StartDialoguePhase(phase);
                return;
            }
        }
    }
    
    // 开始播放一个对话阶段
    void StartDialoguePhase(DialoguePhase phase)
    {
        // 先清理上一阶段的对话
        ClearPreviousPhaseDialogue(phase.phaseName);
        
        currentPhase = phase;
        currentPhaseMessageIndex = 0;
        
        Debug.Log($"开始播放新阶段: {phase.phaseName}");
        
        if (autoPlay && isChatOpen)
        {
            isAutoPlaying = true;
            PlayNextPhaseMessage();
        }
    }
    


    void ClearPreviousPhaseDialogue(string newPhaseName)
    {
        Debug.Log($"清理 {newPhaseName} 之前的对话");
        
        List<ChatMessage> messagesToKeep = new List<ChatMessage>();
        
        foreach (ChatMessage msg in currentSessionMessages)
        {
            // 只保留非当前阶段的对话（可以选择保留玩家对话）
            // 或者只保留非系统对话（isPlayer == true）
            if (msg.isPlayer || msg.phaseName == newPhaseName)
            {
                messagesToKeep.Add(msg);
            }
            else
            {
                Debug.Log($"移除上一阶段消息: {msg.text} (阶段: {msg.phaseName})");
            }
        }
        
        currentSessionMessages = messagesToKeep;
        
        // 如果聊天面板开着，重新显示
        if (isChatOpen)
        {
            ClearDisplayedMessages();
            ShowSessionMessages();
        }
    }
    void PlayNextPhaseMessage()
    {
        if (!isAutoPlaying || currentPhase == null) return;
        
        if (currentPhaseMessageIndex >= currentPhase.messages.Count)
        {
            // 阶段完成
            CompleteCurrentPhase();
            return;
        }
        
        string msg = currentPhase.messages[currentPhaseMessageIndex];
        CreateMessage(msg, false, currentPhase.phaseName);
        
        currentPhaseMessageIndex++;
        
        // 继续播放下一条
        if (currentPhaseMessageIndex < currentPhase.messages.Count)
        {
            Invoke("PlayNextPhaseMessage", messageDelay);
        }
        else
        {
            // 所有消息播放完毕
            Invoke("CompleteCurrentPhase", messageDelay);
        }
    }
    
    void CompleteCurrentPhase()
    {
        if (currentPhase != null)
        {
            string phaseName = currentPhase.phaseName;
            
            // 标记阶段完成
            if (!completedPhases.Contains(phaseName))
            {
                completedPhases.Add(phaseName);
                Debug.Log($"对话阶段完成: {phaseName}");
                
                // 为某些阶段添加选择
                AddPhaseChoice(phaseName);
            }
            
            isAutoPlaying = false;
            currentPhase = null;
        }
    }
    
    // ================== 消息管理 ==================
    
    void CreateMessage(string text, bool isPlayer, string phaseName = "")
    {
        // 保存到当前会话
        ChatMessage msgData = new ChatMessage
        {
            text = text,
            isPlayer = isPlayer,
            phaseName = phaseName
        };
        currentSessionMessages.Add(msgData);
        
        // 显示消息
        CreateMessageObject(text, isPlayer);
    }
    
    void CreateMessageObject(string text, bool isPlayer)
    {
        if (messagePrefab == null || messageContainer == null) return;
        
        GameObject msgObj = Instantiate(messagePrefab, messageContainer);
        Text textComp = msgObj.GetComponentInChildren<Text>();
        
        if (textComp != null)
        {
            textComp.text = text;
            textComp.alignment = isPlayer ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
        }
        
        Image img = msgObj.GetComponent<Image>();
        if (img != null)
        {
            img.color = isPlayer ? new Color(0.7f, 0.9f, 0.7f) : new Color(0.9f, 0.9f, 0.9f);
        }
    }
    
    void ShowSessionMessages()
    {
        Debug.Log($"显示 {currentSessionMessages.Count} 条会话消息");
        
        foreach (ChatMessage msgData in currentSessionMessages)
        {
            CreateMessageObject(msgData.text, msgData.isPlayer);
        }
    }
    
    // ================== 选择面板 ==================
    
    void AddPhaseChoice(string phaseName)
    {
        
        if (phaseName == "教程开始")
        {
            CreateChoicePanel("继续教程", "不用了", 
                () => {
                    CreateMessage("继续教程", true, phaseName);
                    CreateMessage("好的，请先砍3棵甘蔗，靠近甘蔗林点击镰刀就行。", false, phaseName);
                },
                () => {
                    CreateMessage("不用了", true, phaseName);
                    CreateMessage("好吧，需要时叫我", false, phaseName);
                });
        }
    }

    void ClearCurrentPhaseDialogue(string phaseName)
    {
        Debug.Log($"清理 {phaseName} 阶段的系统消息");
        
        List<ChatMessage> messagesToKeep = new List<ChatMessage>();
        
        foreach (ChatMessage msg in currentSessionMessages)
        {
            // 保留玩家消息和不是当前阶段的系统消息
            if (msg.isPlayer || msg.phaseName != phaseName)
            {
                messagesToKeep.Add(msg);
            }
            else
            {
                Debug.Log($"清理系统消息: {msg.text}");
            }
        }
        
        currentSessionMessages = messagesToKeep;
        
        if (isChatOpen)
        {
            ClearDisplayedMessages();
            ShowSessionMessages();
        }
    }

    
    void CreateChoicePanel(string option1, string option2, 
                          System.Action onOption1, System.Action onOption2)
    {
        DestroyChoicePanel();
        
        currentChoicePanel = new GameObject("ChoicePanel");
        currentChoicePanel.transform.SetParent(messageContainer);
        RectTransform rt = currentChoicePanel.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(400, 100);
        rt.anchoredPosition = Vector2.zero;
        
        // 选项1
        CreateChoiceButton(option1, -100, onOption1);
        
        // 选项2
        CreateChoiceButton(option2, 100, onOption2);
    }
    
    void CreateChoiceButton(string text, float xPos, System.Action onClick)
    {
        GameObject btn = Instantiate(messagePrefab, currentChoicePanel.transform);
        RectTransform rt = btn.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(xPos, 0);
        rt.sizeDelta = new Vector2(180, 60);
        
        Text btnText = btn.GetComponentInChildren<Text>();
        if (btnText != null) 
        {
            btnText.text = text;
            btnText.alignment = TextAnchor.MiddleCenter;
        }
        
        Button button = btn.AddComponent<Button>();
        button.onClick.AddListener(() => {
            DestroyChoicePanel();
            onClick?.Invoke();
        });
    }
    
    // ================== 工具方法 ==================
    
    void DestroyChoicePanel()
    {
        if (currentChoicePanel != null)
        {
            Destroy(currentChoicePanel);
            currentChoicePanel = null;
        }
    }
    
    void ClearDisplayedMessages()
    {
        foreach (Transform child in messageContainer)
        {
            if (child.name != "ChoicePanel")
            {
                Destroy(child.gameObject);
            }
        }
    }
    
    void StopAutoDialogue()
    {
        isAutoPlaying = false;
        CancelInvoke("PlayNextPhaseMessage");
    }
    
    // ================== 清空会话 ==================
    
    public void ClearCurrentSession()
    {
        currentSessionMessages.Clear();
        completedPhases.Clear();
        gameProgress = 0;
        Debug.Log("当前会话已清空");
    }
    
    // 如果要在游戏重新开始时调用
    void OnApplicationQuit()
    {
        // 游戏退出时自动清空
        ClearCurrentSession();
    }


    // 在 SimpleChatController 类中添加
    public void AddNewDialoguePhase(string phaseName, int requiredProgress, List<string> messages)
    {
        DialoguePhase newPhase = new DialoguePhase
        {
            phaseName = phaseName,
            requiredProgress = requiredProgress,
            messages = messages
        };
        
        // 检查是否已存在
        bool exists = false;
        foreach (var phase in dialoguePhases)
        {
            if (phase.phaseName == phaseName)
            {
                exists = true;
                break;
            }
        }
        
        if (!exists)
        {
            dialoguePhases.Add(newPhase);
            Debug.Log($"添加了新对话阶段: {phaseName}");
        }
    }
}