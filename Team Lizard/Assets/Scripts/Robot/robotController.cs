using UnityEngine;

public class robotController : MonoBehaviour
{
    private Animator m_animator;

    public float speedMultiplier = 1.0f;

    void Start()
    {
        m_animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Scales all animations on this Animator
        m_animator.speed = speedMultiplier;
    }
}
