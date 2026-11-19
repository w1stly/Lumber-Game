using UnityEngine;

namespace DreamSquad.Game.Spawn
{
    public class SpawnPoint : MonoBehaviour
    {
        [SerializeField]
        private SpawnEntityType _entityType;

        public Transform Point => gameObject.transform;

        public SpawnEntityType EntityType => _entityType;

        public void SetEntity(SpawnEntityType entityType)
        {
            _entityType = entityType;
        }


        private void OnDrawGizmos()
        {
            switch(_entityType)
            {
                case SpawnEntityType.Player:
                    Gizmos.color = Color.green;
                    break;
                case SpawnEntityType.Enemy:
                    Gizmos.color = Color.red;
                    break;
                case SpawnEntityType.Item:
                    Gizmos.color = Color.yellow;
                    break;
            }
            Gizmos.DrawSphere(Point.transform.position, 0.2f);
        }
    }
}
