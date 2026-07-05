using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveLoadSystem
{
    public Vector3 playerPosition;
    public string mapBoundary;
    public List<InventorySaveLoadSystem> inventory;
    public List<ChestSaveData> chestSaveData;
}

[System.Serializable]
public class ChestSaveData
{
    public string chestId;
    public bool isOpened;
}