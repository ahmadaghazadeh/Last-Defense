using System.Collections;
using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public class LevelSoundPlayer : MonoBehaviour
    {
        [SerializeField] ForestPathLevelController levelController;
        [SerializeField] AudioClip dropCoinClip;
        [SerializeField] AudioClip lifeLostClip;
        [SerializeField] AudioClip nextWaveClip;
        [SerializeField] AudioClip gameOverClip;
        [SerializeField] [Range(0f, 1f)] float volume = 0.85f;

        AudioSource audioSource;
        int lastGold;
        int lastLives;
        int lastWaveNumber;
        bool soundsEnabled;

        void Awake()
        {
            if (levelController == null)
            {
                levelController = GetComponent<ForestPathLevelController>()
                    ?? FindAnyObjectByType<ForestPathLevelController>();
            }

            audioSource = GetComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = false;
            audioSource.spatialBlend = 0f;

            dropCoinClip ??= LevelSoundEffects.LoadDropCoin();
            lifeLostClip ??= LevelSoundEffects.LoadLifeLost();
            nextWaveClip ??= LevelSoundEffects.LoadNextWave();
            gameOverClip ??= LevelSoundEffects.LoadGameOver();
        }

        void Start()
        {
            StartCoroutine(EnableSoundsAfterStartup());
        }

        IEnumerator EnableSoundsAfterStartup()
        {
            yield return null;

            if (levelController != null)
            {
                lastGold = levelController.CurrentGold;
                lastLives = levelController.CurrentLives;
                lastWaveNumber = levelController.CurrentWaveNumber;
            }

            soundsEnabled = true;
        }

        void OnEnable()
        {
            if (levelController != null)
            {
                levelController.GoldChanged += HandleGoldChanged;
                levelController.LivesChanged += HandleLivesChanged;
                levelController.WaveChanged += HandleWaveChanged;
                levelController.GameOver += HandleGameOver;
            }
        }

        void OnDisable()
        {
            if (levelController != null)
            {
                levelController.GoldChanged -= HandleGoldChanged;
                levelController.LivesChanged -= HandleLivesChanged;
                levelController.WaveChanged -= HandleWaveChanged;
                levelController.GameOver -= HandleGameOver;
            }
        }

        void HandleGameOver()
        {
            Play(gameOverClip);
        }

        void HandleGoldChanged(int gold)
        {
            if (!soundsEnabled)
            {
                lastGold = gold;
                return;
            }

            if (gold > lastGold)
            {
                Play(dropCoinClip);
            }

            lastGold = gold;
        }

        void HandleLivesChanged(int lives)
        {
            if (!soundsEnabled)
            {
                lastLives = lives;
                return;
            }

            if (lives < lastLives)
            {
                Play(lifeLostClip);
            }

            lastLives = lives;
        }

        void HandleWaveChanged(int currentWave, int totalWaves)
        {
            if (!soundsEnabled)
            {
                lastWaveNumber = currentWave;
                return;
            }

            if (currentWave > lastWaveNumber && lastWaveNumber > 0)
            {
                Play(nextWaveClip);
            }

            lastWaveNumber = currentWave;
        }

        void Play(AudioClip clip)
        {
            if (clip == null || audioSource == null)
            {
                return;
            }

            audioSource.PlayOneShot(clip, volume);
        }
    }
}
