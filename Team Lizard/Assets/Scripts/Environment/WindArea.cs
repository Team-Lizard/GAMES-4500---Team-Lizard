using Interactable;
using UnityEngine;

public class WindArea : MonoBehaviour, IInteractableTarget
{
    [SerializeField]
    [Tooltip("Velocity that player is pushed at in wind trigger.")]
    Vector3 m_windSpeed;

    [SerializeField]
    [Tooltip("If the wind area is active.")]
    bool m_isActive = true;

    void OnTriggerEnter(Collider other)
    {
        FirstPersonController firstPersonController = other.GetComponent<FirstPersonController>();

        if (m_isActive && firstPersonController != null)
        {
            Debug.Log("Adding wind velocity.");
            firstPersonController.ChangeWindDisplacement(m_windSpeed);
        }
    }

    void OnTriggerExit(Collider other)
    {
        FirstPersonController firstPersonController = other.GetComponent<FirstPersonController>();

        if (m_isActive && firstPersonController != null)
        {
            Debug.Log("Removing wind velocity.");
            firstPersonController.ChangeWindDisplacement(-m_windSpeed);
        }
    }

    public void OnActivate()
    {
        m_isActive = true;
    }
}