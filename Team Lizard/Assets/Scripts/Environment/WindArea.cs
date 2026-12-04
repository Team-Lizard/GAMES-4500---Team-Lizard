using Interactable;
using UnityEngine;

public class WindArea : MonoBehaviour, IInteractableTarget
{
    // Instance description that appears in references to this script.
    [SerializeField]
    [ComponentDescription]
    private string m_instanceDescription;
    public string InstanceDescription => m_instanceDescription;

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
            firstPersonController.ChangeWindDisplacement(m_windSpeed);
        }
    }

    void OnTriggerExit(Collider other)
    {
        FirstPersonController firstPersonController = other.GetComponent<FirstPersonController>();

        if (m_isActive && firstPersonController != null)
        {
            firstPersonController.ChangeWindDisplacement(-m_windSpeed);
        }
    }

    public void OnActivate()
    {
        m_isActive = true;
    }
}