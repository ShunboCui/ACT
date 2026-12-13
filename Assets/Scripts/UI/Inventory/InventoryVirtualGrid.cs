using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryVirtualGrid : MonoBehaviour
{
    [SerializeField] private int bufferRows = 1;

    private ScrollRect inventoryScrollRect;
    private RectTransform scrollContent;
    private RectTransform scrollViewport;

    private GridLayoutGroup gridLayout;

    private GameObject InventorySlotItemPrefab;

    private Vector2 cellSize;
    private Vector2 cellSpacing;
    private RectOffset cellPadding;

    private int columnCount;
    private int poolRowCount;
    private int requiredPoolCount;

    private int lastStartRow = -1;
    private InventoryPanel uiParent;
    private List<InventorySlotItem> currentItems = new List<InventorySlotItem>();
    public List<InventorySlotView> slotPool = new List<InventorySlotView>();

    private void Awake()
    {
        inventoryScrollRect = gameObject.GetComponent<ScrollRect>();
        scrollContent = inventoryScrollRect.content;
        scrollViewport = inventoryScrollRect.viewport;

        ContentSizeFitter fitter = scrollContent.GetComponent<ContentSizeFitter>();
        if (fitter != null) { fitter.enabled = false; }

        //Previous grid layout
        gridLayout = scrollContent.GetComponent<GridLayoutGroup>();
        if (gridLayout == null)
        {
            Debug.LogError("GridLayout missing under ScrollContent!");
            return;
        }

        cellSize = gridLayout.cellSize;
        cellSpacing = gridLayout.spacing;

        cellPadding = new RectOffset(
            gridLayout.padding.left,
            gridLayout.padding.right,
            gridLayout.padding.top,
            gridLayout.padding.bottom
            );

        gridLayout.enabled = false;
        scrollContent.anchorMin = new Vector2(0, 1);
        scrollContent.anchorMax = new Vector2(1, 1);
        scrollContent.pivot = new Vector2(0.5f, 1);

        inventoryScrollRect.onValueChanged.AddListener(OnScroll);
    }

    public void RefreshScroll(List<InventorySlotItem> itemList, InventoryPanel uiParent)
    {
        this.uiParent = uiParent;
        currentItems = itemList;
        InventorySlotItemPrefab = uiParent.InventorySlotUIPrefab;

        CalculateLayout();
        CreatePool();
        lastStartRow = -1;
        RefreshVisibleItems();
    }

    private void CalculateLayout()
    {
        float availableWidth = scrollViewport.rect.width - cellPadding.left - cellPadding.right;

        if (gridLayout.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
        {
            //Reuse previous fixed column count
            columnCount = gridLayout.constraintCount;
        }
        else
        {
            //Calculate for column count
            columnCount = Mathf.Max(
                1,
                Mathf.FloorToInt((availableWidth + cellSpacing.x) / (cellSize.x + cellSpacing.x)));
        }

        float rowHeight = cellSize.y + cellSpacing.y;
        //Visible row count
        poolRowCount = Mathf.CeilToInt(scrollViewport.rect.height / rowHeight) + bufferRows * 2 + 1;

        requiredPoolCount = Mathf.Min(poolRowCount * columnCount, currentItems.Count);

        int totalRows = Mathf.CeilToInt(currentItems.Count / (float)columnCount);
        float contentHeight = cellPadding.top + cellPadding.bottom + totalRows * cellSize.y + Mathf.Max(0, totalRows - 1) * cellSpacing.y;

        scrollContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentHeight);
    }

    private void CreatePool()
    {
        slotPool = new List<InventorySlotView>();
        for (int i = scrollContent.childCount - 1; i >= 0; i--)
        {
            GameObject childObject = scrollContent.GetChild(i).gameObject;
            Destroy(childObject);
        }

        while (slotPool.Count <= requiredPoolCount)
        {
            GameObject slotObject = Instantiate(InventorySlotItemPrefab, scrollContent);

            InventorySlotView slot = slotObject.GetComponent<InventorySlotView>();

            RectTransform rect = slotObject.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = cellSize;
            slotObject.SetActive(false);
            slotPool.Add(slot);
        }
    }

    private void OnScroll(Vector2 position)
    {
        float rowHeight = cellSize.y + cellSpacing.y;

        float scrollY = Mathf.Max(0, scrollContent.anchoredPosition.y);

        int startRow = Mathf.Max(0, Mathf.FloorToInt(scrollY / rowHeight) - bufferRows);

        //Bind data only when crossing the row
        if (startRow != lastStartRow)
        {
            RefreshVisibleItems();
        }
    }

    private void RefreshVisibleItems()
    {
        float rowHeight = cellSize.y + cellSpacing.y;

        //Current distance that content scrolled down
        float scrollY = Mathf.Max(0, scrollContent.anchoredPosition.y);

        //Calculate for the first row
        int startRow = Mathf.Max(
            0,
            Mathf.FloorToInt(scrollY / rowHeight) - bufferRows);

        int startIndex = startRow * columnCount;

        for (int i = 0; i < slotPool.Count; i++)
        {
            InventorySlotView slot = slotPool[i];

            if (i >= requiredPoolCount)
            {
                slot.gameObject.SetActive(false);
                continue;
            }

            int itemIndex = startIndex + i;

            // No item data
            if (itemIndex >= currentItems.Count)
            {
                slot.gameObject.SetActive(false);
                continue;
            }

            InventorySlotItem item = currentItems[itemIndex];
            slot.gameObject.SetActive(true);

            int row = itemIndex / columnCount;
            int column = itemIndex % columnCount;

            RectTransform rect = slot.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(
                cellPadding.left + column * (cellSize.x + cellSpacing.x),
                -cellPadding.top - row * (cellSize.y + cellSpacing.y)
                );

            //Bind item data
            slot.Refresh(item, uiParent);
        }

        lastStartRow = startRow;
    }
}
