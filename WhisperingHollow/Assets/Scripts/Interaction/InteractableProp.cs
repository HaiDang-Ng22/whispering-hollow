using System;
using UnityEngine;

namespace BenVang.Interaction
{
    public sealed class InteractableProp : MonoBehaviour, IInteractable
    {
        [SerializeField] private string promptText = "Tương tác";
        [SerializeField] private bool requiresHold;
        [SerializeField] private float holdDuration = 0.65f;

        private Func<string> dynamicPrompt;
        private Func<GameObject, bool> canInteractCheck;
        private Action<GameObject> onInteract;

        public bool RequiresHold => requiresHold;
        public float HoldDuration => holdDuration;

        public void Configure(
            string prompt,
            Action<GameObject> interactCallback,
            Func<GameObject, bool> canInteract = null,
            Func<string> dynamicPromptCallback = null,
            bool hold = false,
            float holdTime = 0.65f)
        {
            promptText = prompt;
            onInteract = interactCallback;
            canInteractCheck = canInteract;
            dynamicPrompt = dynamicPromptCallback;
            requiresHold = hold;
            holdDuration = holdTime;
        }

        public void SetPrompt(string prompt)
        {
            promptText = prompt;
        }

        public string GetPrompt()
        {
            if (dynamicPrompt != null)
            {
                string p = dynamicPrompt();
                if (!string.IsNullOrEmpty(p)) return p;
            }
            return promptText;
        }

        public bool CanInteract(GameObject interactor)
        {
            if (!gameObject.activeInHierarchy) return false;
            return canInteractCheck == null || canInteractCheck(interactor);
        }

        public void Interact(GameObject interactor)
        {
            onInteract?.Invoke(interactor);
        }
    }
}
