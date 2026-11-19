using System;
using UnityEngine;

namespace DreamSquad.UI
{
    public class View : MonoBehaviour
    {
        public bool IsVisible
        {
            get
            {
                return base.gameObject.activeSelf;
            }
            set
            {
                if (value)
                {
                    Show();
                }
                else
                {
                    Hide();
                }
            }
        }

        public event Action<bool> VisibleChanged;

        public virtual void Hide()
        {
            if (IsVisible)
            {
                base.gameObject.SetActive(false);
                OnVisibleChanged(false);
            }
        }

        public virtual void Show()
        {
            if (!IsVisible)
            {
                base.gameObject.SetActive(true);
                OnVisibleChanged(true);
            }
        }

        protected virtual void OnVisibleChanged(bool isvisible)
        {
            Action<bool> action = VisibleChanged;
            if (action != null)
            {
                action(isvisible);
            }
        }
    }
}
