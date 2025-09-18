using UnityEngine;
using UnityEngine.UI;

public class StoreUIManager : MonoBehaviour
{
    public GameManager gameManager;

    public Button upgradeClickButton;
    public Button temporaryBoostButton;
    public Button maxEnergyButton;
    public Button energyRegenButton;

    public Text upgradeClickText;
    public Text temporaryBoostText;
    public Text maxEnergyText;
    public Text energyRegenText;

    void Start()
    {
        UpdateButtonTexts();
    }

    void Update()
    {
        UpdateButtonTexts();
        UpdateButtonInteractable();
    }

    void UpdateButtonTexts()
    {
        upgradeClickText.text = "Покращити клік: " + gameManager.upgradeClickPrice.ToString("F0");
        temporaryBoostText.text = "Тимчасовий буст: " + gameManager.temporaryBoostPrice.ToString("F0");
        maxEnergyText.text = "Макс. енергія: " + gameManager.maxEnergyUpgradePrice.ToString("F0");
        energyRegenText.text = "Реген енергії: " + gameManager.energyRegenUpgradePrice.ToString("F0");
    }

    void UpdateButtonInteractable()
    {
        upgradeClickButton.interactable = gameManager.currency >= gameManager.upgradeClickPrice;
        temporaryBoostButton.interactable = gameManager.currency >= gameManager.temporaryBoostPrice;
        maxEnergyButton.interactable = gameManager.currency >= gameManager.maxEnergyUpgradePrice;
        energyRegenButton.interactable = gameManager.currency >= gameManager.energyRegenUpgradePrice;
    }
}
