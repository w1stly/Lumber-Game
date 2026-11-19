using UnityEngine;

namespace DreamSquad.Interaction
{
    public interface IUsable
    {
        bool TryUse(GameObject target);
    }
}
