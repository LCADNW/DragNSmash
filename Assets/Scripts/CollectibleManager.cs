using UnityEngine;
using System.Collections.Generic;
using static Collectible;
public class CollectibleManager : MonoBehaviour
{
    [SerializeField] private GameTimer gameTimer;
    public static CollectibleManager Instance
    {
        get;
        private set;
    }
    private Dictionary<CollectibleType, int> collectibles =
    new Dictionary<CollectibleType, int>();
    private void Awake()
    {
        // Singleton protection
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Initialize all collectible types to 0
        foreach (CollectibleType type in
       System.Enum.GetValues(typeof(CollectibleType)))
        {
            collectibles[type] = 0;
        }
    }
    public int GetAmount(CollectibleType type)
    {
        if (collectibles.ContainsKey(type))
            return collectibles[type];
        return 0;
    }

private void OnEnable()
    {
        // Subscribe to the collectible event
        CollectibleEventSystem.OnCollectibleCollected += HandleCollectibleCollected;
    }
    private void OnDisable()
    {
        // Unsubscribe from the event
        CollectibleEventSystem.OnCollectibleCollected -= HandleCollectibleCollected;
    }
    private void HandleCollectibleCollected(Collectible.CollectibleType type, int amount)
    {
        if (!collectibles.ContainsKey(type))
      collectibles[type] = 0;
      
        collectibles[type] += amount;
      
        //so now by type access the gametimer ascript function on
        switch (type)
        {
            case CollectibleType.Treasure:
                gameTimer.AddTime(5f);
                break;

            case CollectibleType.Trinket:
                gameTimer.AddTime(15f);
                break;
        }
     
        
        Debug.Log($"{type}: {collectibles[type]}");
      // Notify UI AFTER updating totals
      CollectibleEventSystem.RaiseCollectiblesUpdated();
    }

    public void ResetCollectibles()
    {
        foreach (CollectibleType type in
        System.Enum.GetValues(typeof(CollectibleType)))
        {
            collectibles[type] = 0;
        }
        // Notify UI to refresh
        CollectibleEventSystem.RaiseCollectiblesUpdated();
        Debug.Log("Collectibles reset.");
    }
    public bool TrySpend(CollectibleType type, int amount)
    {
        if (GetAmount(type) < amount)
        {
            Debug.Log("Not enough currency!");
            return false;
        }

        collectibles[type] -= amount;

        CollectibleEventSystem.RaiseCollectiblesUpdated();

        return true;
    }


}


