using UnityEngine;
using UnityEngine.AI;

namespace NatalieRoman
{
    public class AOEState : AnnihilatorState
    {
        [SerializeField] NavMeshAgent agent;//boss agent 
        [SerializeField] Animator animator;//boss animator 
        [SerializeField] AnnihilatorController controller;//boss controller 
        [SerializeField] ChaseState chaseState;//chase state 
        [SerializeField] float attackDuration = 2.5f;//length of attack 
        [SerializeField] string stompTrigger = "Stomp";//trigger anim
        [SerializeField] float jumpHeight = 3f;//how high boss will jump
        [SerializeField] float jumpDuration = .867f;//time jump takes
        Vector3 startingPosition;//jump start position
        float jumpTimer;//jump progress
        float attackTimer;
        [SerializeField] float jumpStartDelay = 1.35f;//for crouch before jump 

        public override void EnterState()
        {
            agent.isStopped = true;//stop moving during attack 
            attackTimer = attackDuration;//start sttack timer 
            animator.SetTrigger(stompTrigger);//trigger stomp
            startingPosition = transform.position;//boss position at start 
            jumpTimer = 0f;//reset timer 
        }

        public override void UpdateState()
        {
            attackTimer -= Time.deltaTime;//count down attack 
            jumpTimer += Time.deltaTime;//count time since attack start

            //if jump progress passed the delay time (crouch before jump)   
            if (jumpTimer >= jumpStartDelay)
            {
                float progress = Mathf.Clamp01((jumpTimer - jumpStartDelay)/ jumpDuration);//calc jump progress
                float height = Mathf.Sin(progress * Mathf.PI) * jumpHeight;//calc w/ sine curve
                transform.position = startingPosition + Vector3.up * height;//boss jump
            }

            //if timer done back to Chase after attack
            if (attackTimer <= 0f)
            {
                controller.ChangeState(chaseState);
            }
        }

        public override void ExitState()
        {
            animator.ResetTrigger(stompTrigger);//reset stomp trigger

        }
    }
}
