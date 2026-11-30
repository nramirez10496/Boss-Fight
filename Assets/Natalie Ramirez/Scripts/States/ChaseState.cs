using UnityEngine;
using UnityEngine.AI;

namespace NatalieRoman
{
    public class ChaseState : AnnihilatorState
    {
        [SerializeField] Transform player;//player ref 
        [SerializeField] NavMeshAgent agent;//annihilator nav agent  ref
        [SerializeField] AnnihilatorController controller;
        [SerializeField] MeleeState meleeState;//melee state 
        [SerializeField] float meleeRange = 3f;//dist for melee attak
        [SerializeField] RangedState rangedState;//ranged state
        [SerializeField] float rangedRange = 10f;//dist boss can shoot
        [SerializeField] float rangedCooldown = 4f; //cooldown dor  ranged attack
        float nextRangedAttackTime; //when next ranged attack allowed
        [SerializeField] AOEState stompState;//stomp state
        [SerializeField] float stompRange = 8f;//max dist to stomp
        [SerializeField] float stompCooldown = 8f;//cooldown avoid back to back attack 
        float nextStompAttackTime;//next stomp allowed 
        [SerializeField] UltimateState ultimateState;//energy blast state

        public override void EnterState()
        {
            agent.isStopped = false;//cont movement 

            //check player ref
            if (player != null)
            {
                agent.SetDestination(player.position);//nav agent detinantoon is player position
            }
        }

        public override void UpdateState()
        {
            //check player existance and agent on navmesh 
            if (player == null || !agent.isOnNavMesh)
            {
                return;//if none 
            }

            float distance = Vector3.Distance(transform.position,player.position);//check dist between player and annihilator

            //if player is close enough melee attack 
            if (distance <= meleeRange)
            {
                controller.ChangeState(meleeState);//melee attack
                return;
            }

            //if player is in stomp range attack + cooldown
            if (distance <= stompRange && Time.time >= nextStompAttackTime)
            {
                nextStompAttackTime = Time.time + stompCooldown;//allowed attack time
                controller.ChangeState(stompState);//stomp attack
                return;
            }

            //if player is far enough range attack  + cooldown done 
            if (distance >= rangedRange && Time.time >= nextRangedAttackTime)
            {
                nextRangedAttackTime = Time.time + rangedCooldown;//allowed attack time 
                controller.ChangeState(rangedState);//ranged attack 
                return;
            }

            agent.SetDestination(player.position);//update dest with current position 
        }

        public override void ExitState()
        {
            agent.isStopped = true;//stop agent movement when innactive 
        }
    }
}
