using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Collectible;
public class CollectiblesUI : MonoBehaviour
{
        [Header("UI References")]
        [SerializeField] private TMP_Text treasureText;
        [SerializeField] private TMP_Text trinketsText;
        private void OnEnable()
        { CollectibleEventSystem.OnCollectiblesUpdated += UpdateUI; }
        private void OnDisable()
        { CollectibleEventSystem.OnCollectiblesUpdated -= UpdateUI; }
    private void Start()
    {
        UpdateUI();
    }
 private void UpdateUI()
        {
            if (CollectibleManager.Instance == null)
                return;

        int treasure = CollectibleManager.Instance.GetAmount(CollectibleType.Treasure);
         
        int trinkets = CollectibleManager.Instance.GetAmount(CollectibleType.Trinket);

            treasureText.text = $"Treasure: {treasure}";
            trinketsText.text = $"Trinkets: {trinkets}";
        }
    }

