using UnityEngine;
using System;
using System.Collections.Generic;
//using UnityEditor.EditorTools;

namespace Interactable
{   /// <summary>
    /// This is a class of GameObjects that holds an interaction collider
    /// </summary>
    public abstract class Interactable : MonoBehaviour, IDescribedComponent
    {
        // Instance description that appears in references to this script.
        [SerializeField]
        [ComponentDescription]
        private string m_instanceDescription;
        public string InstanceDescription => m_instanceDescription;

        [SerializeField]
        [Tooltip("Whether the trigger can activate at all.")]
        protected bool m_isEnabled = true;

        [SerializeField]
        [Tooltip("Whether the trigger area can be activated more than once.")]
        protected bool m_canReactivate;

        [SerializeField]
        [Tooltip("How long before the trigger area can be reactivated (only works if canReactivate is true).")]
        protected float m_cooldown;

        [SerializeField]
        [Tooltip("Condition that's required for this trigger to work. Setting no condition makes the trigger always work.")]
        protected List<VariableCondition> m_conditions;

        protected List<MonoBehaviour> m_resultObjects;

        private bool m_hasActivated;
        private float m_lastActivatedTime;

        protected virtual void Awake()
        {
            m_hasActivated = false;
        }

        /// <summary>
        /// run whenever another collider enters this trigger (mostly for checking if the player is within
        /// interaction distance of this item)
        /// </summary>
        /// <param name="other"> the other object (potentially a player) </param>
        protected virtual void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            FirstPersonController controller = other.GetComponent<FirstPersonController>();

            if (!controller)
            {
                Debug.Log("FirstPersonController not found, Interactable.cs");
                return;
            }

            controller.SubscribeToOnInteract(OnInteract);
        }

        protected virtual void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            FirstPersonController controller = other.GetComponent<FirstPersonController>();

            if (!controller)
            {
                Debug.Log("FirstPersonController not found, Interactable.cs");
                return;
            }

            controller.UnsubscribeToOnInteract(OnInteract);
        }

        protected virtual bool CanBeActivated()
        {
            bool cooldownPassed = m_canReactivate && (Time.time - m_lastActivatedTime < m_cooldown);

            bool conditionMet = true;
            if (m_conditions.Count > 0)
            {
                foreach (VariableCondition condition in m_conditions)
                {
                    if (!condition.IsConditionMet())
                    {
                        conditionMet = false;
                    }
                }
            }
            return m_isEnabled && !(m_hasActivated && (!m_canReactivate || cooldownPassed)) && conditionMet;
        }

        protected virtual void SetActivatedState()
        {
            m_hasActivated = true;
            m_lastActivatedTime = Time.time;
        }
        
        /// <summary>
        /// This function shouldn't be directly called, but is rather the behavior that is passed into the
        /// InteractionInput Action in the player controller.
        /// This defines the behavior for when this item is interacted with.
        /// </summary>
        protected virtual void OnInteract()
        {
            if (!CanBeActivated())
            {
                return;
            }
            SetActivatedState();

            foreach (MonoBehaviour resultObject in m_resultObjects)
            {
                if (resultObject == null)
                {
                    Debug.Log(" resultObject is not yet assigned. Look at InteractableButton.cs");
                    return;
                }

                if (resultObject is IInteractableTarget target)
                {
                    target.OnActivate();
                } else
                {
                    Debug.Log(" resultObject is not implementing IInteractableTarget.cs");
                }

                
            }
        }

        public void SetEnabled(bool isEnabled)
        {
            m_isEnabled = isEnabled;

            if(isEnabled) 
            {
                OnCanActivate();
            }
            else 
            {
                OnCantActivate();
            }
        }

        protected virtual void OnCanActivate()
        {
            return;
        }

        protected virtual void OnCantActivate()
        {
            return;
        }
    }

}
