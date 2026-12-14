using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryVirtualGrid : MonoBehaviour
{
    [SerializeField] private int bufferRowsCount = 1;

    private ScrollRect inventoryScrollRect;
    private RectTransform scrollContent;
    private RectTransform scrollViewport;

    private GridLayoutGroup gridLayout;

    private GameObject InventorySlotItemPrefab;

    private Vector2 cellSize;
    private Vector2 cellSpacing;
    private RectOffset cellPadding;
    private float rowHeight;

    private int columnCount;
    private int poolRowCount;
    private int requiredPoolCount;

    private int previousTopRow = -1;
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
        rowHeight = cellSize.y + cellSpacing.y;

        gridLayout.enabled = false;

        inventoryScrollRect.onValueChanged.AddListener(OnScroll);
    }

    public void RefreshScroll(List<InventorySlotItem> itemList, InventoryPanel uiParent)
    {
        this.uiParent = uiParent;
        currentItems = itemList;
        InventorySlotItemPrefab = uiParent.InventorySlotUIPrefab;

        CalculateLayout();
        CreatePool();
        previousTopRow = -1;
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
            columnCount = Mathf.Max(1, Mathf.FloorToInt((availableWidth + cellSpacing.x) / (cellSize.x + cellSpacing.x)));
        }

        //Visible row count
        poolRowCount = Mathf.CeilToInt(scrollViewport.rect.height / rowHeight) + bufferRowsCount * 2;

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

        while (slotPool.Count < requiredPoolCount)
        {
            GameObject slotObject = Instantiate(InventorySlotItemPrefab, scrollContent);

            RectTransform rect = slotObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = cellSize;
            slotObject.SetActive(false);

            InventorySlotView slot = slotObject.GetComponent<InventorySlotView>();
            slotPool.Add(slot);
        }
    }

    private void OnScroll(Vector2 position)
    {
        //Position gain on Y axis
        float scrollY = Mathf.Max(0, scrollContent.anchoredPosition.y);

        int topRow = Mathf.Max(0, Mathf.FloorToInt(scrollY / rowHeight));
        //Debug.Log("Scroll distance: " + scrollY + "row on the top: " + topRow);

        //Bind data only when crossing the row
        if (topRow != previousTopRow)
        {
            RefreshVisibleItems();
        }
    }

    private void RefreshVisibleItems()
    {
        //Current distance that content scrolled down
        float scrollY = Mathf.Max(0, scrollContent.anchoredPosition.y);

        //Calculate for the first row
        int topRow = Mathf.Max(0, Mathf.FloorToInt(scrollY / rowHeight));

        int startIndex = topRow * columnCount;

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
                break;
            }

            InventorySlotItem item = currentItems[itemIndex];
            slot.gameObject.SetActive(true);

            int row = itemIndex / columnCount;
            int column = itemIndex % columnCount;

            RectTransform rect = slot.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(
                cellPadding.left + column * (cellSize.x + cellSpacing.x),
                - cellPadding.top - row * (cellSize.y + cellSpacing.y)
                );

            //Bind item data
            slot.Refresh(item, uiParent);
        }

        previousTopRow = topRow;
    }
}
