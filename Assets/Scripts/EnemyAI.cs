using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    [Header("Speed Settings")]
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 7.0f;
    public bool isSprinting = false;

    [Header("Jump Settings")]
    public float jumpDuration = 1.0f;
    public float jumpHeight = 2.0f;

    private NavMeshAgent agent;
    private Animator animator;
    private bool isJumping = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        if (agent == null) Debug.LogError("Missing NavMeshAgent component!");
        
        agent.autoTraverseOffMeshLink = false;
    }

    [ContextMenu("Toggle Sprint")]
    public void ToggleSprint()
    {
        isSprinting = !isSprinting;
    }

    void Update()
    {
        if (player == null) return;

        if (!isJumping)
        {
            float targetSpeed = isSprinting ? sprintSpeed : walkSpeed;
            agent.speed = targetSpeed;
            agent.SetDestination(player.position);

            if (animator != null)
            {
                float currentSpeed = animator.GetFloat("Speed");
                float animTarget = agent.velocity.magnitude > 0.1f ? (isSprinting ? 1f : 0.5f) : 0f;
                animator.SetFloat("Speed", Mathf.Lerp(currentSpeed, animTarget, Time.deltaTime * 5f));
                
                animator.SetBool("IsGrounded", true);
            }

            if (agent.isOnOffMeshLink)
            {
                StartCoroutine(TraverseLink());
            }
        }
    }

    IEnumerator TraverseLink()
    {
        isJumping = true;
        
        if (animator != null)
        {
            animator.SetBool("IsGrounded", false);
            animator.SetTrigger("Jump");
        }

        OffMeshLinkData data = agent.currentOffMeshLinkData;
        Vector3 startPos = agent.transform.position;
        
        Vector3 endLinkPos = data.endPos;
        if (Vector3.Distance(startPos, data.endPos) < Vector3.Distance(startPos, data.startPos))
        {
            endLinkPos = data.startPos;
        }
        Vector3 targetPos = endLinkPos + Vector3.up * agent.baseOffset;

        Quaternion startRot = agent.transform.rotation;
        Quaternion endRot = Quaternion.LookRotation(targetPos - startPos);

        float time = 0.0f;
        while (time < jumpDuration)
        {
            time += Time.deltaTime;
            float t = time / jumpDuration;

            Vector3 currentPos = Vector3.Lerp(startPos, targetPos, t);
            float yOffset = Mathf.Sin(t * Mathf.PI) * jumpHeight;
            currentPos.y += yOffset;

            if (animator != null)
            {
                float verticalVel = (t < 0.5f) ? 5f : -5f;
                animator.SetFloat("VerticalVelocity", verticalVel);
            }

            agent.transform.position = currentPos;
            agent.transform.rotation = Quaternion.Lerp(startRot, endRot, t);

            yield return null;
        }

        agent.CompleteOffMeshLink();
        
        if (animator != null)
        {
            animator.SetBool("IsGrounded", true);
            animator.SetFloat("VerticalVelocity", 0f);
        }

        isJumping = false;
    }
}
