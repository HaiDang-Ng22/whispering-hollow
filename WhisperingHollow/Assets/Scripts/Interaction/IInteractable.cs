using UnityEngine;

namespace BenVang.Interaction
{
    public interface IInteractable
    {
        string GetPrompt();
        bool CanInteract(GameObject interactor);
        void Interact(GameObject interactor);
        bool RequiresHold { get; }
        float HoldDuration { get; }
    }
}
