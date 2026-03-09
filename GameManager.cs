using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 游戏管理器 - 扫雷游戏的主控制器
/// 负责协调各个管理器、控制游戏流程、处理游戏状态和计分
/// 使用单例模式确保全局只有一个实例
/// </summary>
public class GameManager : MonoBehaviour
{
    #region 管理器引用
    
    /// <summary>网格管理器引用 - 负责游戏网格和格子逻辑</summary>
    [Header("引用")]
    public GridManager gridManager;
    
    /// <summary>UI管理器引用 - 负责界面显示和交互</summary>
    public UIManager uiManager;
    
    /// <summary>难度管理器引用 - 负责难度设置</summary>
    public DifficultyManager difficultyManager;
    
    #endregion

    #region 游戏状态
    
    /// <summary>游戏是否激活（第一次点击后开始计时）</summary>
    [Header("游戏状态")]
    private bool isGameActive = false;
    
    /// <summary>游戏是否暂停</summary>
    private bool isPaused = false;
    
    /// <summary>游戏时间（秒）</summary>
    private float gameTime = 0f;
    
    /// <summary>当前得分</summary>
    private int score = 0;
    
    #endregion

    #region 单例模式
    
    /// <summary>游戏管理器单例实例 - 全局访问点</summary>
    public static GameManager Instance { get; private set; }
    
    /// <summary>游戏是否激活（只读属性）</summary>
    public bool IsGameActive => isGameActive;
    
    /// <summary>当前游戏时间（只读属性）</summary>
    public float GameTime => gameTime;
    
    #endregion

    #region Unity生命周期方法

    /// <summary>
    /// Awake - 初始化单例
    /// 确保场景中只有一个GameManager实例
    /// </summary>
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            // 如果已存在实例，销毁当前对象
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Start - 初始化游戏
    /// 获取管理器引用并开始新游戏
    /// </summary>
    private void Start()
    {
        InitializeGame();
    }

    /// <summary>
    /// Update - 每帧更新
    /// 处理游戏计时
    /// </summary>
    private void Update()
    {
        // 只有在游戏激活且未暂停时才计时
        if (isGameActive && !isPaused)
        {
            gameTime += Time.deltaTime;
            uiManager?.UpdateTimer(gameTime);
        }
    }
    
    #endregion

    #region 初始化方法

    /// <summary>
    /// 初始化游戏
    /// 获取管理器引用、注册事件监听器、开始新游戏
    /// </summary>
    private void InitializeGame()
    {
        // 自动查找未赋值的管理器引用
        if (difficultyManager == null)
        {
            difficultyManager = FindObjectOfType<DifficultyManager>();
        }

        if (gridManager == null)
        {
            gridManager = FindObjectOfType<GridManager>();
        }

        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UIManager>();
        }

        // 注册网格管理器的事件监听器
        if (gridManager != null)
        {
            gridManager.OnGameWin += OnGameWin;           // 游戏胜利事件
            gridManager.OnGameLose += OnGameLose;         // 游戏失败事件
            gridManager.OnFlagCountChanged += OnFlagCountChanged;  // 旗帜数量变化事件
            gridManager.OnFirstClickMade += OnFirstClickMade;      // 第一次点击事件
        }

