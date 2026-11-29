using UnityEngine;
using UnityEngine.AI;

namespace NatalieRoman
{
    public class RangedState : AnnihilatorState
    {
        [SerializeField] NavMeshAgent agent; //boss agent
        [SerializeField] Animator animator;//boss animator
        [SerializeField] AnnihilatorController controller;//boss controller
        [SerializeField] ChaseState chaseState; //return state 
        [SerializeField] float attackDuration = 2.16f;//attack length
        [SerializeField] string rangedTrigger = "Ranged"; //animator trigger
        float attackTimer;// timer for attack 

        public override void EnterState()
        {
            agent.isStopped = true;//stop moving while attack
            attackTimer = attackDuration; //start attack timer
            animator.SetTrigger(rangedTrigger);//play animation
        }

        public override void UpdateState()
        {
            attackTimer -= Time.deltaTime;//count down attack timer

            //return to chase when attack done
            if (attackTimer <= 0f)
            {
                controller.ChangeState(chaseState);
            }
        }

        public override void ExitState()
        {
            animator.ResetTrigger(rangedTrigger);//undo trigger 
        }
    }
}