using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// UI管理器 - 负责所有用户界面的显示和交互
/// 管理游戏信息显示、难度选择、游戏结束面板等UI元素
/// </summary>
public class UIManager : MonoBehaviour
{
    #region 游戏信息UI
    
    /// <summary>计时器文本 - 显示游戏时间</summary>
    [Header("游戏UI")]
    public Text timerText;
    
    /// <summary>旗帜计数文本 - 显示剩余未标记的雷数</summary>
    public Text flagCountText;
    
    /// <summary>难度文本 - 显示当前难度名称</summary>
    public Text difficultyText;
    
    /// <summary>笑脸按钮 - 点击重新开始游戏</summary>
    public Button smileyButton;
    
    /// <summary>笑脸图片 - 显示当前游戏状态的表情</summary>
    public Image smileyImage;
    
    #endregion

    #region 难度选择按钮
    
    /// <summary>基础难度按钮 - 9x9格子，10个雷</summary>
    [Header("难度按钮")]
    public Button beginnerButton;
    
    /// <summary>中级难度按钮 - 16x16格子，40个雷</summary>
    public Button intermediateButton;
    
    /// <summary>专家难度按钮 - 30x16格子，99个雷</summary>
    public Button expertButton;
    
    /// <summary>满屏难度按钮 - 50x30格子，250个雷</summary>
    public Button fullScreenButton;
    
    /// <summary>自定义难度按钮 - 打开自定义设置面板</summary>
    public Button customButton;
    
    #endregion

    #region 游戏结束面板
    
    /// <summary>游戏结束面板 - 胜利或失败时显示</summary>
    [Header("游戏结束面板")]
    public GameObject gameOverPanel;
    
    /// <summary>游戏结束标题 - 显示"恭喜获胜!"或"游戏结束!"</summary>
    public Text gameOverTitle;
    
    /// <summary>得分文本 - 显示最终得分</summary>
    public Text scoreText;
    
    /// <summary>用时文本 - 显示游戏用时</summary>
    public Text timeText;
    
    /// <summary>重新开始按钮</summary>
    public Button restartButton;
    
    /// <summary>退出游戏按钮</summary>
    public Button quitButton;
    
    #endregion

    #region 自定义难度面板
    
    /// <summary>自定义难度面板 - 输入自定义参数</summary>
    [Header("自定义难度面板")]
    public GameObject customDifficultyPanel;
    
    /// <summary>宽度输入框</summary>
    public InputField widthInput;
    
    /// <summary>高度输入框</summary>
    public InputField heightInput;
    
    /// <summary>雷数输入框</summary>
    public InputField minesInput;
    
    /// <summary>确认自定义按钮</summary>
    public Button customConfirmButton;
    
    /// <summary>取消自定义按钮</summary>
    public Button customCancelButton;
    
    #endregion

    #region 表情精灵资源
    
    /// <summary>正常表情精灵 - 游戏进行中</summary>
    [Header("表情精灵")]
    public Sprite normalFace;
    
    /// <summary>按下表情精灵 - 鼠标按下时</summary>
    public Sprite pressedFace;
    
    /// <summary>胜利表情精灵 - 游戏胜利</summary>
    public Sprite winFace;
    
    /// <summary>失败表情精灵 - 游戏失败</summary>
    public Sprite loseFace;
    
    #endregion

    #region 颜色设置
    
    /// <summary>选中的难度按钮颜色</summary>
    [Header("颜色")]
    public Color selectedDifficultyColor = new Color(0.2f, 0.6f, 1f);
    
    /// <summary>正常的难度按钮颜色</summary>
    public Color normalDifficultyColor = Color.white;
    
    #endregion

    #region 私有变量
    
    /// <summary>游戏管理器引用</summary>
    private GameManager gameManager;
    
    /// <summary>难度按钮列表 - 用于更新按钮颜色</summary>
    private List<Button> difficultyButtons = new List<Button>();
    
    #endregion

    #region Unity生命周期方法

