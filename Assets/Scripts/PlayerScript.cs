using UnityEngine;
using TMPro;

[System.Serializable]
public class Seed
{
    public string seedName;
    public GameObject seedPrefab;
    public int cost;
}

public class PlayerScript : MonoBehaviour
{
    [Header("Money")]
    public int money = 50;
    public TMP_Text moneyCountText;
    public TMP_Text selectedSeedText;

    [Header("Seeds")]
    public Seed[] seeds;
    private int currentSeedIndex = 0;

    private void Start()
    {
        UpdateMoneyUI();
        UpdateSelectedSeedUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            CycleSeed();
    }

    void CycleSeed()
    {
        if (seeds.Length == 0) return;
        currentSeedIndex = (currentSeedIndex + 1) % seeds.Length;
        Debug.Log("Selected Seed: " + seeds[currentSeedIndex].seedName);
        UpdateSelectedSeedUI();
    }

    public Seed GetCurrentSeed()
    {
        if (seeds.Length == 0) return null;
        return seeds[currentSeedIndex];
    }

    public bool SpendMoney(int amount)
    {
        if (money >= amount)
        {
            money -= amount;
            UpdateMoneyUI();
            return true;
        }
        Debug.Log("Not enough money!");
        return false;
    }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateMoneyUI();
    }

    private void UpdateMoneyUI()
    {
        if (moneyCountText != null)
            moneyCountText.text = $"Money: {money}";
    }

    private void UpdateSelectedSeedUI()
    {
        if (selectedSeedText == null) return;
        Seed current = GetCurrentSeed();
        selectedSeedText.text = current != null ? $"{current.seedName} ({current.cost})" : "No seed selected";
    }
}
