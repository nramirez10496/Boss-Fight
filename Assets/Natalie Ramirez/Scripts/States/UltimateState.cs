using UnityEngine;
using UnityEngine.AI;

namespace NatalieRoman
{
    public class UltimateState : AnnihilatorState
    {
        [SerializeField] NavMeshAgent agent;//boss agent
        [SerializeField] Animator animator;//boss animator
        [SerializeField] AnnihilatorController controller;//boss controller
        [SerializeField] ChaseState chaseState;//chase state ref
        [SerializeField] float chargeDuration = 2.5f;//how long boss powers up
        [SerializeField] string chargeTrigger = "UltimateCharge";//anim trigger charge up
        [SerializeField] string releaseTrigger = "UltimateRelease";//anim trigger release
        float chargeTimer;//track power up 
        bool releaseStarted;//when release starts/finish
        [SerializeField] float releaseDuration = 7f;//how long release lasts 
        float releaseTimer;//track release

        public override void EnterState()
        {
            agent.isStopped = true;//stop movement during attack
            agent.ResetPath();//clear nav path
            chargeTimer = chargeDuration;//charge timer set to charge time
            releaseStarted = false;
            animator.SetTrigger(chargeTrigger);//chargeup anim
        }

        public override void UpdateState()
        {
            //if still in charging phase
            if (!releaseStarted)
            {
                chargeTimer -= Time.deltaTime;//count down

                //if charge time done
                if (chargeTimer <= 0f)
                {
                    releaseStarted = true;
                    releaseTimer = releaseDuration;//start release timer
                    animator.SetTrigger(releaseTrigger);//release anim
                }
                return;
            }
            releaseTimer -= Time.deltaTime;//countdown release timer
            
            //if release time done
            if (releaseTimer <= 0f)
            {
                controller.ChangeState(chaseState);//return to chase
            }
        }

        public override void ExitState()
        {
            agent.isStopped = false;//moveagain
            animator.ResetTrigger(chargeTrigger);//reset trigger
            animator.ResetTrigger(releaseTrigger);//reset trigger
        }
    }
}
