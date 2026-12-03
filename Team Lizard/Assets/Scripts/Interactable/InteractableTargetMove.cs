using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using Unity.VisualScripting;
using UnityEngine;

namespace Interactable
{
    [Serializable]
    public class MoveSegment
    {
        [Tooltip("Total movement of object in local space.")]
        public Vector3 m_movementAmount;

        [Tooltip("Position of control point along line in local space.")]
        public Vector3 m_curveAmount;

        [Tooltip("Time it should take for object to get from one point to another.")]
        public float m_transitTime;

        [Tooltip("Rotation Amount")]
        public float m_rotationAmount;
    }

    public class InteractableTargetMove : MonoBehaviour, IInteractableTarget
    {
        [SerializeField]
        [Tooltip("List of movements")]
        private List<MoveSegment> m_segments = new();

        [SerializeField]
        [Tooltip("Location of path start relative to object's position.")]
        private Vector3 m_relativeStartPosition;

        private Vector3 m_initialPosition;
        private float m_currentTime;
        private int m_index;
        private int m_end;

        void Awake()
        {
            m_initialPosition = transform.position + m_relativeStartPosition;
        }

        public void OnActivate()
        {
            Play(1, m_segments.Count);
        }

        public void Play(int from, int to)
        {
            bool replay = m_index >= m_end && to <= m_index;

            if (replay || from - 1 > m_index)
            {
                m_index = from - 1;
                m_currentTime = 0;
                transform.position = PointAt(m_index);
            }

            int end = Mathf.Min(to, m_segments.Count);
            m_end = replay ? end : Mathf.Max(m_end, end);
        }

        private Vector3 PointAt(int index)
        {
            Vector3 point = m_initialPosition;
            for (int i = 0; i < index && i < m_segments.Count; i++)
            {
                point += m_segments[i].m_movementAmount;
            }

            return point;
        }

        // FixedUpdate is called once per physics frame
        private void FixedUpdate()
        {
            if (m_index >= m_end)
            {
                return;
            }

            MoveSegment segment = m_segments[m_index];
            m_currentTime += Time.deltaTime;

            // Move between endpoints
            float scaledT = Mathf.Clamp01(m_currentTime / Mathf.Max(segment.m_transitTime, 0.01f));

            Vector3 start = PointAt(m_index);
            transform.position = BezierCurve.EvaluatePoint(start, start + segment.m_movementAmount, start + segment.m_curveAmount, scaledT);

            // Rotate the Obejct
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, segment.m_rotationAmount, 0f), scaledT);

            if (scaledT >= 1)
            {
                m_index++;
                m_currentTime = 0;
            }
        }
    }
}
