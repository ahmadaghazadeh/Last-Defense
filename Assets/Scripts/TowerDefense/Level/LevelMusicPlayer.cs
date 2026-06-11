using System.Collections;
using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class LevelMusicPlayer : MonoBehaviour
    {
        [SerializeField] ForestPathLevelController levelController;
        [SerializeField] [Range(0f, 1f)] float volume = 0.4f;

        AudioSource musicSource;
        AudioClip[] playlist;
        Coroutine playlistRoutine;

        void Awake()
        {
            if (levelController == null)
            {
                levelController = GetComponent<ForestPathLevelController>()
                    ?? FindAnyObjectByType<ForestPathLevelController>();
            }

            playlist = LevelMusic.LoadPlaylist();
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = false;
            musicSource.spatialBlend = 0f;
            musicSource.volume = volume;
        }

        void OnEnable()
        {
            if (levelController != null)
            {
                levelController.GameOver += HandleGameOver;
            }

            StartPlaylist();
        }

        void OnDisable()
        {
            if (levelController != null)
            {
                levelController.GameOver -= HandleGameOver;
            }

            StopPlaylist();
        }

        void HandleGameOver()
        {
            StopPlaylist();
        }

        void StartPlaylist()
        {
            if (playlist == null || playlist.Length == 0)
            {
                return;
            }

            StopPlaylist();
            playlistRoutine = StartCoroutine(PlayPlaylist());
        }

        void StopPlaylist()
        {
            if (playlistRoutine != null)
            {
                StopCoroutine(playlistRoutine);
                playlistRoutine = null;
            }

            if (musicSource != null)
            {
                musicSource.Stop();
            }
        }

        IEnumerator PlayPlaylist()
        {
            var trackIndex = 0;

            while (true)
            {
                var clip = playlist[trackIndex];
                if (clip == null)
                {
                    trackIndex = (trackIndex + 1) % playlist.Length;
                    if (trackIndex == 0)
                    {
                        yield return null;
                    }

                    continue;
                }

                musicSource.clip = clip;
                musicSource.Play();
                yield return new WaitWhile(() => musicSource.isPlaying);

                trackIndex = (trackIndex + 1) % playlist.Length;
            }
        }
    }
}
