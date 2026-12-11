using System.Collections;
using TMPro;
using UnityEngine;

namespace Scrapfall.Gameplay
{
    // In-game HUD, the "Wave X" banner and the results panel.
    // Only changes the texts and panels you place in the Canvas yourself.
    public class RunUI : MonoBehaviour
    {
        [SerializeField] private RunManager run;
        [SerializeField] private WaveSpawner spawner;
        [SerializeField] private PlayerHealth playerHealth;

        [Header("HUD")]
        [SerializeField] private TMP_Text waveText;
        [SerializeField] private TMP_Text scrapText;
        [SerializeField] private TMP_Text livesText;
        [SerializeField] private TMP_Text shieldText;

        [Header("Wave banner")]
        [SerializeField] private TMP_Text waveBanner;
        [SerializeField, Min(0f)] private float bannerTime = 1.5f;

        [Header("Results")]
        [SerializeField] private GameObject resultsPanel;
        [SerializeField] private TMP_Text resultsText;

        private void Awake()
        {
            // Hidden in Awake, not Start: the wave 1 banner is shown in WaveSpawner.Start
            // and could be hidden again straight away if our Start ran after it.
            waveBanner.gameObject.SetActive(false);
            resultsPanel.SetActive(false);
        }

        private void OnEnable()
        {
            run.Changed += RefreshHud;
            run.RunEnded += ShowResults;
            spawner.WaveStarted += OnWaveStarted;
            playerHealth.Changed += RefreshHud;
        }

        private void OnDisable()
        {
            run.Changed -= RefreshHud;
            run.RunEnded -= ShowResults;
            spawner.WaveStarted -= OnWaveStarted;
            playerHealth.Changed -= RefreshHud;
        }

        private void Start()
        {
            RefreshHud();
        }

        private void RefreshHud()
        {
            waveText.text = "Wave " + run.WaveReached;
            scrapText.text = "Scrap: " + run.ScrapThisRun;
            livesText.text = "Lives: " + playerHealth.Lives;
            shieldText.text = "Shield: " + playerHealth.ShieldHits;
        }

        private void OnWaveStarted(int wave)
        {
            RefreshHud();
            StartCoroutine(ShowBanner(wave));
        }

        private IEnumerator ShowBanner(int wave)
        {
            waveBanner.text = "Wave " + wave;
            waveBanner.gameObject.SetActive(true);
            yield return new WaitForSeconds(bannerTime);
            waveBanner.gameObject.SetActive(false);
        }

        private void ShowResults()
        {
            resultsText.text = "You reached wave " + run.WaveReached
                               + "\nEnemies destroyed: " + run.Kills
                               + "\nScrap earned: " + run.ScrapThisRun;
            resultsPanel.SetActive(true);
        }
    }
}
