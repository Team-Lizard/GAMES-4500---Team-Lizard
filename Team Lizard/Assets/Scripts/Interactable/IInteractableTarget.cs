using UnityEngine;

namespace Interactable
{
    
    public interface IInteractableTarget : IDescribedComponent
    {
        public void OnActivate();
    }
}