        // 开始新游戏
        StartNewGame();
    }

    /// <summary>
    /// 开始新游戏
    /// 重置游戏状态，根据当前难度设置初始化网格
    /// </summary>
    public void StartNewGame()
    {
        // 重置游戏状态
        isGameActive = false;
        isPaused = false;
        gameTime = 0f;
        score = 0;

        // 获取当前难度设置
        DifficultySettings settings = difficultyManager.GetCurrentSettings();
        
        // ★★★ 初始化网格 - 这会调用GridManager.InitializeGrid() -> AdjustGamePanelSize() ★★★
        gridManager.InitializeGrid(settings.width, settings.height, settings.mineCount);

        // 更新UI显示
        uiManager?.UpdateTimer(0);                              // 重置计时器
        uiManager?.UpdateFlagCount(settings.mineCount);         // 设置剩余雷数
        uiManager?.UpdateDifficultyText(settings.displayName);  // 显示难度名称
        uiManager?.SetSmileyFace(SmileyFace.Normal);            // 设置正常表情
        uiManager?.HideGameOverPanel();                         // 隐藏游戏结束面板
    }
    
    #endregion

    #region 事件回调方法

    /// <summary>
    /// 第一次点击事件回调
    /// 开始游戏计时
    /// </summary>
    private void OnFirstClickMade()
    {
        isGameActive = true;
    }

    /// <summary>
    /// 游戏胜利事件回调
    /// 计算得分并显示胜利界面
    /// </summary>
    private void OnGameWin()
    {
        isGameActive = false;
        score = CalculateScore();
        uiManager?.SetSmileyFace(SmileyFace.Win);
        uiManager?.ShowGameOverPanel(true, score, gameTime);
    }

    /// <summary>
    /// 游戏失败事件回调
    /// 显示失败界面
    /// </summary>
    private void OnGameLose()
    {
        isGameActive = false;
        uiManager?.SetSmileyFace(SmileyFace.Lose);
        uiManager?.ShowGameOverPanel(false, 0, gameTime);
    }

    /// <summary>
    /// 旗帜数量变化事件回调
    /// 更新UI显示的剩余雷数
    /// </summary>
    /// <param name="remainingFlags">剩余未标记的雷数</param>
    private void OnFlagCountChanged(int remainingFlags)
    {
        uiManager?.UpdateFlagCount(remainingFlags);
    }
    
    #endregion

    #region 游戏控制方法

    /// <summary>
    /// 计算得分
    /// 根据完成时间和难度计算最终得分
    /// 得分公式：(时间奖励 + 格子数) * 难度系数
    /// </summary>
    /// <returns>计算出的得分</returns>
    private int CalculateScore()
    {
        DifficultySettings settings = difficultyManager.GetCurrentSettings();
        
        // 时间奖励：越快完成得分越高，最多1000分
        float timeBonus = Mathf.Max(0, 1000 - gameTime * 2);
        
        // 难度系数：地雷越多系数越高
        float difficultyMultiplier = settings.mineCount / 10f;
        
        // 最终得分 = (时间奖励 + 格子总数) * 难度系数
        return Mathf.RoundToInt((timeBonus + settings.width * settings.height) * difficultyMultiplier);
    }

    /// <summary>
    /// 设置难度
    /// 切换难度并开始新游戏
    /// ★★★ 这是点击难度按钮时调用的方法 ★★★
    /// </summary>
    /// <param name="difficulty">目标难度</param>
    public void SetDifficulty(Difficulty difficulty)
    {
        difficultyManager.SetDifficulty(difficulty);
        StartNewGame();
    }

    /// <summary>
    /// 设置自定义难度
    /// 使用用户指定的参数创建游戏
    /// </summary>
    /// <param name="width">网格宽度</param>
    /// <param name="height">网格高度</param>
    /// <param name="mines">地雷数量</param>
    public void SetCustomDifficulty(int width, int height, int mines)
    {
        difficultyManager.SetCustomSettings(width, height, mines);
        StartNewGame();
    }

    /// <summary>
    /// 重新开始游戏
    /// 使用当前难度设置重新开始
    /// </summary>
    public void RestartGame()
    {
        StartNewGame();
    }

    /// <summary>
    /// 暂停游戏
    /// 停止计时
    /// </summary>
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
    }

    /// <summary>
    /// 继续游戏
    /// 恢复计时
    /// </summary>
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
    }

    /// <summary>
    /// 退出游戏
    /// 在编辑器中停止播放，在构建版本中退出应用
    /// </summary>
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    
    #endregion

    #region 清理方法

    /// <summary>
    /// OnDestroy - 清理事件监听器
    /// 防止内存泄漏
    /// </summary>
    private void OnDestroy()
    {
        if (gridManager != null)
        {
            // 取消注册所有事件监听器
            gridManager.OnGameWin -= OnGameWin;
            gridManager.OnGameLose -= OnGameLose;
            gridManager.OnFlagCountChanged -= OnFlagCountChanged;
            gridManager.OnFirstClickMade -= OnFirstClickMade;
        }
    }
    
    #endregion
}

/// <summary>
/// 表情状态枚举
/// 定义笑脸按钮的四种状态
/// </summary>
public enum SmileyFace
{
    /// <summary>正常状态 - 游戏进行中</summary>
    Normal,
    /// <summary>按下状态 - 鼠标按下时</summary>
    Pressed,
    /// <summary>胜利状态 - 游戏胜利</summary>
    Win,
    /// <summary>失败状态 - 游戏失败</summary>
    Lose
}
