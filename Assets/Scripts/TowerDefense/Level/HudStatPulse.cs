using System.Collections;
using UnityEngine;

namespace LastDefense.TowerDefense
{
    public static class HudStatPulse
    {
        const float Duration = 0.22f;
        const float PeakScale = 1.05f;

        public static IEnumerator Play(RectTransform target)
        {
            if (target == null)
            {
                yield break;
            }

            var baseScale = Vector3.one;
            var elapsed = 0f;

            while (elapsed < Duration)
            {
                elapsed += Time.deltaTime;
                var normalized = elapsed / Duration;
                var scale = normalized < 0.05f
                        ? Mathf.Lerp(1f, PeakScale, normalized * 2f)
                        : Mathf.Lerp(PeakScale, 1f, (normalized - 0.05f) * 2f);
                target.localScale = baseScale * scale;
                yield return null;
            }

            target.localScale = baseScale;
        }
    }
}
