using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastDefense.TowerDefense
{
    public static class LevelMusic
    {
        const string MusicResourcePath = "Music";

        public static AudioClip[] LoadPlaylist()
        {
            var loadedClips = Resources.LoadAll<AudioClip>(MusicResourcePath);
            if (loadedClips == null || loadedClips.Length == 0)
            {
                return Array.Empty<AudioClip>();
            }

            var playlist = new List<AudioClip>(loadedClips.Length);
            for (var i = 0; i < loadedClips.Length; i++)
            {
                if (loadedClips[i] != null)
                {
                    playlist.Add(loadedClips[i]);
                }
            }

            playlist.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.Ordinal));
            return playlist.ToArray();
        }
    }
}
