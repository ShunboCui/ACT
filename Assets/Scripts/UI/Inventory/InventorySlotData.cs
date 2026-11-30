using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventorySlotData
{
    private InventorySlotData()
    {
        // Optional initialization, for example: items = new List<PackageLocalItem>();
    }

    private static InventorySlotData _instance;

    public static InventorySlotData Instance {
        get { 
            if (_instance == null)
            {
                _instance = new InventorySlotData();
            }
            return _instance; 
        }
    }

    public List<InventorySlotItem> items;

    public void SaveInventory()
    {
        string inventoryJson = JsonUtility.ToJson(this);
        PlayerPrefs.SetString("InventorySaveData", inventoryJson);
        PlayerPrefs.Save();
    }

    public List<InventorySlotItem> LoadInventory()
    {
        if (items != null)
        {
            return items;
        }

        //No save from database
        if (PlayerSaveManager.Instance == null ||
            !PlayerSaveManager.Instance.IsLoaded)
        {
            Debug.Log("No save in database, using default player data");
            if (PlayerPrefs.HasKey("InventorySaveData"))
            {
                string inventoryJson = PlayerPrefs.GetString("InventorySaveData");
                InventorySlotData packageLocalData = JsonUtility.FromJson<InventorySlotData>(inventoryJson);
                items = packageLocalData.items;
                return items;
            }
            else
            {
                items = new List<InventorySlotItem>();
                return items;
            }
        }

        PlayerSaveData save = PlayerSaveManager.Instance.CurrentSave;
        List<InventorySlotItem> inventoryList = new List<InventorySlotItem>();
        for (int i = 0; i < save.inventory.Count; i++)
        {
            InventorySaveItem item = save.inventory[i];
            inventoryList.Add(new InventorySlotItem(item.itemId, item.num, item.exp));
        }
        items = inventoryList;
        return inventoryList;
    }
}

[System.Serializable]
public class InventorySlotItem
{
    public InventorySlotItem()
    {
    }
    public InventorySlotItem(int id, int count, int exp)
    {
        this.uid = System.Guid.NewGuid().ToString();
        this.id = id;
        this.num = count;
        this.exp = exp;
    }

    public string uid;
    public int id;
    public int num;
    public int level {
        get { return getLevel(exp); }
    }
    public int exp;
    public bool isNew;
    public override string ToString()
    {
        return string.Format("[id]:{0} [num]:{1} [exp]:{2}", id, num, exp);
    }

    private int getLevel(int exp)
    {
        int res = 1;
        res += (int)(exp / 2000);
        return res;
    }
}