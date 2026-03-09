using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 网格管理器 - 扫雷游戏的核心管理类
/// 负责创建和管理游戏网格、布雷逻辑、游戏状态检测等核心功能
/// </summary>
public class GridManager : MonoBehaviour
{
    #region 预制体和容器引用
    
    /// <summary>格子预制体 - 用于实例化每个格子</summary>
    [Header("预制体")]
    public GameObject cellPrefab;

    /// <summary>网格容器 - 存放所有格子的父物体</summary>
    [Header("容器")]
    public RectTransform gridContainer;
    
    /// <summary>游戏面板 - 整个游戏区域的容器，会根据难度自适应大小</summary>
    public RectTransform gamePanel;
    
    #endregion

    #region 格子设置
    
    /// <summary>每个格子的尺寸（像素）</summary>
    [Header("设置")]
    public float cellSize = 30f;
    
    /// <summary>格子之间的间距（像素）</summary>
    public float cellSpacing = 2f;
    
    #endregion

    #region 私有变量
    
    /// <summary>格子二维数组 - 存储所有格子的引用</summary>
    private Cell[,] cells;
    
    /// <summary>网格宽度（列数）</summary>
    private int width;
    
    /// <summary>网格高度（行数）</summary>
    private int height;
    
    /// <summary>地雷总数</summary>
    private int mineCount;
    
    /// <summary>已揭开的格子数量</summary>
    private int revealedCount;
    
    /// <summary>已标记旗帜的数量</summary>
    private int flaggedCount;
    
    /// <summary>游戏是否结束</summary>
    private bool isGameOver;
    
    /// <summary>是否是第一次点击（用于保护第一次点击不踩雷）</summary>
    private bool isFirstClick;
    
    #endregion

    #region 事件定义
    
    /// <summary>游戏胜利事件 - 当玩家揭开所有非雷格子时触发</summary>
    public System.Action OnGameWin;
    
    /// <summary>游戏失败事件 - 当玩家踩到地雷时触发</summary>
    public System.Action OnGameLose;
    
    /// <summary>旗帜数量变化事件 - 参数为剩余未标记的雷数</summary>
    public System.Action<int> OnFlagCountChanged;
    
    /// <summary>第一次点击事件 - 开始计时</summary>
    public System.Action OnFirstClickMade;
    
    #endregion

    #region 网格初始化方法

    /// <summary>
    /// 初始化游戏网格
    /// 根据给定的宽度和高度创建格子，并设置地雷数量
    /// 这是开始新游戏时调用的主要方法
    /// </summary>
    /// <param name="w">网格宽度（列数）</param>
    /// <param name="h">网格高度（行数）</param>
    /// <param name="mines">地雷数量</param>
    public void InitializeGrid(int w, int h, int mines)
    {
        // 保存网格参数
        width = w;
        height = h;
        mineCount = mines;

        // 清除现有网格
        ClearGrid();

        // 初始化格子数组和计数器
        cells = new Cell[width, height];
        revealedCount = 0;
        flaggedCount = 0;
        isGameOver = false;
        isFirstClick = true;

        // 创建新的网格
        CreateGrid();
        
        // ★★★ 这是改变GamePanel面板大小的方法 ★★★
        AdjustGamePanelSize();
    }

    /// <summary>
    /// 清除现有网格
    /// 销毁所有格子对象，为新游戏做准备
    /// </summary>
    private void ClearGrid()
    {
        // 销毁格子数组中的对象
        if (cells != null)
        {
            foreach (var cell in cells)
            {
                if (cell != null)
                    Destroy(cell.gameObject);
            }
        }

        // 销毁容器中的所有子对象（双重保险）
        if (gridContainer != null)
        {
            foreach (Transform child in gridContainer)
            {
                Destroy(child.gameObject);
            }
        }
    }

