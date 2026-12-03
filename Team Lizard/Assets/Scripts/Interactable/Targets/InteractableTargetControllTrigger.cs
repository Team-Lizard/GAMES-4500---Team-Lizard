using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

namespace Interactable
{
    public class InteractableTargetControlTrigger : MonoBehaviour, IInteractableTarget
    {

        [Tooltip("Interactable to control.")]
        [SerializeField]
        private Interactable m_targetInteractable;

        [Tooltip("Whether interactable should be enabled..")]
        [SerializeField]
        private bool m_triggerEnabled;

        public void OnActivate()
        {
            m_targetInteractable.SetEnabled(m_triggerEnabled);
        }
    }
}