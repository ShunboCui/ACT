using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ItemDetailPanel : BasePanel
{
    private Transform UIDetailCard;
    private Transform UICloseButton;
    private Transform UIEquipButton;
    private Transform UIDetailsLayer;
    private Transform UIEnhanceLayer;
    private Transform UIEnhanceLevelLabel;
    private Transform UIDetailsSwitchButton;
    private Transform UIEnhanceSwitchButton;
    private Transform UIConfirmEnhanceButton;
    private Transform UIMaterialList;
    private InventoryController controller;

    private InventoryPanel inventoryPanel;
    private InventorySlotItem chosenItem;
    public GameObject MaterialItemPrefab;
    public Dictionary<string, int> materialUidSelectionPair;

    private string _chooseUid;

    public string ChooseUID
    {
        get
        {
            return _chooseUid;
        }
        set
        {
            _chooseUid = value;
            RefreshDetailCard();
        }
    }

    protected override void Awake()
    {
        base.Awake();
        controller = new InventoryController(InventorySlotData.Instance);
        InitUI();
        UIDetailsLayer.gameObject.SetActive(true);
        UIEnhanceLayer.gameObject.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryPanel = UIManager.Instance.GetPanel<InventoryPanel>("InventoryPanel");
        RefreshUI();
        materialUidSelectionPair = new Dictionary<string, int>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void InitUI()
    {
        InitUIName();
        InitClick();
        UIButtonVisualStyle.Apply(transform, false);
        ApplyEnhanceLevelStyle();
    }

    private void ApplyEnhanceLevelStyle()
    {
        Text levelText = UIEnhanceLevelLabel.GetComponent<Text>();
        if (levelText == null)
        {
            return;
        }

        RectTransform levelRect = levelText.rectTransform;
        levelRect.sizeDelta = new Vector2(240f, 100f);
        levelText.fontSize = 32;
        levelText.fontStyle = FontStyle.Bold;
        levelText.alignment = TextAnchor.MiddleCenter;
        levelText.horizontalOverflow = HorizontalWrapMode.Overflow;
        levelText.verticalOverflow = VerticalWrapMode.Overflow;
        levelText.color = new Color(1f, 0.84f, 0.47f, 1f);

        Shadow shadow = levelText.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = levelText.gameObject.AddComponent<Shadow>();
        }
        shadow.effectColor = new Color(0.02f, 0.04f, 0.08f, 0.82f);
        shadow.effectDistance = new Vector2(2f, -3f);
        shadow.useGraphicAlpha = true;

        Outline outline = levelText.GetComponent<Outline>();
        if (outline == null)
        {
            outline = levelText.gameObject.AddComponent<Outline>();
        }
        outline.effectColor = new Color(0.27f, 0.15f, 0.04f, 0.9f);
        outline.effectDistance = new Vector2(1f, 1f);
        outline.useGraphicAlpha = true;
    }

    private void RefreshUI()
    {
        ChooseUID = inventoryPanel.ChooseUID;
        int itemId = InventorySlotData.Instance.GetInventoryItemByUId(ChooseUID).id;
        bool isWeapon =  InventorySlotData.Instance.GetPackageTableItemById(itemId).type == GameConst.InventoryWeaponType;
        UIEnhanceSwitchButton.gameObject.SetActive(isWeapon);
        UIEquipButton.gameObject.SetActive(isWeapon);
        RefreshEnhanceLevel();
    }

    private void InitUIName()
    {
        UIDetailCard = transform.Find("Center/Details/DetailCard");
        UICloseButton = transform.Find("TopRight/Close");
        UIEquipButton = transform.Find("Center/Details/Equip");
        UIDetailsLayer = transform.Find("Center/Details");
        UIEnhanceLayer = transform.Find("Center/Enhance");
        UIMaterialList = transform.Find("Center/Enhance/Materials");
        UIDetailsSwitchButton = transform.Find("Left/Details");
        UIEnhanceSwitchButton = transform.Find("Left/Enhance");
        UIEnhanceLevelLabel = transform.Find("Center/Enhance/Level/Text");
        UIConfirmEnhanceButton = transform.Find("Center/Enhance/Level/Confirm");
    }

    private void InitClick()
    {
        UICloseButton.GetComponent<Button>().onClick.AddListener(OnClickClose);
        UIEquipButton.GetComponent<Button>().onClick.AddListener(EquipWeapon);
        UIDetailsSwitchButton.GetComponent<Button>().onClick.AddListener(SwitchToDetails);
        UIEnhanceSwitchButton.GetComponent<Button>().onClick.AddListener(SwitchToEnhance);
        UIConfirmEnhanceButton.GetComponent<Button>().onClick.AddListener(ConfirmEnhance);
    }

    private void RefreshDetailCard()
    {
        chosenItem = InventorySlotData.Instance.GetInventoryItemByUId(_chooseUid);
        UIDetailCard.GetComponent<ItemDetailCard>().Refresh(chosenItem, this);
    }

    // Esc / back: same as the close button (refreshes the inventory panel).
    protected override void OnBack()
    {
        OnClickClose();
    }

    private void OnClickClose()
    {
        ClosePanel();
        inventoryPanel.RefreshUI();
        inventoryPanel.ChooseUID = ChooseUID;
    }

    private void EquipWeapon()
    {
        WeaponController.Instance.EquipWeapon(chosenItem);
    }

    private void SwitchToDetails()
    {
        UIEnhanceLayer.gameObject.SetActive(false);
        UIDetailsLayer.gameObject.SetActive(true);
    }

    private void SwitchToEnhance()
    {
        UIDetailsLayer.gameObject.SetActive(false);
        UIEnhanceLayer.gameObject.SetActive(true);
        RefreshMaterialSlots();
    }

    private void RefreshMaterialSlots()
    {
        for (int i = 0; i < UIMaterialList.childCount; i++)
        {
            Destroy(UIMaterialList.GetChild(i).gameObject);
        }
        materialUidSelectionPair.Clear();

        List<InventorySlotItem> inventoryMaterialItems = controller.GetItemsByType(GameConst.InventoryMaterialType);
        if (inventoryMaterialItems.Count == 0) return;

        foreach (InventorySlotItem inventoryMaterialItem in inventoryMaterialItems)
        {
            Transform MaterialUIItem = Instantiate(MaterialItemPrefab.transform, UIMaterialList) as Transform;
            MaterialSlotView materialSlotView = MaterialUIItem.GetComponent<MaterialSlotView>();

            materialUidSelectionPair.Add(inventoryMaterialItem.uid, 0);
            materialSlotView.Refresh(inventoryMaterialItem, this);
        }
    }

    public bool TrySelectMaterial(string uid)
    {
        if (materialUidSelectionPair == null)
        {
            materialUidSelectionPair = new Dictionary<string, int>();
        }

        if (materialUidSelectionPair.Count == 0 || !materialUidSelectionPair.ContainsKey(uid))
        {
            materialUidSelectionPair.Add(uid, 1);
            return true;
        }
        else {
            int materialCountLimit = InventorySlotData.Instance.GetInventoryItemByUId(uid).num;
            if (materialUidSelectionPair[uid] < materialCountLimit)
            {
                materialUidSelectionPair[uid] += 1;
                return true;
            }
            else return false;
        }
    }

    private void RefreshEnhanceLevel()
    {
        UIEnhanceLevelLabel.GetComponent<Text>().text = "<size=24>LEVEL</size>\n<size=42>" + chosenItem.level.ToString() + "</size>";
    }

    private void ConfirmEnhance()
    {
        controller.ConfirmWeaponEnhance(chosenItem.uid, materialUidSelectionPair);
        controller.ConsumeMaterials(materialUidSelectionPair);
        if (materialUidSelectionPair.Count > 0)
        {
            foreach (string uid in materialUidSelectionPair.Keys.ToList())
            {
                materialUidSelectionPair[uid] = 0;
            }
        }

        RefreshMaterialSlots();
        RefreshEnhanceLevel();
        RefreshDetailCard();
        InventorySlotData.Instance.SaveInventory();
    }
}