    /// <summary>
    /// 创建游戏网格
    /// 根据宽度和高度实例化所有格子，并设置其位置
    /// </summary>
    private void CreateGrid()
    {
        if (cellPrefab == null || gridContainer == null) return;

        // 遍历所有位置创建格子
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // 实例化格子预制体
                GameObject cellObj = Instantiate(cellPrefab, gridContainer);
                RectTransform rectTransform = cellObj.GetComponent<RectTransform>();

                // 设置格子大小
                rectTransform.sizeDelta = new Vector2(cellSize, cellSize);
                
                // 设置锚点和轴心点为左上角
                rectTransform.anchorMin = new Vector2(0, 1);
                rectTransform.anchorMax = new Vector2(0, 1);
                rectTransform.pivot = new Vector2(0, 1);

                // 计算并设置位置（从左上角开始排列）
                float posX = x * (cellSize + cellSpacing);
                float posY = -y * (cellSize + cellSpacing);
                rectTransform.anchoredPosition = new Vector2(posX, posY);

                // 初始化格子组件
                Cell cell = cellObj.GetComponent<Cell>();
                if (cell != null)
                {
                    cell.Initialize(this, x, y);
                    cells[x, y] = cell;
                }
            }
        }
    }

    /// <summary>
    /// ★★★ 调整游戏面板大小并自适应屏幕 - 这是改变GamePanel面板大小的核心方法 ★★★
    /// 根据网格的宽度和高度自动计算并调整GamePanel的尺寸
    /// 同时根据屏幕可用空间进行自适应缩放，确保游戏面板尽量在屏幕中最大显示
    /// 
    /// 调用时机：
    /// 1. InitializeGrid()方法中会自动调用
    /// 2. 当玩家选择不同难度时，GameManager.SetDifficulty() -> GridManager.InitializeGrid() -> AdjustGamePanelSize()
    /// </summary>
    private void AdjustGamePanelSize()
    {
        if (gamePanel == null) return;

        // 计算网格总宽度 = 格子数量 * 格子大小 + 间距
        float totalWidth = width * cellSize + (width - 1) * cellSpacing;
        
        // 计算网格总高度 = 格子数量 * 格子大小 + 间距
        float totalHeight = height * cellSize + (height - 1) * cellSpacing;

        // 设置面板大小（额外添加80像素宽度边距和130像素高度边距用于显示顶部信息栏）
        gamePanel.sizeDelta = new Vector2(totalWidth + 80, totalHeight + 130);

        // ★★★ 屏幕自适应缩放 - 确保游戏面板尽量在屏幕中最大显示 ★★★
        AdjustPanelScaleToScreen(totalWidth + 80, totalHeight + 130);
    }

    /// <summary>
    /// 屏幕自适应缩放
    /// 根据屏幕可用空间计算最佳缩放比例，使游戏面板尽量占满屏幕
    /// 同时保持格子不会过小或过大
    /// </summary>
    /// <param name="panelWidth">面板宽度</param>
    /// <param name="panelHeight">面板高度</param>
    private void AdjustPanelScaleToScreen(float panelWidth, float panelHeight)
    {
        if (gamePanel == null) return;

        // 获取Canvas的尺寸（屏幕可用空间）
        Canvas canvas = gamePanel.GetComponentInParent<Canvas>();
        if (canvas == null) return;

        RectTransform canvasRect = canvas.GetComponent<RectTransform>();
        if (canvasRect == null) return;

        // 获取Canvas的宽度和高度
        float canvasWidth = canvasRect.rect.width;
        float canvasHeight = canvasRect.rect.height;

        // 计算安全边距（留出一些空间给UI元素）
        float margin = 50f;
        float availableWidth = canvasWidth - margin * 2;
        float availableHeight = canvasHeight - margin * 2;

        // 计算缩放比例
        float scaleX = availableWidth / panelWidth;
        float scaleY = availableHeight / panelHeight;

        // 选择较小的缩放比例，确保面板完全显示在屏幕内
        float scale = Mathf.Min(scaleX, scaleY);

        // 限制最小和最大缩放比例，避免格子过小或过大
        float minScale = 0.5f;
        float maxScale = 1.5f;
        scale = Mathf.Clamp(scale, minScale, maxScale);

        // 应用缩放到gamePanel
        gamePanel.localScale = new Vector3(scale, scale, 1f);

        // 将面板居中显示
        gamePanel.anchoredPosition = Vector2.zero;
    }
    
    #endregion

    #region 布雷和计算方法

    /// <summary>
    /// 放置地雷
    /// 随机在网格中放置指定数量的地雷
    /// 排除玩家第一次点击的位置及其周围，确保第一次点击安全
    /// </summary>
    /// <param name="excludeX">排除的X坐标（玩家点击位置）</param>
    /// <param name="excludeY">排除的Y坐标（玩家点击位置）</param>
    private void PlaceMines(int excludeX, int excludeY)
    {
        System.Random random = new System.Random();
        int placedMines = 0;

        // 循环放置地雷直到达到指定数量
        while (placedMines < mineCount)
        {
            // 随机选择位置
            int x = random.Next(width);
            int y = random.Next(height);

            // 跳过玩家点击位置和已有地雷的位置
            if ((x == excludeX && y == excludeY) || cells[x, y].IsMine)
                continue;

            // 放置地雷
            cells[x, y].SetMine(true);
            placedMines++;
        }

        // 计算每个格子周围的地雷数量
        CalculateAdjacentMines();
    }

    /// <summary>
    /// 计算每个格子周围的地雷数量
    /// 遍历所有非雷格子，统计其8个相邻方向的地雷数量
    /// </summary>
    private void CalculateAdjacentMines()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // 跳过地雷格子
                if (cells[x, y].IsMine) continue;

                int count = 0;
                
                // 检查8个相邻方向
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        // 跳过自身
                        if (dx == 0 && dy == 0) continue;

                        int nx = x + dx;
                        int ny = y + dy;

                        // 检查边界
                        if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                        {
                            if (cells[nx, ny].IsMine)
                                count++;
                        }
                    }
                }
                
                // 设置相邻地雷数量
                cells[x, y].SetAdjacentMines(count);
            }
        }
    }
    
    #endregion

    #region 格子事件回调

    /// <summary>
    /// 格子被按下时的回调
    /// 目前未实现具体功能，可用于扩展按下效果
    /// </summary>
    /// <param name="cell">被按下的格子</param>
    public void OnCellPressed(Cell cell)
    {
        // 可扩展：实现按下多个格子的高亮效果
    }

    /// <summary>
    /// 格子被释放时的回调
    /// 目前未实现具体功能，可用于扩展释放效果
    /// </summary>
    /// <param name="cell">被释放的格子</param>
    public void OnCellReleased(Cell cell)
    {
        // 可扩展：实现释放效果
    }

    /// <summary>
    /// 格子被揭开时的回调
    /// 处理第一次点击保护、统计揭开数量、检查胜利条件
    /// </summary>
    /// <param name="cell">被揭开的格子</param>
    public void OnCellRevealed(Cell cell)
    {
        // 处理第一次点击
        if (isFirstClick)
        {
            isFirstClick = false;
            // 在第一次点击后放置地雷，确保第一次点击安全
            PlaceMines(cell.x, cell.y);
            OnFirstClickMade?.Invoke();
        }

        // 统计揭开的格子数量
        revealedCount++;
        
        // 检查是否胜利
        CheckWinCondition();
    }

    /// <summary>
    /// 踩到地雷时的回调
    /// 处理游戏失败逻辑
    /// </summary>
    /// <param name="cell">踩到的地雷格子</param>
    public void OnMineHit(Cell cell)
    {
        isGameOver = true;
        
        // 高亮显示踩到的地雷（红色背景）
        cell.HighlightMine();
        
        // 显示所有地雷
        RevealAllMines();
        
        // 触发游戏失败事件
        OnGameLose?.Invoke();
    }

    /// <summary>
    /// 放置旗帜时的回调
    /// 更新旗帜计数并通知UI
    /// </summary>
    public void OnFlagPlaced()
    {
        flaggedCount++;
        // 通知UI更新剩余雷数显示
        OnFlagCountChanged?.Invoke(mineCount - flaggedCount);
    }

    /// <summary>
    /// 移除旗帜时的回调
    /// 更新旗帜计数并通知UI
    /// </summary>
    public void OnFlagRemoved()
    {
        flaggedCount--;
        // 通知UI更新剩余雷数显示
        OnFlagCountChanged?.Invoke(mineCount - flaggedCount);
    }
    
    #endregion

    #region 游戏逻辑方法

    /// <summary>
    /// 展开相邻格子
    /// 当揭开一个空白格子（周围无雷）时，自动展开相邻的所有格子
    /// 这是扫雷游戏的核心机制之一
    /// </summary>
    /// <param name="x">中心格子的X坐标</param>
    /// <param name="y">中心格子的Y坐标</param>
    public void RevealAdjacentCells(int x, int y)
    {
        // 检查8个相邻方向
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                // 跳过自身
                if (dx == 0 && dy == 0) continue;

                int nx = x + dx;
                int ny = y + dy;

                // 检查边界
                if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                {
                    // 只展开未揭开且未标记的格子
                    if (!cells[nx, ny].IsRevealed && !cells[nx, ny].IsFlagged)
                    {
                        cells[nx, ny].Reveal();
                    }
                }
            }
        }
    }

    /// <summary>
    /// 显示所有地雷
    /// 游戏结束时调用，显示所有地雷的位置
    /// </summary>
    private void RevealAllMines()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (cells[x, y].IsMine)
                {
                    cells[x, y].ShowMine();
                }
            }
        }
    }

    /// <summary>
    /// 检查胜利条件
    /// 当揭开的格子数量等于总格子数减去地雷数时，玩家获胜
    /// </summary>
    private void CheckWinCondition()
    {
        int totalCells = width * height;
        if (revealedCount == totalCells - mineCount)
        {
            isGameOver = true;
            OnGameWin?.Invoke();
        }
    }
    
    #endregion

    #region 公共接口方法

    /// <summary>
    /// 检查是否可以交互
    /// 游戏结束时禁止交互
    /// </summary>
    /// <returns>true表示可以交互，false表示游戏已结束</returns>
    public bool CanInteract()
    {
        return !isGameOver;
    }

    /// <summary>
    /// 获取剩余旗帜数量
    /// </summary>
    /// <returns>剩余未标记的地雷数量</returns>
    public int GetRemainingFlags()
    {
        return mineCount - flaggedCount;
    }

    /// <summary>
    /// 重置网格
    /// 使用当前难度设置重新开始游戏
    /// </summary>
    public void ResetGrid()
    {
        InitializeGrid(width, height, mineCount);
    }
    
    #endregion
}
