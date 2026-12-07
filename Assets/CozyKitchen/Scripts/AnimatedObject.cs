using UnityEngine;

namespace CozyKitchen.Demo
{
    [AddComponentMenu("Timbeaux/Cozy Kitchen/Animated Object")]
    public class AnimatedObject : MonoBehaviour
    {
        public enum ReactMode
        {
            Trigger,
            Bool
        }

        [Header("Animation")]
        [Tooltip("Animator parameter type used by Play(). Trigger sets a Trigger; Bool sets a Bool to true and does not reset it.")]
        public ReactMode reactMode = ReactMode.Trigger;
        [Tooltip("Exact, case-sensitive Animator parameter name, not an animation clip or state name. A missing Animator or empty name skips animation and audio.")]
        public string animationParameter = "Trigger";
        [Tooltip("Scaled game seconds between automatic Play() calls. Zero or negative disables interval playback. The timer starts at zero and is separate from Play On Start; at most one call occurs per frame.")]
        public float playIntervalSeconds = 0f;
        [Tooltip("Call Play() once when Start runs. This does not reset the interval timer or repeat when the component is re-enabled.")]
        public bool playOnStart = true;

        [Header("Audio (Optional)")]
        [Tooltip("Optional source used by Play() when Play Audio With Animation is enabled. Assign explicitly; no source is discovered automatically.")]
        public AudioSource audioSource;
        [Tooltip("Optional clip played with PlayOneShot on the assigned source; otherwise Play() starts that source's configured clip. Repeated one-shots can overlap.")]
        public AudioClip clipOverride;
        [Tooltip("Allow Play() to start the assigned audio source. Audio can play even if the named Animator parameter is missing or has the wrong type, but not when the Animator is absent or the name is empty.")]
        public bool playAudioWithAnimation = true;

        private Animator animator;
        private float timer;

        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        void Start()
        {
            if (playOnStart)
            {
                Play();
            }
        }

        void Update()
        {
            if (playIntervalSeconds > 0f)
            {
                timer += Time.deltaTime;
                if (timer >= playIntervalSeconds)
                {
                    timer = 0f;
                    Play();
                }
            }
        }

        public void Play()
        {
            if (animator == null || string.IsNullOrEmpty(animationParameter))
                return;

            if (reactMode == ReactMode.Trigger)
            {
                if (HasParameter(animationParameter, AnimatorControllerParameterType.Trigger))
                {
                    animator.SetTrigger(animationParameter);
                }
            }
            else if (reactMode == ReactMode.Bool)
            {
                if (HasParameter(animationParameter, AnimatorControllerParameterType.Bool))
                {
                    animator.SetBool(animationParameter, true);
                }
            }

            if (playAudioWithAnimation && audioSource != null)
            {
                if (clipOverride != null)
                {
                    audioSource.PlayOneShot(clipOverride);
                }
                else
                {
                    audioSource.Play();
                }
            }
        }

        private bool HasParameter(string paramName, AnimatorControllerParameterType type)
        {
            foreach (var param in animator.parameters)
            {
                if (param.name == paramName && param.type == type)
                    return true;
            }
            return false;
        }
    }
}
