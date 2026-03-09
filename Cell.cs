using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// 格子状态枚举
/// 定义了格子的四种可能状态
/// </summary>
public enum CellState
{
    /// <summary>隐藏状态 - 格子未被揭开，显示为普通方块</summary>
    Hidden,
    /// <summary>已揭开状态 - 格子已被点击揭开，显示数字或空白</summary>
    Revealed,
    /// <summary>旗帜标记状态 - 玩家右键标记为雷</summary>
    Flagged,
    /// <summary>问号标记状态 - 玩家不确定是否有雷</summary>
    Questioned
}

/// <summary>
/// 格子类 - 扫雷游戏的核心单元
/// 负责处理单个格子的状态管理、点击交互和视觉显示
/// 实现了IPointerClickHandler, IPointerDownHandler, IPointerUpHandler接口来处理鼠标事件
/// </summary>
public class Cell : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
{
    #region UI组件引用
    
    /// <summary>格子的背景图片组件</summary>
    [Header("UI引用")]
    public Image cellImage;
    
    /// <summary>覆盖层图片 - 用于显示格子边框和未揭开状态</summary>
    public Image overlayImage;
    
    /// <summary>数字文本 - 显示周围雷的数量(1-8)</summary>
    public Text numberText;
    
    /// <summary>地雷图片 - 显示地雷图标</summary>
    public Image mineImage;
    
    /// <summary>旗帜图片 - 显示旗帜标记</summary>
    public Image flagImage;
    
    /// <summary>问号图片 - 显示问号标记</summary>
    public Image questionImage;
    
    /// <summary>高亮图片 - 鼠标按下时的高亮效果</summary>
    public Image highlightImage;
    
    #endregion

    #region 格子状态数据
    
    /// <summary>当前格子状态</summary>
    [Header("状态")]
    public CellState currentState = CellState.Hidden;
    
    /// <summary>是否是地雷</summary>
    public bool isMine = false;
    
    /// <summary>周围相邻的地雷数量(0-8)</summary>
    public int adjacentMines = 0;
    
    /// <summary>格子在世界坐标中的X位置(列索引)</summary>
    public int x;
    
    /// <summary>格子在世界坐标中的Y位置(行索引)</summary>
    public int y;
    
    #endregion

    #region 私有变量
    
    /// <summary>网格管理器引用 - 用于通知游戏逻辑</summary>
    private GridManager gridManager;
    
    /// <summary>是否正在被按下(用于高亮效果)</summary>
    private bool isPressed = false;
    
    #endregion

    #region 初始化方法
    
    /// <summary>
    /// 初始化格子
    /// 在格子被创建时调用，设置基本属性和初始状态
    /// </summary>
    /// <param name="manager">网格管理器引用</param>
    /// <param name="posX">X坐标(列索引)</param>
    /// <param name="posY">Y坐标(行索引)</param>
    public void Initialize(GridManager manager, int posX, int posY)
    {
        gridManager = manager;
        x = posX;
        y = posY;
        ResetCell();
    }

    /// <summary>
    /// 重置格子状态
    /// 将格子恢复到初始状态，用于重新开始游戏
    /// </summary>
    public void ResetCell()
    {
        isMine = false;
        adjacentMines = 0;
        currentState = CellState.Hidden;
        UpdateVisuals();
    }
    
    #endregion

    #region 数据设置方法
    
    /// <summary>
    /// 设置格子是否为地雷
    /// </summary>
    /// <param name="mine">true表示是地雷，false表示不是</param>
    public void SetMine(bool mine)
    {
        isMine = mine;
    }

    /// <summary>
    /// 设置周围地雷数量
    /// 根据数量设置显示的数字和对应的颜色
    /// </summary>
    /// <param name="count">周围地雷数量</param>
    public void SetAdjacentMines(int count)
    {
        adjacentMines = count;
        if (adjacentMines > 0)
        {
            numberText.text = adjacentMines.ToString();
            numberText.color = GetNumberColor(adjacentMines);
        }
    }

    /// <summary>
    /// 根据数字获取对应的显示颜色
    /// 经典扫雷游戏中不同数字有不同的颜色
    /// </summary>
    /// <param name="number">地雷数量(1-8)</param>
    /// <returns>对应的颜色</returns>
    private Color GetNumberColor(int number)
    {
        switch (number)
        {
            case 1: return Color.blue;                          // 1 - 蓝色
            case 2: return new Color(0, 0.5f, 0);              // 2 - 绿色
            case 3: return Color.red;                           // 3 - 红色
            case 4: return new Color(0, 0, 0.5f);              // 4 - 深蓝色
            case 5: return new Color(0.5f, 0, 0);              // 5 - 深红色
            case 6: return Color.cyan;                          // 6 - 青色
            case 7: return Color.black;                         // 7 - 黑色
            case 8: return Color.gray;                          // 8 - 灰色
            default: return Color.black;
        }
    }
    
    #endregion

    #region 鼠标事件处理
    
    /// <summary>
    /// 处理鼠标点击事件
    /// 实现IPointerClickHandler接口
    /// 左键点击揭开格子，右键点击标记旗帜
    /// </summary>
    /// <param name="eventData">点击事件数据</param>
    public void OnPointerClick(PointerEventData eventData)
    {
        // 检查是否可以交互
        if (gridManager == null || !gridManager.CanInteract()) return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            // 左键点击 - 揭开格子
            if (currentState == CellState.Hidden)
            {
                Reveal();
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            // 右键点击 - 切换标记状态
            ToggleFlag();
        }
    }

