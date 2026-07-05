using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor.Overlays;
using UnityEngine;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private InventoryController invControl;
    private Chest[] chests;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       InitializeComponents();

        LoadGame();
    }

    private void InitializeComponents()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        invControl = FindObjectOfType<InventoryController>();
        chests = FindObjectsOfType<Chest>();
    }

    public void SaveGame()
    {
        SaveLoadSystem saveData = new SaveLoadSystem
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            mapBoundary = FindObjectOfType<CinemachineConfiner2D>().BoundingShape2D.gameObject.name,
            inventory = invControl.GetInventoryItems(),
            chestSaveData = GetChestState()
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }

    private List<ChestSaveData> GetChestState()
    {
        List<ChestSaveData> chestStates = new List<ChestSaveData>();

        foreach(Chest chest in chests)
        {
            ChestSaveData chestSaveData = new ChestSaveData
            {
                chestId = chest.ChestId,
                isOpened = chest.IsOpened
            };
            chestStates.Add(chestSaveData);
        }

        return chestStates;
    }

    public void LoadGame() {
        if (File.Exists(saveLocation)) {
            SaveLoadSystem saveData = JsonUtility.FromJson<SaveLoadSystem>(File.ReadAllText(saveLocation));

            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;

            FindObjectOfType<CinemachineConfiner2D>().BoundingShape2D = GameObject.Find(saveData.mapBoundary).GetComponent<PolygonCollider2D>();

            MapControllerManual.Instance?.HighlightArea(saveData.mapBoundary);

            invControl.SetInventoryItems(saveData.inventory);

            LoadChestState(saveData.chestSaveData);
        }
        else
        {
            invControl.SetInventoryItems(new List<InventorySaveLoadSystem>());

            SaveGame();
        }
    }

    private void LoadChestState(List<ChestSaveData> chestStates)
    {
        foreach(Chest chest in chests)
        {
            ChestSaveData chestSaveData = chestStates.FirstOrDefault(c => c.chestId == chest.ChestId);

            if(chestSaveData != null)
            {
                chest.SetOpened(chestSaveData.isOpened);
            }
        }
    }
}
