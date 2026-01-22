using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using HorrorGame.Player;

namespace HorrorGame.Horror
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class HorrorEntity : MonoBehaviour
    {
        [Header("Entity Settings")]
        [SerializeField] private string entityName = "The Shadow";
        [SerializeField] private EntityState currentState = EntityState.Idle;

        [Header("Movement")]
        [SerializeField] private float patrolSpeed = 2f;
        [SerializeField] private float chaseSpeed = 5f;
        [SerializeField] private float searchSpeed = 3f;
        [SerializeField] private Transform[] patrolPoints;

        [Header("Detection")]
        [SerializeField] private float sightRange = 15f;
        [SerializeField] private float sightAngle = 90f;
        [SerializeField] private float hearingRange = 10f;
        [SerializeField] private float closeRange = 3f;
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private LayerMask obstacleLayer;

        [Header("Behavior")]
        [SerializeField] private float loseInterestTime = 5f;
        [SerializeField] private float searchDuration = 10f;
        [SerializeField] private float killRange = 1.5f;
        [SerializeField] private bool canKillPlayer = true;

        [Header("Audio")]
        [SerializeField] private AudioClip[] ambientSounds;
        [SerializeField] private AudioClip chaseMusic;
        [SerializeField] private AudioClip spottedSound;
        [SerializeField] private AudioClip lostSound;
        [SerializeField] private AudioClip killSound;
        [SerializeField] private AudioClip[] footstepSounds;

        [Header("Visual Effects")]
        [SerializeField] private GameObject visualModel;
        [SerializeField] private ParticleSystem darkAura;
        [SerializeField] private Light entityLight;

        [Header("Player Effects")]
        [SerializeField] private float fearPerSecondWhenVisible = 0.1f;
        [SerializeField] private float sanityDrainWhenClose = 10f;

        private NavMeshAgent agent;
        private AudioSource audioSource;
        private Transform player;
        private Vector3 lastKnownPlayerPosition;
        private float stateTimer;
        private int currentPatrolIndex;
        private bool isActive = true;

        public EntityState CurrentState => currentState;
        public bool IsChasing => currentState == EntityState.Chasing;

        public enum EntityState
        {
            Idle,
            Patrolling,
            Investigating,
            Chasing,
            Searching,
            Killing
        }

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            audioSource = GetComponent<AudioSource>();

            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            audioSource.spatialBlend = 1f;
        }

        private void Start()
        {
            player = FirstPersonController.Instance?.transform;

            if (patrolPoints != null && patrolPoints.Length > 0)
            {
                SetState(EntityState.Patrolling);
            }
            else
            {
                SetState(EntityState.Idle);
            }

            StartCoroutine(AmbientSoundRoutine());
        }

        private void Update()
        {
            if (!isActive || player == null) return;

            switch (currentState)
            {
                case EntityState.Idle:
                    UpdateIdle();
                    break;
                case EntityState.Patrolling:
                    UpdatePatrol();
                    break;
                case EntityState.Investigating:
                    UpdateInvestigating();
                    break;
                case EntityState.Chasing:
                    UpdateChasing();
                    break;
                case EntityState.Searching:
                    UpdateSearching();
                    break;
            }

            CheckForPlayer();
            ApplyPlayerEffects();
        }

        private void CheckForPlayer()
        {
            if (currentState == EntityState.Killing) return;

            // Check sight
            if (CanSeePlayer())
            {
                lastKnownPlayerPosition = player.position;

                if (currentState != EntityState.Chasing)
                {
                    SetState(EntityState.Chasing);
                }
            }
            // Check hearing (player running)
            else if (currentState != EntityState.Chasing)
            {
                if (CanHearPlayer())
                {
                    lastKnownPlayerPosition = player.position;
                    SetState(EntityState.Investigating);
                }
            }
        }

        private bool CanSeePlayer()
        {
            if (player == null) return false;

            Vector3 toPlayer = player.position - transform.position;
            float distance = toPlayer.magnitude;

            if (distance > sightRange) return false;

            // Check angle
            float angle = Vector3.Angle(transform.forward, toPlayer.normalized);
            if (angle > sightAngle / 2f) return false;

            // Check line of sight
            if (Physics.Raycast(transform.position + Vector3.up, toPlayer.normalized, distance, obstacleLayer))
            {
                return false;
            }

            return true;
        }

        private bool CanHearPlayer()
        {
            if (player == null) return false;
            if (FirstPersonController.Instance == null) return false;

            float distance = Vector3.Distance(transform.position, player.position);
            if (distance > hearingRange) return false;

            // Player must be running to be heard
            return FirstPersonController.Instance.IsRunning;
        }

        #region State Updates

        private void UpdateIdle()
        {
            // Occasionally start patrolling
            stateTimer += Time.deltaTime;
            if (stateTimer > 5f && patrolPoints != null && patrolPoints.Length > 0)
            {
                SetState(EntityState.Patrolling);
            }
        }

        private void UpdatePatrol()
        {
            if (patrolPoints == null || patrolPoints.Length == 0) return;

            if (!agent.hasPath || agent.remainingDistance < 0.5f)
            {
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                agent.SetDestination(patrolPoints[currentPatrolIndex].position);
            }
        }

        private void UpdateInvestigating()
        {
            if (!agent.hasPath || agent.remainingDistance < 1f)
            {
                stateTimer += Time.deltaTime;
                if (stateTimer > 3f)
                {
                    SetState(EntityState.Patrolling);
                }
            }
        }

        private void UpdateChasing()
        {
            float distance = Vector3.Distance(transform.position, player.position);

            // Check for kill
            if (distance < killRange && canKillPlayer)
            {
                SetState(EntityState.Killing);
                StartCoroutine(KillSequence());
                return;
            }

            // Update destination
            if (CanSeePlayer())
            {
                lastKnownPlayerPosition = player.position;
                agent.SetDestination(lastKnownPlayerPosition);
                stateTimer = 0f;
            }
            else
            {
                agent.SetDestination(lastKnownPlayerPosition);
                stateTimer += Time.deltaTime;

                if (stateTimer > loseInterestTime)
                {
                    SetState(EntityState.Searching);
                }
            }
        }

        private void UpdateSearching()
        {
            stateTimer += Time.deltaTime;

            if (!agent.hasPath || agent.remainingDistance < 1f)
            {
                // Move to random nearby position
                Vector3 randomPoint = lastKnownPlayerPosition + Random.insideUnitSphere * 10f;
                NavMeshHit hit;
                if (NavMesh.SamplePosition(randomPoint, out hit, 10f, NavMesh.AllAreas))
                {
                    agent.SetDestination(hit.position);
                }
            }

            if (stateTimer > searchDuration)
            {
                PlaySound(lostSound);
                SetState(EntityState.Patrolling);
            }
        }

        #endregion

        private void SetState(EntityState newState)
        {
            if (currentState == newState) return;

            EntityState oldState = currentState;
            currentState = newState;
            stateTimer = 0f;

            switch (newState)
            {
                case EntityState.Patrolling:
                    agent.speed = patrolSpeed;
                    if (patrolPoints != null && patrolPoints.Length > 0)
                    {
                        agent.SetDestination(patrolPoints[currentPatrolIndex].position);
                    }
                    break;

                case EntityState.Investigating:
                    agent.speed = searchSpeed;
                    agent.SetDestination(lastKnownPlayerPosition);
                    break;

                case EntityState.Chasing:
                    agent.speed = chaseSpeed;
                    PlaySound(spottedSound);
                    if (HorrorGameManager.Instance != null)
                    {
                        HorrorGameManager.Instance.SetGameState(GameState.Chase);
                    }
                    break;

                case EntityState.Searching:
                    agent.speed = searchSpeed;
                    break;

                case EntityState.Idle:
                    agent.ResetPath();
                    break;
            }

            // If leaving chase state
            if (oldState == EntityState.Chasing && newState != EntityState.Chasing && newState != EntityState.Killing)
            {
                if (HorrorGameManager.Instance != null)
                {
                    HorrorGameManager.Instance.TriggerEvent("entity_gone");
                }
            }
        }

        private IEnumerator KillSequence()
        {
            agent.ResetPath();

            // Face player
            Vector3 lookDir = (player.position - transform.position).normalized;
            lookDir.y = 0;
            transform.rotation = Quaternion.LookRotation(lookDir);

            PlaySound(killSound);

            if (FirstPersonController.Instance != null)
            {
                FirstPersonController.Instance.Freeze();
            }

            // Camera looks at entity
            Camera.main.transform.LookAt(transform.position + Vector3.up * 1.5f);

            yield return new WaitForSeconds(2f);

            // Kill player
            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.TakeDamage(1000f);
            }
        }

        private void ApplyPlayerEffects()
        {
            if (player == null) return;

            float distance = Vector3.Distance(transform.position, player.position);

            // Fear when visible
            if (CanSeePlayer() || distance < closeRange)
            {
                if (FirstPersonController.Instance != null)
                {
                    FirstPersonController.Instance.AddFear(fearPerSecondWhenVisible * Time.deltaTime);
                }
            }

            // Sanity drain when close
            if (distance < closeRange)
            {
                if (PlayerHealth.Instance != null)
                {
                    PlayerHealth.Instance.DrainSanity(sanityDrainWhenClose * Time.deltaTime);
                }
            }
        }

        private void PlaySound(AudioClip clip)
        {
            if (clip != null && audioSource != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }

        private IEnumerator AmbientSoundRoutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(5f, 15f));

                if (ambientSounds != null && ambientSounds.Length > 0 && currentState != EntityState.Chasing)
                {
                    AudioClip clip = ambientSounds[Random.Range(0, ambientSounds.Length)];
                    PlaySound(clip);
                }
            }
        }

        public void Activate()
        {
            isActive = true;
            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            isActive = false;
            SetState(EntityState.Idle);
        }

        public void Teleport(Vector3 position)
        {
            agent.Warp(position);
        }

        private void OnDrawGizmosSelected()
        {
            // Sight range
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, sightRange);

            // Hearing range
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, hearingRange);

            // Kill range
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, killRange);

            // Sight cone
            Gizmos.color = Color.yellow;
            Vector3 leftBoundary = Quaternion.Euler(0, -sightAngle / 2f, 0) * transform.forward * sightRange;
            Vector3 rightBoundary = Quaternion.Euler(0, sightAngle / 2f, 0) * transform.forward * sightRange;
            Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
            Gizmos.DrawLine(transform.position, transform.position + rightBoundary);
        }
    }
}
