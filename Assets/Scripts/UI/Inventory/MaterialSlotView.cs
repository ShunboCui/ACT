using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MaterialSlotView : MonoBehaviour, IPointerClickHandler
{
    private Transform UIIcon;
    private Transform UICount;
    private ItemDetailPanel uiParent;
    private PackageTableItem packageTableItem;
    private InventorySlotItem inventoryMaterialItem;
    //private int selectedCount;


    private void Awake()
    {
        InitUI();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void InitUI()
    {
        InitUIName();
    }

    private void InitUIName()
    {
        UICount = transform.Find("Top/SelectedNumber");
        UIIcon = transform.Find("Center/Icon");
        Debug.Log(UICount);
        Debug.Log(UIIcon);
    }

    public void Refresh(InventorySlotItem inventoryMaterialItem, ItemDetailPanel uiParent)
    {
        this.inventoryMaterialItem = inventoryMaterialItem;
        this.packageTableItem = InventorySlotData.Instance.GetPackageTableItemById(inventoryMaterialItem.id);
        this.uiParent = uiParent;

        //Image of the item
        Texture2D t = (Texture2D)Resources.Load(this.packageTableItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
        UIIcon.GetComponent<Image>().sprite = temp;

        RefreshNumber();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //if (selectedCount >= totalCount) return;
        //selectedCount += 1;
        bool addedCount = uiParent.TrySelectMaterial(inventoryMaterialItem.uid);
        //uiParent.totalExpGain += packageTableItem.expGain;
        if (addedCount) RefreshNumber();
    }

    private void RefreshNumber()
    {
        UICount.GetComponent<Text>().text = uiParent.materialUidSelectionPair[inventoryMaterialItem.uid].ToString() + "/" + inventoryMaterialItem.num.ToString();
    }
}
