using System.Collections.Generic;
using Interactable;
using UnityEngine;

public class robotController : MonoBehaviour
{
    private Animator m_animator;

    private float m_speedMultiplier = 1.0f;

    private Vector3 m_lastPosition;

    private float m_currentSpeed;

    void Start()
    {
        m_animator = GetComponent<Animator>();
        m_lastPosition = transform.parent.position;
    }
    void Update()
    { 
        // Distance moved since last frame divided by time elapsed
        m_currentSpeed = Vector3.Distance(transform.parent.position, m_lastPosition) / Time.deltaTime;

        // Update lastPosition for the next frame
        m_lastPosition = transform.parent.position;

        // Scales all animations on this Animator
        if (m_currentSpeed > 0)
        {
            m_animator.speed = m_currentSpeed / 40;
        }   
    }
}
