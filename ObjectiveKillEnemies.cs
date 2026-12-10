using Unity.FPS.Game;
using UnityEngine;

namespace Unity.FPS.Gameplay
{

    public class ObjectiveKillEnemies : Objective
    {
        [Tooltip("Choose whether you need to kill every enemy")]
        public bool MustKillAllEnemies = true;

        [Tooltip("Amount of enemy kills required")]
        public int KillsToCompleteObjective = 9;

        [Tooltip("Notification threshold")]
        public int NotificationEnemiesRemainingThreshold = 3;

        [Header("Boss Key Settings")]
        public BossKeySpawner bossKeySpawner;

        public int KillsRequiredForKey = 17;

        int m_KillTotal;

        private bool m_KeySpawned = false;

        protected override void Start()
        {
            base.Start();

            EventManager.AddListener<EnemyKillEvent>(OnEnemyKilled);

            if (string.IsNullOrEmpty(Title))
            {
                Title = "Eliminate " +
                    (MustKillAllEnemies ? "all the" :
                    KillsToCompleteObjective.ToString()) +
                    " enemies";
            }

            if (string.IsNullOrEmpty(Description))
            {
                Description = GetUpdatedCounterAmount();
            }
        }

        void OnEnemyKilled(EnemyKillEvent evt)
        {
            if (IsCompleted)
                return;

            m_KillTotal++;

            Debug.Log("Enemies killed: " + m_KillTotal);

            // Spawn Boss Key after required kills
            if (!m_KeySpawned &&
                m_KillTotal >= KillsRequiredForKey)
            {
                if (bossKeySpawner != null)
                {
                    bossKeySpawner.SpawnBossKey();

                    m_KeySpawned = true;

                    Debug.Log("Boss Key has appeared!");
                }
                else
                {
                    Debug.LogError(
                        "Boss Key Spawner is not assigned!"
                    );
                }
            }

            if (MustKillAllEnemies)
            {
                KillsToCompleteObjective =
                    evt.RemainingEnemyCount + m_KillTotal;
            }

            int targetRemaining = MustKillAllEnemies
                ? evt.RemainingEnemyCount
                : KillsToCompleteObjective - m_KillTotal;

            if (targetRemaining <= 0)
            {
                CompleteObjective(
                    string.Empty,
                    GetUpdatedCounterAmount(),
                    "Objective complete : " + Title
                );
            }
            else
            {
                string notificationText =
                    targetRemaining == 1
                    ? "One enemy left"
                    : targetRemaining +
                        " enemies to kill left";

                if (NotificationEnemiesRemainingThreshold <
                    targetRemaining)
                {
                    notificationText = string.Empty;
                }

                UpdateObjective(
                    string.Empty,
                    GetUpdatedCounterAmount(),
                    notificationText
                );
            }
        }

        string GetUpdatedCounterAmount()
        {
            return m_KillTotal + " / " +
                KillsToCompleteObjective;
        }

        void OnDestroy()
        {
            EventManager.RemoveListener<EnemyKillEvent>(
                OnEnemyKilled
            );
        }
    }










}


    