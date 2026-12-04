using UnityEngine;

namespace Interactable
{
    public class InteractableTargetDestroy : MonoBehaviour, IInteractableTarget
    {
        // Instance description that appears in references to this script.
        [SerializeField]
        [ComponentDescription]
        private string m_instanceDescription;
        public string InstanceDescription => m_instanceDescription;
        
        public void OnActivate()
        {
            Destroy(gameObject);
        }
    }
}
