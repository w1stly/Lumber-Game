using DreamSquad.Interaction.Pickable;
using UnityEngine;

namespace DreamSquad.Player.Hands
{
    public class Hand : MonoBehaviour
    {
        [SerializeField]
        private Transform _handTransform;

        [SerializeField]
        private float _throwForce = 5f;

        private PickableItem currentItem;

        public bool IsBusy => currentItem != null;

        public PickableItem CurrentItem => currentItem;

        public void ConsumeItem()
        {
            if (currentItem == null) return;

            Destroy(currentItem.gameObject);
            currentItem = null;
        }

        public void Give(PickableItem item)
        {
            Transform itemTransform = item.transform;

            item.gameObject.layer = LayerMask.NameToLayer("Hands");

            if (item.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.isKinematic = true;
            }
            itemTransform.SetParent(_handTransform);

            itemTransform.localPosition = item.HandPositionOffset;
            itemTransform.localRotation = Quaternion.Euler(item.HandRotationOffset);

            currentItem = item;
        }

        public void DropItem(bool withImpulse)
        {
            if (currentItem == null) return;

            Transform itemTransform = currentItem.transform;

            itemTransform.SetParent(null);
            currentItem.gameObject.layer = LayerMask.NameToLayer("Interactable");

            if (currentItem.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.isKinematic = false;

                if (withImpulse)
                {
                    rb.AddForce(_handTransform.forward * _throwForce, ForceMode.Impulse);
                }
            }

            currentItem = null;
        }
    }
}