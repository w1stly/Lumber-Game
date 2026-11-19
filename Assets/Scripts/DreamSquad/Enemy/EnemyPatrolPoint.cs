using UnityEngine;

namespace DreamSquad.Enemy
{
    public class EnemyPatrolPoint : MonoBehaviour
    {
        private static readonly Color GizmoColor = new Color(0.5f, 0f, 0.5f, 1f);

        public Transform Point => transform;

        private void OnDrawGizmos()
        {
            Gizmos.color = GizmoColor;
            Gizmos.DrawSphere(transform.position, 0.2f);
        }
    }
}