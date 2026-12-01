using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Tooltip("Player footstep sound")]
    public AK.Wwise.Event m_playerFootstep;

    [Tooltip("Robot's footstep sound")]
    public AK.Wwise.Event m_robotFootstep;

    [SerializeField]
    private AK.Wwise.Event m_jumpEvent;

    public void PlayPlayerFootstep()
    {
        m_playerFootstep.Post(gameObject);
    }

    public void PlayRobotFootstep()
    {
        m_robotFootstep.Post(gameObject);
    }

    public void PlayJump()
    {
        m_jumpEvent.Post(gameObject);
    }
}