    /// <summary>
    /// Start - 初始化UI
    /// 获取管理器引用并初始化按钮事件
    /// </summary>
    private void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        InitializeButtons();
    }
    

    #endregion

    #region 按钮初始化

    /// <summary>
    /// 初始化所有按钮的点击事件
    /// 为各个按钮绑定对应的回调函数
    /// </summary>
    private void InitializeButtons()
    {
        // 笑脸按钮 - 点击重新开始游戏
        if (smileyButton != null)
            smileyButton.onClick.AddListener(OnSmileyClick);

        // 基础难度按钮
        if (beginnerButton != null)
        {
            beginnerButton.onClick.AddListener(() => OnDifficultyClick(Difficulty.Beginner));
            difficultyButtons.Add(beginnerButton);
        }

        // 中级难度按钮
        if (intermediateButton != null)
        {
            intermediateButton.onClick.AddListener(() => OnDifficultyClick(Difficulty.Intermediate));
            difficultyButtons.Add(intermediateButton);
        }

        // 专家难度按钮
        if (expertButton != null)
        {
            expertButton.onClick.AddListener(() => OnDifficultyClick(Difficulty.Expert));
            difficultyButtons.Add(expertButton);
        }

        // 满屏难度按钮
        if (fullScreenButton != null)
        {
            fullScreenButton.onClick.AddListener(() => OnDifficultyClick(Difficulty.FullScreen));
            difficultyButtons.Add(fullScreenButton);
        }

        // 自定义难度按钮
        if (customButton != null)
        {
            customButton.onClick.AddListener(OnCustomDifficultyClick);
            difficultyButtons.Add(customButton);
        }

        // 游戏结束面板按钮
        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClick);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClick);

        // 自定义难度面板按钮
        if (customConfirmButton != null)
            customConfirmButton.onClick.AddListener(OnCustomConfirm);

        if (customCancelButton != null)
            customCancelButton.onClick.AddListener(OnCustomCancel);

        // 初始化难度按钮颜色（默认选中基础难度）
        UpdateDifficultyButtonColors(Difficulty.Beginner);
    }
    
    #endregion

    #region 按钮点击回调

    /// <summary>
    /// 笑脸按钮点击回调
    /// 重新开始游戏
    /// </summary>
    private void OnSmileyClick()
    {
        gameManager?.RestartGame();
    }

    /// <summary>
    /// 难度按钮点击回调
    /// ★★★ 这是点击难度按钮时触发的方法 ★★★
    /// 调用GameManager.SetDifficulty()切换难度
    /// </summary>
    /// <param name="difficulty">选中的难度</param>
    private void OnDifficultyClick(Difficulty difficulty)
    {
        // 调用GameManager设置难度，这会触发：
        // GameManager.SetDifficulty() -> StartNewGame() -> GridManager.InitializeGrid() -> AdjustGamePanelSize()
        gameManager?.SetDifficulty(difficulty);
        
        // 更新难度按钮颜色显示
        UpdateDifficultyButtonColors(difficulty);
    }

    /// <summary>
    /// 自定义难度按钮点击回调
    /// 显示自定义难度设置面板
    /// </summary>
    private void OnCustomDifficultyClick()
    {
        if (customDifficultyPanel != null)
        {
            customDifficultyPanel.SetActive(true);
            
            // 显示当前设置作为默认值
            DifficultySettings current = FindObjectOfType<DifficultyManager>().GetCurrentSettings();
            widthInput.text = current.width.ToString();
            heightInput.text = current.height.ToString();
            minesInput.text = current.mineCount.ToString();
        }
    }

    /// <summary>
    /// 确认自定义难度回调
    /// 应用用户输入的自定义参数
    /// </summary>
    private void OnCustomConfirm()
    {
        // 解析用户输入
        int width = int.Parse(widthInput.text);
        int height = int.Parse(heightInput.text);
        int mines = int.Parse(minesInput.text);

        // 应用自定义难度设置
        gameManager?.SetCustomDifficulty(width, height, mines);
        
        // 隐藏自定义面板
        customDifficultyPanel.SetActive(false);
        
        // 更新按钮颜色
        UpdateDifficultyButtonColors(Difficulty.Custom);
    }

    /// <summary>
    /// 取消自定义难度回调
    /// 隐藏自定义难度设置面板
    /// </summary>
    private void OnCustomCancel()
    {
        customDifficultyPanel.SetActive(false);
    }

    /// <summary>
    /// 重新开始按钮点击回调
    /// 隐藏游戏结束面板并重新开始游戏
    /// </summary>
    private void OnRestartClick()
    {
        HideGameOverPanel();
        gameManager?.RestartGame();
    }

    /// <summary>
    /// 退出按钮点击回调
    /// 退出游戏
    /// </summary>
    private void OnQuitClick()
    {
        gameManager?.QuitGame();
    }
    
    #endregion

    #region UI更新方法

    /// <summary>
    /// 更新难度按钮颜色
    /// 高亮显示当前选中的难度
    /// </summary>
    /// <param name="selected">当前选中的难度</param>
    private void UpdateDifficultyButtonColors(Difficulty selected)
    {
        DifficultyManager diffManager = FindObjectOfType<DifficultyManager>();
        if (diffManager == null) return;

        DifficultySettings[] settings = diffManager.GetAllSettings();

        // 更新预设难度按钮颜色
        for (int i = 0; i < difficultyButtons.Count && i < settings.Length; i++)
        {
            ColorBlock colors = difficultyButtons[i].colors;
            if (settings[i].difficulty == selected)
            {
                colors.normalColor = selectedDifficultyColor;
            }
            else
            {
                colors.normalColor = normalDifficultyColor;
            }
            difficultyButtons[i].colors = colors;
        }

        // 更新自定义按钮颜色
        if (customButton != null)
        {
            ColorBlock colors = customButton.colors;
            if (selected == Difficulty.Custom)
            {
                colors.normalColor = selectedDifficultyColor;
            }
            else
            {
                colors.normalColor = normalDifficultyColor;
            }
            customButton.colors = colors;
        }
    }

    /// <summary>
    /// 更新计时器显示
    /// 显示当前游戏时间（秒）
    /// </summary>
    /// <param name="time">游戏时间（秒）</param>
    public void UpdateTimer(float time)
    {
        if (timerText != null)
        {
            int seconds = Mathf.FloorToInt(time);
            timerText.text = seconds.ToString("D3");  // 显示为3位数字，如 001, 023, 999
        }
    }

    /// <summary>
    /// 更新旗帜计数显示
    /// 显示剩余未标记的雷数
    /// </summary>
    /// <param name="count">剩余雷数</param>
    public void UpdateFlagCount(int count)
    {
        if (flagCountText != null)
        {
            flagCountText.text = count.ToString("D3");  // 显示为3位数字
        }
    }

    /// <summary>
    /// 更新难度文本显示
    /// 显示当前难度名称
    /// </summary>
    /// <param name="difficultyName">难度名称</param>
    public void UpdateDifficultyText(string difficultyName)
    {
        if (difficultyText != null)
        {
            difficultyText.text = "难度: " + difficultyName;
        }
    }

    /// <summary>
    /// 设置笑脸表情
    /// 根据游戏状态显示不同的表情
    /// </summary>
    /// <param name="face">表情状态</param>
    public void SetSmileyFace(SmileyFace face)
    {
        if (smileyImage == null) return;

        switch (face)
        {
            case SmileyFace.Normal:
                smileyImage.sprite = normalFace;      // 正常表情
                break;
            case SmileyFace.Pressed:
                smileyImage.sprite = pressedFace;     // 按下表情
                break;
            case SmileyFace.Win:
                smileyImage.sprite = winFace;         // 胜利表情（戴墨镜）
                break;
            case SmileyFace.Lose:
                smileyImage.sprite = loseFace;        // 失败表情（X眼睛）
                break;
        }
    }

    /// <summary>
    /// 显示游戏结束面板
    /// 根据胜负显示不同的内容
    /// </summary>
    /// <param name="isWin">是否胜利</param>
    /// <param name="score">得分（胜利时有效）</param>
    /// <param name="time">游戏用时</param>
    public void ShowGameOverPanel(bool isWin, int score, float time)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            // 设置标题文本和颜色
            if (gameOverTitle != null)
            {
                gameOverTitle.text = isWin ? "恭喜获胜!" : "游戏结束!";
                gameOverTitle.color = isWin ? Color.green : Color.red;
            }

            // 设置得分文本
            if (scoreText != null)
            {
                scoreText.text = "得分: " + score;
            }

            // 设置用时文本
            if (timeText != null)
            {
                int seconds = Mathf.FloorToInt(time);
                timeText.text = "用时: " + seconds + "秒";
            }
        }
    }

    /// <summary>
    /// 隐藏游戏结束面板
    /// </summary>
    public void HideGameOverPanel()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }
    
    #endregion
}
