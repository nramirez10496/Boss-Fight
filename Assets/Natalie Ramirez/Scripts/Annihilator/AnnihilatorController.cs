using UnityEngine;

namespace NatalieRoman
{
    public class AnnihilatorController : MonoBehaviour
    {
        [SerializeField] AnnihilatorState startingState;//annihilator state at start
        AnnihilatorState currentState;//current state its at 
        
        //3 battle phases 
        public enum BossPhase
        {
            Initial, //starting phase w/ melee and ranged attacks
            MidBattle, //2nd phase w/ added aoe attack
            Enraged //final phase w/ added ultimate attack 
        }

        public BossPhase CurrentPhase { get; private set; } = BossPhase.Initial;//store current pahse 

        void Start()
        {
            currentState = startingState;//at start current state is the start state 
            currentState.EnterState();//call in enter state 
        }

        // Update is called once per frame
        void Update()
        {
            //check existance befre update 
            if (currentState != null)
            {
                currentState.UpdateState();
            }
        }

        public void ChangeState(AnnihilatorState newState)
        {
            currentState.ExitState();//call exit state for the current one and stop/clean up
            currentState = newState;//replace w/ new state
            currentState.EnterState();//start new state 
        }

        public void UpdatePhase(int healthLost, int remainingHealth)
        {
            BossPhase newPhase;//store active phase 

            //health is 16 or less = enraged phase
            if (remainingHealth <= 16)
            {
                newPhase = BossPhase.Enraged;
            }

            //health is 17-33 = mid battle phase
            else if (remainingHealth <= 33)
            {
                newPhase = BossPhase.MidBattle;
            }

            //health is 50-34
            else
            {
                newPhase = BossPhase.Initial;
            }

            //only update phase if changed
            if (newPhase != CurrentPhase)
            {
                CurrentPhase = newPhase;//update phase 
            }
        }
    }
}
