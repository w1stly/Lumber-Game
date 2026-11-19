using DreamSquad.Interaction;
using DreamSquad.Interaction.Pickable;
using DreamSquad.Player.Controls;
using DreamSquad.Player.Core;
using UnityEngine;

namespace DreamSquad.Player.Hands
{
    [RequireComponent(typeof(HandsMovement))]
    public class HandsController : Controller<HandsController>
    {
        [SerializeField] 
        private Hand _leftHand;

        [SerializeField] 
        private Hand _rightHand;

        private HandsMovement _movement;

        private PlayerInputs _input;



        public override void Init(PlayerController controller)
        {
            base.Init(controller);
            _movement = GetComponent<HandsMovement>();
        }

        public void SetInputs(PlayerInputs inputs)
        {
            _input = inputs;
            if (_movement != null)
            {
                _movement.SetInputs(inputs);
            }
        }

        public override void Update()
        {
            if(_input.IsDrop)
            {
                Drop();
            }
        }

        public bool TryGetItem<T>(System.Func<T, bool> predicate, bool consume = false) where T : PickableItem
        {
            if (CheckHand(_rightHand, predicate, consume)) return true;
            if (CheckHand(_leftHand, predicate, consume)) return true;
            return false;
        }

        private bool CheckHand<T>(Hand hand, System.Func<T, bool> predicate, bool consume) where T : PickableItem
        {
            if (hand != null && hand.CurrentItem is T typedItem && predicate(typedItem))
            {
                if (consume)
                    hand.ConsumeItem();

                return true;
            }
            return false;
        }

        public void SyncWithHead(Vector3 headPosOffset, Vector3 headRotOffset)
        {
            if (_movement != null)
            {
                _movement.SyncWithHead(headPosOffset, headRotOffset);
            }
        }

        public void DropAll()
        {
            if(_leftHand.IsBusy)
            {
                _leftHand.DropItem(false);
            }
            if( _rightHand.IsBusy)
            {
                _rightHand.DropItem(false);
            }
        }

        public void Drop()
        {
            if(_rightHand.IsBusy)
            {
                _rightHand.DropItem(true);
            }
        }

        public void Get(PickableItem item)
        {
            if (item == null) return;

            if (item is Flashlight)
            {
                if (!_leftHand.IsBusy)
                {
                    _leftHand.Give(item);
                }
                else
                {
                    Debug.Log("Left hand is busy");
                }
            }
            else
            {
                if (!_rightHand.IsBusy)
                {
                    _rightHand.Give(item);
                }
                else
                {
                    Debug.Log("Right hand is busy");
                }
            }
        }
    }
}