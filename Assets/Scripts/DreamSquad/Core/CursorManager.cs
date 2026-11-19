using System;
using System.Collections.Generic;
using UnityEngine;

namespace DreamSquad.Core
{
    public class CursorManager : LazySingleton<CursorManager>
    {
        private readonly HashSet<object> _requesters = new HashSet<object>();

        public bool IsCursorActive => _requesters.Count > 0;

        public Action<bool> ChangeStateEvent;

        public void RequireCursor(object requester)
        {
            _requesters.Add(requester);
            UpdateCursorState();
        }

        public void ReleaseCursor(object requester)
        {
            _requesters.Remove(requester);
            UpdateCursorState();
        }

        public void ClearAll()
        {
            _requesters.Clear();
            UpdateCursorState();
        }

        private void UpdateCursorState()
        {
            if (_requesters.Count > 0)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                ChangeStateEvent?.Invoke(Cursor.visible);
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                ChangeStateEvent?.Invoke(Cursor.visible);
            }
        }
    }
}