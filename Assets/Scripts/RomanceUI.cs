using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RomanceUI : MonoBehaviour
{
    [Header("Character")]
    [SerializeField] private string characterID = "CharacterA";


    [Header("UI")]
    [SerializeField] private TMP_Text treasureText;
    [SerializeField] private TMP_Text bountyText;
    [SerializeField] private TMP_Text[] favorIndicators;

    void OnEnable()
    {
        CollectibleEventSystem.OnCollectiblesUpdated += UpdateUI;
    }

    void OnDisable()
    {
        CollectibleEventSystem.OnCollectiblesUpdated -= UpdateUI;
    }

    void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        int treasure = CollectibleManager.Instance.GetAmount(
            Collectible.CollectibleType.Treasure);

        int favor = RomanceManager.instance.GetFavorLevel(characterID);

        // Display current treasure
        treasureText.text = "Treasure: " + treasure;

        // Display next purchase price
        if (favor >= 3)
        {
            bountyText.text = "MAX FAVOR";
        }
        else
        {
            int price = (favor + 1) * 1500;
            bountyText.text = "Bounty: " + price;
        }

        // Update favor indicators
        for (int i = 0; i < favorIndicators.Length; i++)
        {
            favorIndicators[i].color =
                i < favor ? Color.green : Color.white;
        }
    }

    public void OnBountyClick()
    {
        RomanceManager.instance.PurchaseFavor(characterID);
        UpdateUI();
    }

    public void OnAdvanceClick()
    {
        GameManager.Instance.Advance();
    }
}