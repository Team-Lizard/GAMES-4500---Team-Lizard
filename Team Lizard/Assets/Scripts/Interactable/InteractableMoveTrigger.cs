using UnityEngine;

namespace Interactable
{
    public class InteractableMoveTrigger : MonoBehaviour, IInteractableTarget
    {
        [SerializeField]
        private InteractableTargetMove m_mover;

        [SerializeField]
        private int m_from = 1;

        [SerializeField]
        private int m_to = 1;

        public void OnActivate() => m_mover.Play(m_from, m_to);
    }
}
