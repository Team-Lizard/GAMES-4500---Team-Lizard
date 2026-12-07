using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

namespace Interactable
{
    public class InteractableTargetSetStaminaCost : MonoBehaviour, IInteractableTarget
    {
        // Instance description that appears in references to this script.
        [SerializeField]
        [ComponentDescription]
        private string m_instanceDescription;
        public string InstanceDescription => m_instanceDescription;

        [Tooltip("Ability to set stamina cost of.")]
        [SerializeField]
        private Ability m_ability;

        [Tooltip("Stamina cost to set.")]
        [SerializeField]
        private float m_value;

        [Tooltip("Player input controller to activate ability on.")]
        [SerializeField]
        private StaminaManager m_staminaManager;

        public void OnActivate()
        {
            m_staminaManager.ChangeAbilityStamina(m_ability, m_value);
        }
    }
}