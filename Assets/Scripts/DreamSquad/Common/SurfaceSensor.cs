using System;
using UnityEngine;

namespace DreamSquad.Common
{
    public class SurfaceSensor : MonoBehaviour
    {
        [SerializeField]
        private string _defaultSurface = "Wood"; 

        [SerializeField]
        private Transform _raycastOrigin;

        [SerializeField]
        private float _rayDistance = 0.7f;

        public string DetectByTag()
        {
            if (Physics.Raycast(_raycastOrigin.position, Vector3.down, out RaycastHit hit, _rayDistance))
            {
                if (!hit.collider.CompareTag("Untagged"))
                {
                    return hit.collider.tag;
                }
            }

            return _defaultSurface;
        }

        private void OnDrawGizmosSelected()
        {
            if (_raycastOrigin != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(_raycastOrigin.position, _raycastOrigin.position + Vector3.down * _rayDistance);
            }
        }
    }
}
