using UnityEngine;
using System.Collections;
using HorrorGame.Player;

namespace HorrorGame.Horror
{
    public class AmbientHorror : MonoBehaviour
    {
        [Header("Ambient Sounds")]
        [SerializeField] private AudioClip[] creepySounds;
        [SerializeField] private AudioClip[] footstepSounds;
        [SerializeField] private AudioClip[] whisperSounds;
        [SerializeField] private AudioClip[] doorSounds;
        [SerializeField] private float minSoundInterval = 30f;
        [SerializeField] private float maxSoundInterval = 120f;

        [Header("Sound Settings")]
        [SerializeField] private float soundRadius = 20f;
        [SerializeField] private float minDistance = 5f;
        [SerializeField] private float maxDistance = 15f;

        [Header("Shadow Figures")]
        [SerializeField] private GameObject shadowFigurePrefab;
        [SerializeField] private float shadowChance = 0.1f;
        [SerializeField] private float shadowDuration = 1f;

        [Header("Environmental Events")]
        [SerializeField] private bool enableLightFlickers = true;
        [SerializeField] private bool enableDoorSlamming = true;
        [SerializeField] private bool enableObjectMovement = true;

        [Header("Intensity")]
        [SerializeField] [Range(0f, 1f)] private float horrorIntensity = 0.5f;

        public static AmbientHorror Instance { get; private set; }

        private Transform player;
        private AudioSource audioSource;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            audioSource.spatialBlend = 1f;
            audioSource.rolloffMode = AudioRolloffMode.Linear;
            audioSource.minDistance = 1f;
            audioSource.maxDistance = soundRadius;
        }

        private void Start()
        {
            player = FirstPersonController.Instance?.transform;
            StartCoroutine(AmbientSoundLoop());
            StartCoroutine(ShadowFigureLoop());
        }

        private IEnumerator AmbientSoundLoop()
        {
            while (true)
            {
                float waitTime = Random.Range(minSoundInterval, maxSoundInterval);
                waitTime *= (1f - horrorIntensity * 0.5f); // Higher intensity = more frequent

                yield return new WaitForSeconds(waitTime);

                if (player == null)
                {
                    player = FirstPersonController.Instance?.transform;
                    continue;
                }

                // Choose sound type
                float rand = Random.value;
                AudioClip[] soundArray;

                if (rand < 0.4f)
                    soundArray = creepySounds;
                else if (rand < 0.6f)
                    soundArray = footstepSounds;
                else if (rand < 0.8f)
                    soundArray = whisperSounds;
                else
                    soundArray = doorSounds;

                if (soundArray != null && soundArray.Length > 0)
                {
                    PlaySoundAroundPlayer(soundArray[Random.Range(0, soundArray.Length)]);
                }
            }
        }

        private void PlaySoundAroundPlayer(AudioClip clip)
        {
            if (clip == null || player == null) return;

            // Calculate random position around player
            Vector3 randomDir = Random.onUnitSphere;
            randomDir.y = 0;
            randomDir.Normalize();

            float distance = Random.Range(minDistance, maxDistance);
            Vector3 soundPos = player.position + randomDir * distance;
            soundPos.y = player.position.y;

            // Move audio source and play
            transform.position = soundPos;
            audioSource.PlayOneShot(clip);

            // Apply slight fear
            if (FirstPersonController.Instance != null)
            {
                FirstPersonController.Instance.AddFear(0.02f * horrorIntensity);
            }
        }

        private IEnumerator ShadowFigureLoop()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(60f, 180f) * (1f - horrorIntensity));

                if (Random.value < shadowChance * horrorIntensity && shadowFigurePrefab != null && player != null)
                {
                    SpawnShadowFigure();
                }
            }
        }

        private void SpawnShadowFigure()
        {
            // Find position in player's peripheral vision
            Camera cam = Camera.main;
            if (cam == null) return;

            float angle = Random.Range(60f, 90f) * (Random.value > 0.5f ? 1 : -1);
            Vector3 direction = Quaternion.Euler(0, angle, 0) * cam.transform.forward;
            direction.y = 0;
            direction.Normalize();

            Vector3 spawnPos = player.position + direction * Random.Range(8f, 15f);
            spawnPos.y = player.position.y;

            GameObject shadow = Instantiate(shadowFigurePrefab, spawnPos, Quaternion.identity);
            shadow.transform.LookAt(new Vector3(player.position.x, shadow.transform.position.y, player.position.z));

            StartCoroutine(RemoveShadow(shadow));

            // Fear effect
            if (FirstPersonController.Instance != null)
            {
                FirstPersonController.Instance.AddFear(0.15f);
            }
        }

        private IEnumerator RemoveShadow(GameObject shadow)
        {
            yield return new WaitForSeconds(shadowDuration);

            if (shadow != null)
            {
                // Fade out if has renderer
                Renderer renderer = shadow.GetComponent<Renderer>();
                if (renderer != null)
                {
                    Material mat = renderer.material;
                    Color color = mat.color;
                    float elapsed = 0f;

                    while (elapsed < 0.5f)
                    {
                        color.a = Mathf.Lerp(1f, 0f, elapsed / 0.5f);
                        mat.color = color;
                        elapsed += Time.deltaTime;
                        yield return null;
                    }
                }

                Destroy(shadow);
            }
        }

        public void SetIntensity(float intensity)
        {
            horrorIntensity = Mathf.Clamp01(intensity);
        }

        public void TriggerCreepySound()
        {
            if (creepySounds != null && creepySounds.Length > 0)
            {
                PlaySoundAroundPlayer(creepySounds[Random.Range(0, creepySounds.Length)]);
            }
        }

        public void TriggerWhisper()
        {
            if (whisperSounds != null && whisperSounds.Length > 0)
            {
                PlaySoundAroundPlayer(whisperSounds[Random.Range(0, whisperSounds.Length)]);
            }
        }

        public void TriggerFootsteps()
        {
            if (footstepSounds != null && footstepSounds.Length > 0)
            {
                StartCoroutine(FootstepSequence());
            }
        }

        private IEnumerator FootstepSequence()
        {
            int steps = Random.Range(3, 8);

            for (int i = 0; i < steps; i++)
            {
                PlaySoundAroundPlayer(footstepSounds[Random.Range(0, footstepSounds.Length)]);
                yield return new WaitForSeconds(Random.Range(0.4f, 0.7f));
            }
        }

        public void TriggerAllLightsFlicker()
        {
            if (!enableLightFlickers) return;

            FlickeringLight[] lights = FindObjectsOfType<FlickeringLight>();
            foreach (var light in lights)
            {
                light.TriggerIntenseFlicker(Random.Range(1f, 3f));
            }
        }
    }
}
