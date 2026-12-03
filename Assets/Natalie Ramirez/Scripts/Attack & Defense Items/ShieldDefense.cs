using UnityEngine;

namespace NatalieRoman
{
    public class ShieldDefense : MonoBehaviour
    {
        [SerializeField] Damageable damageable;//boss damageable 
        [SerializeField] float shieldDuration = 5f;//shield active time
        [SerializeField] int hitsRequired = 3;//hits (per hitwindow) to activate
        [SerializeField] float hitWindow = 4f;//time (with hits) to activate 
        [SerializeField] float shieldCooldown = 5f;//cooldown time 
        [SerializeField] GameObject shieldBubble;//visual for shiels
        float nextShieldAvailableTime;//nex time it can activate 
        int hitsReceived;//num hits within window
        float hitWindowTimer;//timeleft for hits to count
        float shieldTimer;//time shield remains active
        [SerializeField] AudioSource audioSource; //sound player
        [SerializeField] AudioClip shieldSound; // shield audio
        public bool IsShieldActive { get; private set; }//check shield activation

        void Update()
        {
            //check if hit window still running
            if (hitWindowTimer > 0f)
            {
                hitWindowTimer -= Time.deltaTime;//countdown hit window

                //has hit widow run out
                if (hitWindowTimer <= 0f)
                {
                    hitsReceived = 0;//reset hits to 0
                    hitWindowTimer = 0f;//avoid neg
                }
            }

            //not active, rest isnt needed
            if (!IsShieldActive)
            {
                return;
            }

            damageable.ResetIFrames();//prevent damage w/ shield 
            shieldTimer -= Time.deltaTime;//countdown shield time

            //if shield timer donw
            if (shieldTimer <= 0f)
            {
                IsShieldActive = false;//inactive shield
                shieldBubble.SetActive(false);//no visual shield
            }
        }

        public void ActivateShield()
        {
            //if shield active or cooldown nnot done
            if (IsShieldActive || Time.time < nextShieldAvailableTime)
            {
                return;
            }

            IsShieldActive = true;//shield active
            shieldTimer = shieldDuration;//set shield duration
            nextShieldAvailableTime = Time.time + shieldCooldown;//calc when shield will be available again
            shieldBubble.SetActive(true);//shield visual
            audioSource.PlayOneShot(shieldSound,15f);//play shield audio
        }

        public void RegisterHit(Damage damage)
        {
            //ignore hits with shield
            if (IsShieldActive)
            {
                return;
            }

            //start 4sec hit window with first hit 
            if (hitsReceived == 0)
            {
                hitWindowTimer = hitWindow;
            }

            hitsReceived++;//add hit to counter

            //if 3 required hits reached
            if (hitsReceived >= hitsRequired)
            {
                hitsReceived = 0;//reset hit count
                hitWindowTimer = 0f;//stop hit window
                ActivateShield();//activate shield
            }
        }
    }
}
