using Fusion;
using UnityEngine;

namespace VRMultiplayer
{
    public sealed class SpawnPointProvider : MonoBehaviour
    {
        [SerializeField] private Transform[] spawnPoints;

        public bool TryGetSpawnPose(PlayerRef player, out Vector3 position, out Quaternion rotation)
        {
            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                position = transform.position;
                rotation = transform.rotation;
                return true;
            }

            int spawnIndex = GetSpawnIndex(player, spawnPoints.Length);
            Transform spawnPoint = spawnPoints[spawnIndex];

            if (spawnPoint == null)
            {
                position = transform.position;
                rotation = transform.rotation;
                return true;
            }

            position = spawnPoint.position;
            rotation = spawnPoint.rotation;
            return true;
        }

        private static int GetSpawnIndex(PlayerRef player, int availableSpawnPoints)
        {
            if (!player.IsRealPlayer)
            {
                return 0;
            }

            int rawIndex = Mathf.Max(player.PlayerId - 1, 0);
            return rawIndex % availableSpawnPoints;
        }
    }
}
