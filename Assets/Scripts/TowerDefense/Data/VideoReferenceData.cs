using UnityEngine;
using UnityEngine.Video;

namespace LastDefense.TowerDefense
{
    [CreateAssetMenu(fileName = "VideoReference", menuName = "Tower Defense/Video Reference")]
    public class VideoReferenceData : ScriptableObject
    {
        public string towerId;
        public string promptFile;
        public VideoClip videoClip;
        [TextArea(2, 4)]
        public string prompt;
    }
}
