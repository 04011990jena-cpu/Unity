using UnityEngine;

namespace HorrorGame.Player
{
    public class Flashlight : MonoBehaviour
    {
        public static Flashlight Instance { get; private set; }

        [Header("Light Settings")]
        [SerializeField] private Light flashlightLight;
        [SerializeField] private float maxIntensity = 1.5f;
        [SerializeField] private float minIntensity = 0.3f;

        [Header("Battery")]
        [SerializeField] private float maxBattery = 100f;
        [SerializeField] private float batteryDrainRate = 2f;
        [SerializeField] private float lowBatteryThreshold = 20f;

        [Header("Flickering")]
        [SerializeField] private float flickerChance = 0.02f;
        [SerializeField] private float flickerDuration = 0.1f;

        [Header("Audio")]
        [SerializeField] private AudioClip toggleSound;
        [SerializeField] private AudioClip flickerSound;
        [SerializeField] private AudioClip batteryLowSound;

        private float currentBattery;
        private bool isOn = false;
        private bool isEnabled = false;
        private bool isFlickering = false;
        private float flickerTimer = 0f;
        private AudioSource audioSource;

        public bool IsOn => isOn;
        public bool IsEnabled => isEnabled;
        public float BatteryPercentage => currentBattery / maxBattery;
        public bool IsLowBattery => currentBattery <= lowBatteryThreshold;

        public delegate void BatteryChangedHandler(float percentage);
        public event BatteryChangedHandler OnBatteryChanged;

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

            if (flashlightLight == null)
            {
                flashlightLight = GetComponentInChildren<Light>();
                if (flashlightLight == null)
                {
                    CreateDefaultLight();
                }
            }

            currentBattery = maxBattery;
            flashlightLight.enabled = false;
        }

        private void CreateDefaultLight()
        {
            GameObject lightObj = new GameObject("FlashlightLight");
            lightObj.transform.SetParent(transform);
            lightObj.transform.localPosition = Vector3.zero;
            lightObj.transform.localRotation = Quaternion.identity;

            flashlightLight = lightObj.AddComponent<Light>();
            flashlightLight.type = LightType.Spot;
            flashlightLight.spotAngle = 50f;
            flashlightLight.innerSpotAngle = 30f;
            flashlightLight.range = 20f;
            flashlightLight.intensity = maxIntensity;
            flashlightLight.color = new Color(1f, 0.95f, 0.8f);
            flashlightLight.shadows = LightShadows.Soft;
        }

        private void Update()
        {
            if (!isEnabled) return;

            // Toggle flashlight
            if (Input.GetKeyDown(KeyCode.F))
            {
                Toggle();
            }

            if (isOn)
            {
                UpdateBattery();
                UpdateFlicker();
                UpdateIntensity();
            }
        }

        private void UpdateBattery()
        {
            currentBattery -= batteryDrainRate * Time.deltaTime;
            currentBattery = Mathf.Max(0, currentBattery);

            OnBatteryChanged?.Invoke(BatteryPercentage);

            if (currentBattery <= 0)
            {
                TurnOff();
            }
            else if (currentBattery <= lowBatteryThreshold && !isFlickering)
            {
                // Increased flicker chance when low
                if (Random.value < flickerChance * 3f)
                {
                    StartFlicker();
                }
            }
        }

        private void UpdateFlicker()
        {
            // Random flicker
            if (!isFlickering && Random.value < flickerChance)
            {
                StartFlicker();
            }

            // Handle flicker duration
            if (isFlickering)
            {
                flickerTimer -= Time.deltaTime;
                if (flickerTimer <= 0)
                {
                    isFlickering = false;
                    flashlightLight.enabled = true;
                }
                else
                {
                    flashlightLight.enabled = Random.value > 0.5f;
                }
            }
        }

        private void StartFlicker()
        {
            isFlickering = true;
            flickerTimer = flickerDuration * Random.Range(0.5f, 1.5f);

            if (flickerSound != null)
            {
                audioSource.PlayOneShot(flickerSound, 0.3f);
            }
        }

        private void UpdateIntensity()
        {
            // Reduce intensity as battery drains
            float batteryFactor = currentBattery / maxBattery;
            float targetIntensity = Mathf.Lerp(minIntensity, maxIntensity, batteryFactor);
            flashlightLight.intensity = Mathf.Lerp(flashlightLight.intensity, targetIntensity, Time.deltaTime * 2f);
        }

        public void Toggle()
        {
            if (!isEnabled || currentBattery <= 0) return;

            if (isOn)
            {
                TurnOff();
            }
            else
            {
                TurnOn();
            }
        }

        public void TurnOn()
        {
            if (!isEnabled || currentBattery <= 0 || isOn) return;

            isOn = true;
            flashlightLight.enabled = true;

            if (toggleSound != null)
            {
                audioSource.PlayOneShot(toggleSound);
            }

            // Update PlayerHealth light status
            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.SetInLight(true);
            }
        }

        public void TurnOff()
        {
            if (!isOn) return;

            isOn = false;
            flashlightLight.enabled = false;

            if (toggleSound != null)
            {
                audioSource.PlayOneShot(toggleSound);
            }

            // Update PlayerHealth light status
            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.SetInLight(false);
            }
        }

        public void Enable()
        {
            isEnabled = true;

            if (GameUI.Instance != null)
            {
                GameUI.Instance.ShowMessage("Press F to use flashlight");
            }
        }

        public void Disable()
        {
            isEnabled = false;
            TurnOff();
        }

        public void AddBattery(float amount)
        {
            currentBattery = Mathf.Min(maxBattery, currentBattery + amount);
            OnBatteryChanged?.Invoke(BatteryPercentage);

            if (GameUI.Instance != null)
            {
                GameUI.Instance.ShowMessage($"Battery recharged ({BatteryPercentage * 100:F0}%)");
            }
        }

        public void SetBattery(float amount)
        {
            currentBattery = Mathf.Clamp(amount, 0, maxBattery);
            OnBatteryChanged?.Invoke(BatteryPercentage);
        }
    }
}
