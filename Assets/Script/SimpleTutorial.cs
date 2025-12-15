using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    [Header("对话内容")]
    [TextArea(2, 4)]
    [SerializeField] private string[] messages = {
    };
    
    [Header("UI组件")]
    [SerializeField] private Canvas tutorialCanvas;  // Canvas组件
    [SerializeField] private Text messageText;       // 显示文字的Text
    
    [Header("设置")]
    [SerializeField] private float startDelay = 0.5f;    // 开始延迟
    [SerializeField] private float endDelay = 1.5f;      // 最后一句停留时间
    
    private int currentStep = 0;
    private bool isTutorialActive = false;
    
    void Start()
    {
        // 🔴 确保Canvas开始时是隐藏的
        if (tutorialCanvas != null)
        {
            tutorialCanvas.gameObject.SetActive(false);
        }
        
        // 延迟后开始教程
        StartCoroutine(StartTutorialWithDelay());
    }
    
    IEnumerator StartTutorialWithDelay()
    {
        yield return new WaitForSeconds(startDelay);
        StartTutorial();
    }
    
    void StartTutorial()
    {
        if (tutorialCanvas == null || messages.Length == 0)
        {

            return;
        }
        
        // 🔴 激活Canvas！
        tutorialCanvas.gameObject.SetActive(true);
        
        currentStep = 0;
        isTutorialActive = true;
        
        // 显示第一句话
        ShowCurrentMessage();
        

    }
    
    void Update()
    {
        // 点击鼠标继续下一句
        if (isTutorialActive && Input.GetMouseButtonDown(0))
        {
            NextMessage();
        }
    }
    
    void ShowCurrentMessage()
    {
        if (messageText != null && currentStep < messages.Length)
        {
            messageText.text = messages[currentStep];
        }
    }
    
    void NextMessage()
    {
        currentStep++;
        
        if (currentStep < messages.Length)
        {
            // 还有下一句
            ShowCurrentMessage();
        }
        else
        {
            // 所有对话结束
            StartCoroutine(EndTutorial());
        }
    }
    
    IEnumerator EndTutorial()
    {
        // 最后一句停留一会儿
        yield return new WaitForSeconds(endDelay);
        
        // 🔴 隐藏Canvas
        if (tutorialCanvas != null)
        {
            tutorialCanvas.gameObject.SetActive(false);
        }
        
        isTutorialActive = false;
        
    }
    
    // 外部调用的方法
    public void ShowTutorial()
    {
        if (tutorialCanvas != null)
        {
            tutorialCanvas.gameObject.SetActive(true);
            currentStep = 0;
            isTutorialActive = true;
            ShowCurrentMessage();
        }
    }
    
    public void HideTutorial()
    {
        if (tutorialCanvas != null)
        {
            tutorialCanvas.gameObject.SetActive(false);
            isTutorialActive = false;
        }
    }
    
    public bool IsTutorialActive()
    {
        return isTutorialActive;
    }
}