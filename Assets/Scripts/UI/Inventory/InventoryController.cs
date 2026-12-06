using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController
{
    public InventoryController(InventorySlotData inventorySlotData)
    {
        this.inventorySlotData = inventorySlotData;
    }
    private InventorySlotData inventorySlotData;
    public List<InventorySlotItem> GetItemsByType(int itemType)
    {
        return inventorySlotData.GetInventorySlotItemsByType(itemType);
    }


    public bool DeleteItems(List<string> selectedDeleteUid)
    {
        if (selectedDeleteUid == null || selectedDeleteUid.Count == 0)
            return false;
        inventorySlotData.DeletePackageItems(selectedDeleteUid);
        selectedDeleteUid.Clear();
        return true;
    }

    public bool ConsumeMaterials(
    Dictionary<string, int> materialUsage)
    {
        List<InventorySlotItem> materials = GetItemsByType(GameConst.InventoryMaterialType);

        // Reduce count
        foreach (var pair in materialUsage)
        {
            InventorySlotItem item =
                materials.Find(x => x.uid == pair.Key);

            item.num -= pair.Value;
            if (item.num <= 0){
                RemoveEmptyMaterial(item.uid);
            }
        }

        // Remove all items with amount 0
        //materials.RemoveAll(x => x.num <= 0);

        return true;
    }

    public void ConfirmWeaponEnhance(string weaponUid, Dictionary<string, int> materialSelectionPair)
    {
        int totalExpGain = 0;
        InventorySlotItem weaponData = inventorySlotData.GetInventoryItemByUId(weaponUid);
        foreach (var materialPair in materialSelectionPair)
        {
            int materialTypeId = inventorySlotData.GetInventoryItemByUId(materialPair.Key).id;
            int materialSingleExp = inventorySlotData.GetPackageTableItemById(materialTypeId).expGain;
            int materialCount = materialPair.Value;
            totalExpGain += materialSingleExp * materialCount;
        }
        weaponData.exp += totalExpGain;
        Debug.Log("total exp gain: " + totalExpGain.ToString());
    }

    private void RemoveEmptyMaterial(string uid)
    {
        inventorySlotData.DeletePackageItem(uid);
    }
}
