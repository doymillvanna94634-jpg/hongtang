// AxeInteraction.cs - 修改版，与聊天系统联动
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class AxeInteraction : MonoBehaviour
{
    [Header("引用")]
    public GameObject axePrefab;        // 斧子预制体
    public GameObject[] trees;          // 树木数组
    public Button axeButton;            // 斧子按钮
    
    [Header("动画设置")]
    public float rotationSpeed = 180f;  // 旋转速度
    public float animationTime = 2f;    // 动画时长
    
    [Header("聊天系统联动")]
    public SimpleChatController chatController; // 聊天控制器
    public int treesForNewDialogue = 3;         // 触发新对话需要砍的树数量
    
    private GameObject currentAxe;      // 当前斧子实例
    private bool isAnimating = false;   // 是否在动画中
    private List<GameObject> cutTrees = new List<GameObject>(); // 已砍的树
    private int treesCutCount = 0;      // 已砍树计数
    
    private void Start()
    {
        if (axeButton != null)
        {
            axeButton.onClick.AddListener(OnAxeButtonClick);
        }
        
        // 如果没有指定树木，自动查找场景中带"Tree"标签的物体
        if (trees == null || trees.Length == 0)
        {
            GameObject[] treeObjects = GameObject.FindGameObjectsWithTag("Sugarcane");
            trees = treeObjects;
        }
        
        Debug.Log($"找到 {trees.Length} 棵树");
    }
    
    private void OnAxeButtonClick()
    {
        if (isAnimating || trees.Length == 0) return;
        
        // 找一棵还没砍过的树
        GameObject treeToCut = GetUncutTree();
        
        if (treeToCut == null)
        {
            Debug.Log("所有树都已经砍过了！");
            return;
        }
        
        // 标记这棵树已经被砍
        cutTrees.Add(treeToCut);
        treesCutCount++;
        
        Debug.Log($"砍了第 {treesCutCount} 棵树");
        
        // 检查是否需要更新对话
        CheckForDialogueUpdate();
        
        // 在树下创建斧子
        CreateAxeUnderTree(treeToCut);
        
        // 播放动画
        StartCoroutine(PlayAxeAnimation(treeToCut));
    }
    
    private GameObject GetUncutTree()
    {
        if (cutTrees.Count == 0)
        {
            return trees[Random.Range(0, trees.Length)];
        }
        
        if (cutTrees.Count < trees.Length)
        {
            // 随机尝试找
            for (int i = 0; i < 20; i++)  
            {
                GameObject tree = trees[Random.Range(0, trees.Length)];
                if (!cutTrees.Contains(tree))
                {
                    return tree;
                }
            }
            
            // 如果随机没找到，就遍历找
            foreach (GameObject tree in trees)
            {
                if (!cutTrees.Contains(tree))
                {
                    return tree;
                }
            }
        }
        
        return null; 
    }
    
    private void CheckForDialogueUpdate()
    {
        if (chatController == null) return;
        
        // 当砍了指定数量的树时，更新对话进度
        if (treesCutCount == treesForNewDialogue)
        {
            Debug.Log($"砍了 {treesCutCount} 棵树，更新对话进度");
            
            // 只需要更新游戏进度，对话阶段已经在聊天控制器中定义了
            chatController.UpdateGameProgress(10, "学会砍树");
        }
    }
    
    private void AddChoppingDialoguePhase()
    {
        // 在聊天系统中添加新的对话阶段
        SimpleChatController.DialoguePhase choppingPhase = new SimpleChatController.DialoguePhase
        {
            phaseName = "学会砍树",
            requiredProgress = 10,
            messages = new List<string>
            {
                "看到你学会砍树了，很棒！",
                "现在你可以收集木材了",
                "木材可以用来建造东西",
                "要学习建造吗？"
            }
        };
        
        // 注意：这里需要聊天控制器有公开的方法来添加新阶段
        // 如果没有，我们可以用另一种方式
    }
    
    private void CreateAxeUnderTree(GameObject tree)
    {
        if (axePrefab == null || tree == null) return;
        
        // 销毁之前的斧子
        if (currentAxe != null)
        {
            Destroy(currentAxe);
        }
        
        // 获取树的位置
        Vector3 treePosition = tree.transform.position;
        
        // 在树下创建斧子（稍微低一点）
        Vector3 axePosition = treePosition - new Vector3(0, 0, 0);
        currentAxe = Instantiate(axePrefab, axePosition, Quaternion.identity);
    }
    
    private IEnumerator PlayAxeAnimation(GameObject tree)
    {
        isAnimating = true;
        
        float timer = 0f;
        
        while (timer < animationTime)
        {
            timer += Time.deltaTime;
            
            // 旋转斧子
            if (currentAxe != null)
            {
                currentAxe.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            }
            
            yield return null;
        }
        
        // 树倒下
        TreeFallDown(tree);
        
        // 销毁斧子
        if (currentAxe != null)
        {
            Destroy(currentAxe);
        }
        
        isAnimating = false;
    }
    
    private void TreeFallDown(GameObject tree)
    {
        if (tree == null) return;
        
        // 简单倒下：绕X轴旋转90度
        Rigidbody rb = tree.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = tree.AddComponent<Rigidbody>();
        }
        
        tree.transform.Rotate(90, 0, 0);
    }
    
    // 公开方法：获取当前砍树数量
    public int GetTreesCutCount()
    {
        return treesCutCount;
    }
}