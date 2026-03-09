using UnityEngine;

/// <summary>
/// 难度枚举 - 定义游戏的所有难度级别
/// </summary>
public enum Difficulty
{
    /// <summary>基础难度 - 9x9格子，10个雷</summary>
    Beginner,
    /// <summary>中级难度 - 16x16格子，40个雷</summary>
    Intermediate,
    /// <summary>专家难度 - 30x16格子，99个雷</summary>
    Expert,
    /// <summary>满屏难度 - 50x30格子，250个雷</summary>
    FullScreen,
    /// <summary>自定义难度 - 用户自定义参数</summary>
    Custom
}

/// <summary>
/// 难度设置类 - 存储单个难度的所有配置参数
/// 使用Serializable特性使其可以在Unity Inspector中编辑
/// </summary>
[System.Serializable]
public class DifficultySettings
{
    /// <summary>难度类型</summary>
    public Difficulty difficulty;
    
    /// <summary>显示名称（如"基础"、"中级"等）</summary>
    public string displayName;
    
    /// <summary>网格宽度（格子数量）</summary>
    public int width;
    
    /// <summary>网格高度（格子数量）</summary>
    public int height;
    
    /// <summary>地雷数量</summary>
    public int mineCount;
}

/// <summary>
/// 难度管理器 - 管理游戏的所有难度设置
/// 负责存储、切换和提供难度参数
/// 使用单例模式确保全局只有一个实例，且跨场景持久化
/// </summary>
public class DifficultyManager : MonoBehaviour
{
    #region 难度配置
    
    /// <summary>预设难度设置数组 - 可在Inspector中配置</summary>
    [Header("难度设置")]
    public DifficultySettings[] difficultySettings;
    
    #endregion

    #region 私有变量
    
    /// <summary>当前难度</summary>
    private Difficulty currentDifficulty = Difficulty.Beginner;
    
    /// <summary>自定义宽度</summary>
    private int customWidth = 16;
    
    /// <summary>自定义高度</summary>
    private int customHeight = 16;
    
    /// <summary>自定义雷数</summary>
    private int customMines = 40;
    
    #endregion

    #region 单例模式
    
    /// <summary>难度管理器单例实例 - 全局访问点</summary>
    public static DifficultyManager Instance { get; private set; }
    
    #endregion

    #region Unity生命周期方法

    /// <summary>
    /// Awake - 初始化单例
    /// 确保场景中只有一个DifficultyManager实例，且跨场景不销毁
    /// </summary>
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // 跨场景持久化 - 切换场景时不会销毁
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // 如果已存在实例，销毁当前对象
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Start - 初始化默认设置
    /// 如果没有在Inspector中配置，使用代码中的默认值
    /// </summary>
    private void Start()
    {
        InitializeDefaultSettings();
    }
    
    #endregion

    #region 初始化方法

    /// <summary>
    /// 初始化默认难度设置
    /// 如果Inspector中没有配置难度设置，使用以下默认值：
    /// - 基础：9x9格子，10个雷
    /// - 中级：16x16格子，40个雷
    /// - 专家：30x16格子，99个雷
    /// - 满屏：50x30格子，250个雷
    /// </summary>
    private void InitializeDefaultSettings()
    {
        if (difficultySettings == null || difficultySettings.Length == 0)
        {
            difficultySettings = new DifficultySettings[]
            {
                // 基础难度设置
                new DifficultySettings
                {
                    difficulty = Difficulty.Beginner,
                    displayName = "基础",
                    width = 9,
                    height = 9,
                    mineCount = 10
                },
                // 中级难度设置
                new DifficultySettings
                {
                    difficulty = Difficulty.Intermediate,
                    displayName = "中级",
                    width = 16,
                    height = 16,
                    mineCount = 40
                },
                // 专家难度设置
                new DifficultySettings
                {
                    difficulty = Difficulty.Expert,
                    displayName = "专家",
                    width = 30,
                    height = 16,
                    mineCount = 99
                },
                // 满屏难度设置
                new DifficultySettings
                {
                    difficulty = Difficulty.FullScreen,
                    displayName = "满屏",
                    width = 50,
                    height = 30,
                    mineCount = 250
                }
            };
        }
    }
    
    #endregion

    #region 公共方法

    /// <summary>
    /// 获取当前难度设置
    /// 如果是自定义难度，返回用户设置的参数
    /// 否则返回预设难度设置
    /// </summary>
    /// <returns>当前难度的设置对象</returns>
    public DifficultySettings GetCurrentSettings()
    {
        // 如果是自定义难度，返回自定义参数
        if (currentDifficulty == Difficulty.Custom)
        {
            return new DifficultySettings
            {
                difficulty = Difficulty.Custom,
                displayName = "自定义",
                width = customWidth,
                height = customHeight,
                mineCount = customMines
            };
        }

        // 查找并返回预设难度设置
        foreach (var setting in difficultySettings)
        {
            if (setting.difficulty == currentDifficulty)
                return setting;
        }

        // 默认返回第一个设置（基础难度）
        return difficultySettings[0];
    }

    /// <summary>
    /// 设置难度
    /// ★★★ 这是切换难度的入口方法 ★★★
    /// </summary>
    /// <param name="difficulty">目标难度</param>
    public void SetDifficulty(Difficulty difficulty)
    {
        currentDifficulty = difficulty;
    }

    /// <summary>
    /// 设置自定义难度参数
    /// 参数会被限制在合理范围内：
    /// - 宽度/高度：5-100
    /// - 雷数：1到(格子总数-1)
    /// </summary>
    /// <param name="width">网格宽度</param>
    /// <param name="height">网格高度</param>
    /// <param name="mines">地雷数量</param>
    public void SetCustomSettings(int width, int height, int mines)
    {
        // 限制宽度范围：5-100
        customWidth = Mathf.Clamp(width, 5, 100);
        
        // 限制高度范围：5-100
        customHeight = Mathf.Clamp(height, 5, 100);
        
        // 限制雷数范围：1到(格子总数-1)，确保至少有一个安全格子
        customMines = Mathf.Clamp(mines, 1, customWidth * customHeight - 1);
        
        // 设置当前难度为自定义
        currentDifficulty = Difficulty.Custom;
    }

    /// <summary>
    /// 获取当前难度类型
    /// </summary>
    /// <returns>当前难度枚举值</returns>
    public Difficulty GetCurrentDifficulty()
    {
        return currentDifficulty;
    }

    /// <summary>
    /// 获取所有预设难度设置
    /// 用于UI显示难度按钮
    /// </summary>
    /// <returns>预设难度设置数组</returns>
    public DifficultySettings[] GetAllSettings()
    {
        return difficultySettings;
    }
    
    #endregion
}
