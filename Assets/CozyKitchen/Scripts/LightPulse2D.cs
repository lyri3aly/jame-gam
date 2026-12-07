using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Timbeaux.CozyKitchen
{
    [AddComponentMenu("Timbeaux/Cozy Kitchen/Light Pulse 2D")]
    public class LightPulse2D : MonoBehaviour
    {
        [Tooltip("URP 2D light whose intensity is written every frame. Adding or resetting this component assigns a Light2D on the same object; assign manually if needed. No target means no update.")]
        public Light2D targetLight;
        [Tooltip("Intensity at phase zero of the triangular pulse. This is an absolute intensity, not a multiplier of the light's original value; values are not reordered automatically.")]
        public float minIntensity = 0.8f;
        [Tooltip("Intensity at phase one of the triangular pulse. Another script controlling this same light can compete with these writes.")]
        public float maxIntensity = 1.2f;
        [Tooltip("Pulse phase units per scaled game second. For positive speed, one full low-high-low cycle takes 2 / speed seconds. Zero holds the current phase; no random phase is applied.")]
        public float pulseSpeed = 1f;

        private float t;

        private void Reset()
        {
            targetLight = GetComponent<Light2D>();
        }

        private void Update()
        {
            if (targetLight == null)
                return;

            t += Time.deltaTime * pulseSpeed;
            targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, Mathf.PingPong(t, 1f));
        }
    }
}
