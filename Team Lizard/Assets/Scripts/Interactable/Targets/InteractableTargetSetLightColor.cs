using UnityEngine;

namespace Interactable
{
    public class InteractableTargetSetLightColor : MonoBehaviour, IInteractableTarget
    {
        [SerializeField]
        [ComponentDescription]
        private string m_instanceDescription;
        public string InstanceDescription => m_instanceDescription;

        [Tooltip("The light whose color will change.")]
        [SerializeField]
        private Light m_light;

        [Tooltip("The color the light changes to when activated.")]
        [SerializeField]
        private Color m_newColor = Color.green;

        public void OnActivate()
        {
            m_light.color = m_newColor;
        }
    }
}
