using System.Collections.Generic;
using UnityEngine;

namespace Interactable
{
    public class InteractableTimer : Interactable
    {
        [SerializeField]
        [Tooltip("Time between activating objects.")]
        private float m_waitTime;

        [SerializeField]
        [Tooltip("Time to wait until the first activation.")] 
        private float m_delay;

        [SerializeField]
        [ShowInstanceDescription]
        [Tooltip("Objects that will be activated by the button being pressed.")]
        private List<MonoBehaviour> m_timerActivatedObjects;
        
        private float m_time;
        private bool m_hasActivated = false;

        private void Update()
        {
            m_time += Time.deltaTime;

            if (m_hasActivated && m_time >= m_waitTime)
            {
                m_time = 0;

                m_resultObjects = m_timerActivatedObjects;
                base.OnInteract();
            }
            else if (!m_hasActivated && m_time >= m_delay)
            {
                m_time = m_waitTime;

                m_hasActivated = true;
            }
        }
        protected override void OnCanActivate()
        {
            m_time = 0;
            m_hasActivated = false;
        }
    }
}

