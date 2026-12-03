using UnityEngine;
using UnityEngine.AI;

namespace NatalieRoman
{
    public class AnnihilatorDeath : MonoBehaviour
    {
        [SerializeField] Animator animator;//boss animatoe
        [SerializeField] NavMeshAgent agent;//boss agent
        [SerializeField] AnnihilatorController controller;//boss controller
        [SerializeField] AudioSource audioSource; //sound player
        [SerializeField] AudioClip deathSound; //death audio

        public void PlayDeathAnimation()
        {
            //stop boss from changing states/moving.
            controller.enabled = false;
            agent.isStopped = true;
            agent.ResetPath();

            animator.applyRootMotion = true;//death animation movement(falling)
            animator.SetTrigger("Die");//death anim
            audioSource.PlayOneShot(deathSound, 20f);//play death audio
        }
        public void FinishDeath()
        {
            GameManager.instance.GoToNextLevel();//next level scene 
        }
    }
}