    /// <summary>
    /// 处理鼠标按下事件
    /// 实现IPointerDownHandler接口
    /// 用于显示按下时的高亮效果
    /// </summary>
    /// <param name="eventData">指针事件数据</param>
    public void OnPointerDown(PointerEventData eventData)
    {
        // 只在左键按下且格子处于隐藏状态时显示高亮
        if (eventData.button == PointerEventData.InputButton.Left && currentState == CellState.Hidden)
        {
            isPressed = true;
            if (highlightImage != null)
                highlightImage.enabled = true;
            gridManager.OnCellPressed(this);
        }
    }

    /// <summary>
    /// 处理鼠标抬起事件
    /// 实现IPointerUpHandler接口
    /// 用于取消按下时的高亮效果
    /// </summary>
    /// <param name="eventData">指针事件数据</param>
    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        if (highlightImage != null)
            highlightImage.enabled = false;
        gridManager.OnCellReleased(this);
    }
    
    #endregion

    #region 游戏逻辑方法
    
    /// <summary>
    /// 揭开格子
    /// 核心游戏逻辑：揭开格子并根据内容执行相应操作
    /// </summary>
    public void Reveal()
    {
        // 只能揭开隐藏状态的格子
        if (currentState != CellState.Hidden) return;

        currentState = CellState.Revealed;
        UpdateVisuals();

        if (isMine)
        {
            // 踩到地雷 - 游戏结束
            gridManager.OnMineHit(this);
        }
        else
        {
            // 安全格子 - 通知管理器
            gridManager.OnCellRevealed(this);
            
            // 如果周围没有地雷，自动展开相邻格子
            if (adjacentMines == 0)
            {
                gridManager.RevealAdjacentCells(x, y);
            }
        }
    }

    /// <summary>
    /// 切换标记状态
    /// 循环切换：隐藏 -> 旗帜 -> 问号 -> 隐藏
    /// </summary>
    public void ToggleFlag()
    {
        // 已揭开的格子不能标记
        if (currentState == CellState.Revealed) return;

        switch (currentState)
        {
            case CellState.Hidden:
                // 隐藏 -> 旗帜
                currentState = CellState.Flagged;
                gridManager.OnFlagPlaced();
                break;
            case CellState.Flagged:
                // 旗帜 -> 问号
                currentState = CellState.Questioned;
                gridManager.OnFlagRemoved();
                break;
            case CellState.Questioned:
                // 问号 -> 隐藏
                currentState = CellState.Hidden;
                break;
        }
        UpdateVisuals();
    }
    
    #endregion

    #region 视觉更新方法
    
    /// <summary>
    /// 更新视觉显示
    /// 根据当前状态更新所有UI元素的显示
    /// </summary>
    public void UpdateVisuals()
    {
        // 确保背景图片始终显示
        if (cellImage != null)
            cellImage.enabled = true;

        // 数字文本：仅在已揭开、有数字、不是地雷时显示
        if (numberText != null)
            numberText.enabled = currentState == CellState.Revealed && adjacentMines > 0 && !isMine;

        // 地雷图片：仅在已揭开且是地雷时显示
        if (mineImage != null)
            mineImage.enabled = currentState == CellState.Revealed && isMine;

        // 旗帜图片：仅在旗帜状态时显示
        if (flagImage != null)
            flagImage.enabled = currentState == CellState.Flagged;

        // 问号图片：仅在问号状态时显示
        if (questionImage != null)
            questionImage.enabled = currentState == CellState.Questioned;

        // 覆盖层：在非揭开状态时显示
        if (overlayImage != null)
            overlayImage.enabled = currentState == CellState.Hidden || currentState == CellState.Flagged || currentState == CellState.Questioned;

        // 根据状态设置背景颜色
        if (currentState == CellState.Revealed)
        {
            // 已揭开 - 浅灰色背景
            if (cellImage != null)
                cellImage.color = new Color(0.8f, 0.8f, 0.8f);
        }
        else
        {
            // 未揭开 - 较亮的灰色背景
            if (cellImage != null)
                cellImage.color = new Color(0.9f, 0.9f, 0.9f);
        }
    }

    /// <summary>
    /// 显示地雷
    /// 游戏结束时显示所有地雷
    /// </summary>
    public void ShowMine()
    {
        if (isMine && mineImage != null)
        {
            mineImage.enabled = true;
        }
    }

    /// <summary>
    /// 高亮显示地雷
    /// 用于标记玩家踩中的地雷（红色背景）
    /// </summary>
    public void HighlightMine()
    {
        if (isMine && cellImage != null)
        {
            cellImage.color = Color.red;
        }
    }
    
    #endregion

    #region 属性访问器
    
    /// <summary>获取格子是否已揭开</summary>
    public bool IsRevealed => currentState == CellState.Revealed;
    
    /// <summary>获取格子是否被标记为旗帜</summary>
    public bool IsFlagged => currentState == CellState.Flagged;
    
    /// <summary>获取格子是否是地雷</summary>
    public bool IsMine => isMine;
    
    #endregion
}
