using Core.DI;
using Core.Events;
using Features.Characters.Player;
using Systems.Game;
using UnityEngine;
using VContainer;

namespace Features.Characters.NPCs
{
    [InjectableMonoBehaviour]
    public class BaljeetController : MonoBehaviour
    {
        public Transform playerTransform;
        public float sleepInterval = 5f;
        public float waitTimeAfterTeleport = 3f;
        public float teleportDistance = 1f;
        public float attackDelayAfterTeleport = 1f;

        [Inject] private readonly GameState _gameState;

        private SpriteRenderer spriteRenderer;
        private float sleepTimer;
        private float waitTimer;
        private float attackDelayTimer;
        private Vector3 lastPlayerPosition;
        private readonly RaycastHit2D[] teleportHits = new RaycastHit2D[1];

        void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            GoToSleep();

            GameObject existingPlayer = GameObject.FindGameObjectWithTag("Player");
            if (existingPlayer != null)
            {
                playerTransform = existingPlayer.transform;
            }
        }

        void OnEnable()
        {
            GameEvents.Player.OnPlayerSpawned += UpdatePlayerTransform;
        }

        void OnDisable()
        {
            GameEvents.Player.OnPlayerSpawned -= UpdatePlayerTransform;
        }

        void UpdatePlayerTransform(Transform newPlayerTransform)
        {
            playerTransform = newPlayerTransform;
        }

        void Update()
        {
            if (playerTransform == null || (_gameState?.isDialoguePlaying ?? false))
                return;

            if (!spriteRenderer.enabled)
            {
                sleepTimer -= Time.deltaTime;
                if (sleepTimer <= 0f)
                {
                    TeleportToPlayer();
                }
                return;
            }

            waitTimer -= Time.deltaTime;
            attackDelayTimer -= Time.deltaTime;
            bool playerMoved = playerTransform.position != lastPlayerPosition;
            lastPlayerPosition = playerTransform.position;

            if (waitTimer <= 0f)
            {
                GoToSleep();
            }
            else if (attackDelayTimer <= 0f && playerMoved)
            {
                playerTransform.GetComponent<PlayerController>()?.TakeDamage(1);
                GoToSleep();
            }
        }

        void TeleportToPlayer()
        {
            Vector2 offset = Random.insideUnitCircle.normalized * teleportDistance;
            var solidObjects = new ContactFilter2D { useTriggers = false };
            Vector2 playerPosition = playerTransform.position;
            if (Physics2D.Linecast(playerPosition, playerPosition + offset, solidObjects, teleportHits) > 0)
            {
                offset = -offset;
                if (Physics2D.Linecast(playerPosition, playerPosition + offset, solidObjects, teleportHits) > 0)
                {
                    sleepTimer = sleepInterval;
                    return;
                }
            }

            transform.position = playerTransform.position + (Vector3)offset;
            lastPlayerPosition = playerTransform.position;
            spriteRenderer.enabled = true;
            waitTimer = waitTimeAfterTeleport;
            attackDelayTimer = attackDelayAfterTeleport;
        }

        void GoToSleep()
        {
            spriteRenderer.enabled = false;
            sleepTimer = sleepInterval;
        }
    }
}

