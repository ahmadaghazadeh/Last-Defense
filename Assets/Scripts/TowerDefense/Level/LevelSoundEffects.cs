using UnityEngine;

namespace LastDefense.TowerDefense
{
    public static class LevelSoundEffects
    {
        public static AudioClip LoadDropCoin() => Load("drop-coin");
        public static AudioClip LoadLifeLost() => Load("game-action-negative");
        public static AudioClip LoadNextWave() => Load("next-wave");
        public static AudioClip LoadGameOver() => Load("game-over");

        static AudioClip Load(string clipName)
        {
            return Resources.Load<AudioClip>($"Sounds/{clipName}");
        }
    }
}
