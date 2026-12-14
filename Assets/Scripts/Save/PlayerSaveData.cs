using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerSaveData
{
    public PlayerPosition playerPosition;
    public List<InventorySaveItem> inventory;
}

[Serializable]
public struct PlayerPosition
{
    public float x;
    public float y;
    public float z;
}

[Serializable]
public class InventorySaveItem
{
    public int itemId;
    public int num;
    public int exp;
}

[Serializable]
public class SaveResponse
{
    public bool success;
    public PlayerSaveData saveData;
}