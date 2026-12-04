using UnityEngine;

namespace Interactable{
    public class InteractableTargetMovingPlatform : MovingPlatform, IInteractableTarget
    {
        // Instance description that appears in references to this script.
        [SerializeField]
        [ComponentDescription]
        private string m_instanceDescription;
        public string InstanceDescription => m_instanceDescription;

        new public void Start()
        {
            base.Start();
    
            m_canStartOnOwn = false;
        }
        public void OnActivate()
        {
            m_canStartOnOwn = true;
        }
    }
}