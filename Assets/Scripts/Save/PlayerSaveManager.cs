using UnityEngine;

public class PlayerSaveManager : MonoBehaviour
{
    public static PlayerSaveManager Instance { get; private set; }

    public PlayerSaveData CurrentSave { get; private set; }

    public bool IsLoaded { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadSave(PlayerSaveData saveData)
    {
        CurrentSave = saveData;
        IsLoaded = true;

        Debug.Log("Player save loaded");
        Debug.Log("Position：" + CurrentSave.playerPosition);
        Debug.Log("Inventory item count：" + CurrentSave.inventory.Count);
    }

    public void ClearSave()
    {
        CurrentSave = null;
        IsLoaded = false;
    }
}
