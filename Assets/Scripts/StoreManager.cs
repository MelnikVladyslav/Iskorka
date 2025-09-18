using UnityEngine;
using System.Collections;

public class StoreManager : MonoBehaviour
{
    public GameManager gameManager;

    public void UpgradeClickPower()
    {
        if (gameManager.currency >= gameManager.upgradeClickPrice)
        {
            gameManager.currency -= gameManager.upgradeClickPrice;
            gameManager.clickPower += 0.2;
            gameManager.upgradeClickPrice *= 1.5; // ціна зростає
        }
    }

    public void TemporaryBoost()
    {
        if (gameManager.currency >= gameManager.temporaryBoostPrice)
        {
            gameManager.currency -= gameManager.temporaryBoostPrice;
            StartCoroutine(TempBoost());
            gameManager.temporaryBoostPrice *= 1.5; // ціна зростає
        }
    }

    private IEnumerator TempBoost()
    {
        gameManager.clickPower *= 2;
        yield return new WaitForSeconds(30f);
        gameManager.clickPower /= 2;
    }

    public void UpgradeMaxEnergy()
    {
        if (gameManager.currency >= gameManager.maxEnergyUpgradePrice)
        {
            gameManager.currency -= gameManager.maxEnergyUpgradePrice;
            gameManager.maxEnergy += 5f;
            gameManager.maxEnergyUpgradePrice *= 1.7; // зростання ціни
        }
    }

    public void UpgradeEnergyRegen()
    {
        if (gameManager.currency >= gameManager.energyRegenUpgradePrice)
        {
            gameManager.currency -= gameManager.energyRegenUpgradePrice;
            gameManager.energyRegenRate += 0.5f;
            gameManager.energyRegenUpgradePrice *= 1.6; // зростання ціни
        }
    }
}
