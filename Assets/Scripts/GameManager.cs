using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.Video;
using GifImporter;

public class GameManager : MonoBehaviour
{
    public Text currencyText;
    public Text energyText;
    public Text upgradeClickPriceText;
    public Text temporaryBoostPriceText;
    public Text maxEnergyUpgradePriceText;
    public Text energyRegenUpgradePriceText;

    public GifPlayer videoPlayer;
    public Gif sparkClip;
    public Gif fireClip;
    public Gif fireStage3Clip;
    public Gif fireStage4Clip;
    public Gif fireStage5Clip;

    public double currency = 1;
    public double clickPower = 1;
    public float energy = 100f;
    public float maxEnergy = 100f;
    public float energyPerClick = 2f;
    public float energyRegenRate = 5f;

    public double currencyDecay = 0.1;

    public double upgradeClickPrice = 50;
    public double temporaryBoostPrice = 100;
    public double maxEnergyUpgradePrice = 200;
    public double energyRegenUpgradePrice = 150;

    private float lastDecayTime;

    public GameObject gameOverPanel;

    void Start()
    {
        DateTime lastExit = DateTime.Parse(PlayerPrefs.GetString("LastExitTime", DateTime.Now.ToString()));
        double seconds = (DateTime.Now - lastExit).TotalSeconds;
        float restoredEnergy = Mathf.Min((float)(seconds * energyRegenRate), maxEnergy);
        energy = Mathf.Min(energy + restoredEnergy, maxEnergy);

        UpdateUI();
    }

    void Update()
    {
        if (currency <= 0)
        {
            GameOver();
        }

        UpdateCurrencyDecay();
        UpdateEnergyRegen();
        UpdateFireStage();
        UpdateUI();
    }

    void GameOver()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true); 
    }

    void UpdateCurrencyDecay()
    {
        if (Time.time - lastDecayTime >= 1f)
        {
            currency -= currencyDecay;
            if (currency < 0) currency = 0;
            lastDecayTime = Time.time;
        }
    }

    void UpdateEnergyRegen()
    {
        if (energy < maxEnergy)
        {
            energy += energyRegenRate * Time.deltaTime;
            if (energy > maxEnergy) energy = maxEnergy;
        }
    }

    void UpdateFireStage()
    {
        if (currency <= 0)
        {
            videoPlayer.Gif = sparkClip;
            currencyDecay = 0.2;
        }
        else if (currency < 10)
        {
            videoPlayer.Gif = sparkClip;
            currencyDecay = 0.3;
        }
        else if (currency < 20)
        {
            videoPlayer.Gif = fireClip;
            currencyDecay = 0.8;
        }
        else if (currency < 30)
        {
            videoPlayer.Gif = fireStage3Clip;
            currencyDecay = 1.0;
        }
        else if (currency < 35)
        {
            videoPlayer.Gif = fireStage4Clip;
            currencyDecay = 2.0;
        }
        else
        {
            videoPlayer.Gif = fireStage5Clip;
            currencyDecay = 5.0;
        }
    }

    public void OnClick()
    {
        if (energy >= energyPerClick)
        {
            currency += clickPower;
            energy -= energyPerClick;
        }
    }

    void UpdateUI()
    {
        currencyText.text = "Валюта: " + currency.ToString("F1");
        energyText.text = "Енергія: " + Mathf.FloorToInt(energy);
        upgradeClickPriceText.text = "Покращити клік: " + upgradeClickPrice.ToString("F0");
        temporaryBoostPriceText.text = "Тимчасовий буст: " + temporaryBoostPrice.ToString("F0");
        maxEnergyUpgradePriceText.text = "Макс. енергія: " + maxEnergyUpgradePrice.ToString("F0");
        energyRegenUpgradePriceText.text = "Реген енергії: " + energyRegenUpgradePrice.ToString("F0");
    }

    void OnApplicationQuit()
    {
        PlayerPrefs.SetString("LastExitTime", DateTime.Now.ToString());
    }
}
