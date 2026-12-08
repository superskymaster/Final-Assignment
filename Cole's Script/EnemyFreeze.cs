using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace Unity.FPS.AI
{
    public class EnemyFreeze : MonoBehaviour
    {
        [Tooltip("Tint color applied to enemy meshes while frozen")]
        public Color FreezeColor = Color.cyan;

        Unity.FPS.AI.EnemyController m_EnemyController;
        NavMeshAgent m_NavMeshAgent;
        Animator m_Animator;
        Renderer[] m_Renderers;
        Color[] m_OriginalColors;
        Coroutine m_FreezeCoroutine;

        public bool IsFrozen { get; private set; }

        void Start()
        {
            m_EnemyController = GetComponent<Unity.FPS.AI.EnemyController>();
            m_NavMeshAgent = GetComponent<NavMeshAgent>();
            m_Animator = GetComponentInChildren<Animator>();

            m_Renderers = GetComponentsInChildren<Renderer>();
            m_OriginalColors = new Color[m_Renderers.Length];
            for (int i = 0; i < m_Renderers.Length; i++)
            {
                if (m_Renderers[i].material.HasProperty("_Color"))
                {
                    m_OriginalColors[i] = m_Renderers[i].material.color;
                }
            }
        }

        public void ApplyFreeze(float duration)
        {
            if (m_FreezeCoroutine != null)
            {
                StopCoroutine(m_FreezeCoroutine);
            }
            m_FreezeCoroutine = StartCoroutine(FreezeRoutine(duration));
        }

        IEnumerator FreezeRoutine(float duration)
        {
            IsFrozen = true;

            if (m_EnemyController != null) m_EnemyController.enabled = false;
            if (m_NavMeshAgent != null && m_NavMeshAgent.isOnNavMesh) m_NavMeshAgent.isStopped = true;
            if (m_Animator != null) m_Animator.speed = 0f;

            SetRenderersColor(FreezeColor, true);

            yield return new WaitForSeconds(duration);

            IsFrozen = false;
            if (m_EnemyController != null) m_EnemyController.enabled = true;
            if (m_NavMeshAgent != null && m_NavMeshAgent.isOnNavMesh) m_NavMeshAgent.isStopped = false;
            if (m_Animator != null) m_Animator.speed = 1f;

            SetRenderersColor(Color.white, false);

            m_FreezeCoroutine = null;
        }

        void SetRenderersColor(Color targetColor, bool applyFreezeColor)
        {
            for (int i = 0; i < m_Renderers.Length; i++)
            {
                if (m_Renderers[i] != null && m_Renderers[i].material.HasProperty("_Color"))
                {
                    m_Renderers[i].material.color = applyFreezeColor ? targetColor : m_OriginalColors[i];
                }
            }
        }
    }
}
