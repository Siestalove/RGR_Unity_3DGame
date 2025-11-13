using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI coinCounterText;
    
    [Header("Game Stats")]
    private int coinsCollected = 0;
    private int totalCoinsInLevel;

    void Start()
    {
        GameObject[] coins = GameObject.FindGameObjectsWithTag("Coin");
        totalCoinsInLevel = coins.Length;
        UpdateUI();
    }

    public void AddCoin()
    {
        coinsCollected++;
        UpdateUI();

        if (coinsCollected >= totalCoinsInLevel)
        {
            Debug.Log("УРОВЕНЬ ПРОЙДЕН! Все монеты собраны!");
            OnLevelComplete();
        }
    }

    void UpdateUI()
    {
        if (coinCounterText != null)
        {
            coinCounterText.text = "Монеты: " + coinsCollected + " / " + totalCoinsInLevel;
        }
    }

    void OnLevelComplete()
    {
        Debug.Log("Поздравляем! Ищите портал для перехода на следующий уровень!");
    }
}
