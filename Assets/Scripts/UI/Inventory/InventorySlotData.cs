using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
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

    private PackageTable packageTable;
    public List<InventorySlotItem> items;
    bool sort;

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

    public PackageTable GetPackageTable()
    {
        if (packageTable == null)
        {
            packageTable = Resources.Load<PackageTable>("TableData/PackageTable");
        }
        return packageTable;
    }

    /*
    public List<InventorySlotItem> GetLocalData()
    {
        List<InventorySlotItem> myList;
        myList = InventorySlotData.Instance.LoadInventory();
        return myList;
    }*/

    public PackageTableItem GetPackageTableItemById(int id)
    {
        List<PackageTableItem> DataList = GetPackageTable().DataList;
        foreach (PackageTableItem DataItem in DataList)
        {
            if (DataItem.id == id)
            {
                return DataItem;
            }
        }
        return null;
    }

    public InventorySlotItem GetInventoryItemByUId(string uid)
    {
        List<InventorySlotItem> DataList = LoadInventory();
        foreach (InventorySlotItem DataItem in DataList)
        {
            if (DataItem.uid == uid)
            {
                return DataItem;
            }
        }
        return null;
    }

    public List<InventorySlotItem> GetInventorySaveData()
    {
        return LoadInventory();
    }

    public List<InventorySlotItem> GetSortedInventorySlotItems()
    {
        List<InventorySlotItem> localItems = new List<InventorySlotItem>();
        localItems = LoadInventory();
        localItems.Sort(new InventoryItemComparer());
        return localItems;

    }

    public List<PackageTableItem> GetPackageTableByType(int itemType)
    {
        List<PackageTableItem> packageItems = new List<PackageTableItem>();
        foreach (PackageTableItem packageItem in Instance.GetPackageTable().DataList)
        {
            if (packageItem.type == itemType)
            {
                packageItems.Add(packageItem);
            }
        }
        return packageItems;
    }

    public InventorySlotItem GetFirstWeapon()
    {
        List<InventorySlotItem> dataList = GetInventorySlotItemsByType(GameConst.InventoryWeaponType);
        if (dataList.Count == 0) return null;
        return dataList[0];
    }

    public List<InventorySlotItem> GetInventorySlotItemsByType(int itemType)
    {
        List<PackageTableItem> tableItems = GetPackageTableByType(itemType);
        List<int> typeIds = new List<int>();
        for (int i = 0; i < tableItems.Count; i++)
        {
            typeIds.Add(tableItems[i].id);
        }

        List<InventorySlotItem> localItems = GetSortedInventorySlotItems();
        List<InventorySlotItem> res = new List<InventorySlotItem>();
        for (int i = 0; i < localItems.Count; i++)
        {
            if (typeIds.Contains(localItems[i].id))
            {
                res.Add(localItems[i]);
            }
        }
        return res;
    }

    public InventorySlotItem PullRandom()
    {
        List<PackageTableItem> packageItems = GetPackageTableByType(GameConst.InventoryWeaponType);
        int index = UnityEngine.Random.Range(0, packageItems.Count);
        PackageTableItem randomItem = packageItems[index];
        InventorySlotItem packageLocalItem = new InventorySlotItem()
        {
            uid = System.Guid.NewGuid().ToString(),
            id = randomItem.id,
            num = 1,
            exp = 0,
            isNew = true
        };
        items.Add(packageLocalItem);
        SaveInventory();
        return packageLocalItem;
    }

    public List<InventorySlotItem> PullRandom10()
    {
        List<InventorySlotItem> packageLocalItems = new List<InventorySlotItem>();
        for (int i = 0; i < 10; i++)
        {
            InventorySlotItem packageLocalItem = PullRandom();
            packageLocalItems.Add(packageLocalItem);
        }
        if (!sort)
        {
            packageLocalItems.Sort(new InventoryItemComparer());
        }
        return packageLocalItems;
    }

    public void DeletePackageItems(List<string> uids)
    {
        foreach (string uid in uids)
        {
            DeletePackageItem(uid);
        }
        SaveInventory();
    }

    public void DeletePackageItem(string uid)
    {
        InventorySlotItem deleteItem = GetInventoryItemByUId(uid);
        if (deleteItem == null)
        {
            return;
        }
        items.Remove(deleteItem);
    }

    public void ModifyInventoryItemsAmount(Dictionary<string, int> itemPairs)
    {
        foreach (string uid in itemPairs.Keys)
        {
            ModifyInventoryItemAmount(uid, itemPairs[uid]);
        }
    }

    public void ModifyInventoryItemAmount(string uid, int amount)
    {
        InventorySlotItem inventoryItem = items.Find(x => x.uid == uid);
        inventoryItem.num -= amount;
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

public class InventoryItemComparer : IComparer<InventorySlotItem>
{
    public int Compare(InventorySlotItem a, InventorySlotItem b)
    {
        PackageTableItem x = InventorySlotData.Instance.GetPackageTableItemById(a.id);
        PackageTableItem y = InventorySlotData.Instance.GetPackageTableItemById(b.id);

        int lvlComparison = b.level.CompareTo(a.level);

        if (lvlComparison == 0)
        {
            int starComparison = y.star.CompareTo(x.star);

            if (starComparison == 0)
            {
                return y.id.CompareTo(x.id);
            }

            return lvlComparison;
        }

        return lvlComparison;
    }
}

public class GameConst
{
    public const int InventoryWeaponType = 0;

    public const int InventoryFoodType = 1;
    public const int InventoryMaterialType = 2;
}

