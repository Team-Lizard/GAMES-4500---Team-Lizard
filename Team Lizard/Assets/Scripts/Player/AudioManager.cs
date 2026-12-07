using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Tooltip("Player footstep sound")]
    public AK.Wwise.Event m_playerFootstepEvent;

    [Tooltip("Robot's footstep sound")]
    public AK.Wwise.Event m_robotFootstepEvent;

    [Tooltip("")]
    private AK.Wwise.Event m_jumpEvent;

    [Tooltip("Landing sound")]
    public AK.Wwise.Event m_landingEvent;

    [Tooltip("Wallrunning footstep sound")]
    public AK.Wwise.Event m_wallRunFootstepEvent;

    [Tooltip("Sliding sound")]
    public AK.Wwise.Event m_slidingEvent;

    [Tooltip("Pink Noise")]
    public AK.Wwise.Event m_pinkNoise;

    private void Awake()
    {
        m_pinkNoise.Post(gameObject);
    }

    public void PlayPlayerFootstep()
    {
        m_playerFootstepEvent.Post(gameObject);
    }

    public void PlayRobotFootstep()
    {
        m_robotFootstepEvent.Post(gameObject);
    }

    public void PlayJump()
    {
        m_jumpEvent.Post(gameObject);
    }
    public void PlayWallRun()
    {
        m_jumpEvent.Post(gameObject);
    }
    public void PlaySlide()
    {
        m_jumpEvent.Post(gameObject);
    }
    public void PlayJumpScare()
    {
        m_jumpEvent.Post(gameObject);
    }
    public void PlayLanding()
    {
        m_jumpEvent.Post(gameObject);
    }
    public void PlayPinkNoise()
    {
        m_jumpEvent.Post(gameObject);
    }

}
