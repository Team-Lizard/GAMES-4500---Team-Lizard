using UnityEngine;

public class WindArea : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Wind Speed")]
    Vector3 m_windSpeed;

    void OnTriggerEnter(Collider other)
    {
        FirstPersonController firstPersonController = other.GetComponent<FirstPersonController>();

        if (firstPersonController != null)
        {
            Debug.Log("Adding wind velocity.");
            firstPersonController.ChangeWindDisplacement(m_windSpeed);
        }
    }

    void OnTriggerExit(Collider other)
    {
        FirstPersonController firstPersonController = other.GetComponent<FirstPersonController>();

        if (firstPersonController != null)
        {
            Debug.Log("Removing wind velocity.");
            firstPersonController.ChangeWindDisplacement(-m_windSpeed);
        }
    }
}