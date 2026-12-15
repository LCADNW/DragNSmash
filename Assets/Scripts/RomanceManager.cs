using System.Collections.Generic;
using UnityEngine;

public class RomanceManager : MonoBehaviour
{

    public static RomanceManager instance;
    private Dictionary<string, int> favorLevels =
       new Dictionary<string, int>();

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Initialize character favor levels
        favorLevels["CharacterA"] = 0;
        favorLevels["CharacterB"] = 0;
    }

    public void PurchaseFavor(string characterID)
    {
        // Make sure this character exists
        if (!favorLevels.ContainsKey(characterID))
        {
            Debug.Log("Character not found!");
            return;
        }

        // Get their current favor level
        int currentLevel = favorLevels[characterID];

        // Prevent purchasing beyond Level 3
        if (currentLevel >= 3)
        {
            Debug.Log("Maximum favor reached!");
            return;
        }

        // Determine the purchase price
        int price = (currentLevel + 1) * 1500;

        // Attempt to spend Treasure
        bool purchased = CollectibleManager.Instance.TrySpend(
            Collectible.CollectibleType.Treasure, price);

        // Only increase favor if payment succeeded
        if (purchased)
        {
            favorLevels[characterID]++;

            Debug.Log(characterID + " reached Favor Level " + favorLevels[characterID]);
        }
    }

        public int GetFavorLevel(string characterID)
    {
        if (favorLevels.ContainsKey(characterID))
        {
            return favorLevels[characterID];
        }

        return 0;
    }
}











