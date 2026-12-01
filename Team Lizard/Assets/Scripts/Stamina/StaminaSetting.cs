using System;
using UnityEngine;

[Serializable]
public class StaminaSetting
{
    [SerializeField]
    [Tooltip("Stamina cost to activate this ability.")]
    private float m_cost;
    [SerializeField]
    [Tooltip("Is this ability accessible when the game starts?")]
    private bool m_isEnabledOnStart = true;

    private bool m_isEnabled = false;

    /// <summary>
    /// Returns true if the ability is enabled, false otherwise.
    /// </summary>
    public bool IsEnabled()
    {
        return m_isEnabled || m_isEnabledOnStart;
    }

    /// <summary>
    /// Makes this ability accessible.
    /// </summary>
    public void Enable()
    {
        m_isEnabled = true;
    }

    /// <summary>
    /// Makes this ability accessible.
    /// </summary>
    public void SetStaminaCost(float value)
    {
        m_cost = value;
    }

    /// <summary>
    /// Cost of ability, cost is above max stamina is ability isn't enabled.
    /// </summary>
    /// <returns></returns>
    public float GetCost()
    {
        // Return more than the max stamina if not enabled.
        return (m_isEnabled || m_isEnabledOnStart) ? m_cost : 101;
    }
}
