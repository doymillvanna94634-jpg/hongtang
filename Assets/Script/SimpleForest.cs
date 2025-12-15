// SimpleForest.cs
using UnityEngine;

public class SimpleForest : MonoBehaviour
{
    [Header("设置")]
    public string playerTag = "Player";  // 玩家标签
    
    [Header("UI对象")]
    public GameObject pressEUI;      // 按E互动的文字
    public GameObject toolBarUI;     // 工具栏面板
    
    private bool playerInside = false;
    private bool toolsShowing = false;
    
    private void Start()
    {
        // 确保Collider是Trigger
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
        
        // 初始隐藏所有UI
        if (pressEUI != null) pressEUI.SetActive(false);
        if (toolBarUI != null) toolBarUI.SetActive(false);
    }
    
    private void Update()
    {
        // 在森林里按E键
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            if (!toolsShowing)
            {
                // 显示工具栏，隐藏提示
                if (toolBarUI != null) toolBarUI.SetActive(true);
                if (pressEUI != null) pressEUI.SetActive(false);
                toolsShowing = true;
            }
            else
            {
                // 隐藏工具栏，显示提示
                if (toolBarUI != null) toolBarUI.SetActive(false);
                if (pressEUI != null) pressEUI.SetActive(true);
                toolsShowing = false;
            }
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInside = true;
            if (!toolsShowing && pressEUI != null)
            {
                pressEUI.SetActive(true);
            }
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInside = false;
            
            // 隐藏所有UI
            if (pressEUI != null) pressEUI.SetActive(false);
            if (toolBarUI != null) toolBarUI.SetActive(false);
            
            toolsShowing = false;
        }
    }
}