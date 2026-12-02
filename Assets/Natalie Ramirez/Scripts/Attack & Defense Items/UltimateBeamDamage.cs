using UnityEngine;

namespace NatalieRoman
{
    public class UltimateBeamDamage : MonoBehaviour
    {
        [SerializeField] UltimateBeam ultimateBeam;//beam script
        [SerializeField] Transform spawnPoint;//beam spawn pt
        [SerializeField] float beamLength = 30f;//lenth beam for detection
        [SerializeField] float beamRadius = 1f;//detection radius 
        [SerializeField] int damageAmount = 2;//damage from beam
        [SerializeField] float knockbackForce = 5f;//beam force
        [SerializeField] float damageCooldown = 0.5f;//how fast to damage again
        [SerializeField] LayerMask targetLayer;//player layer for damge
        float nextDamageTime;//time to pply damage

        void Update()
        {
            //ref check
            if (ultimateBeam == null || spawnPoint == null)
            {
                return;
            }

            //check dam only if firing 
            if (!ultimateBeam.IsFiring)
            {
                return;
            }

            //check cooldown 
            if (Time.time < nextDamageTime)
            {
                return;
            }

            Vector3 direction = ultimateBeam.CurrentDirection;//firing dir

            //detect colliders w/ radius and length
            if (Physics.SphereCast(spawnPoint.position,beamRadius,direction,out RaycastHit hit,beamLength,targetLayer))
            {
                Damageable target = hit.collider.GetComponentInParent<Damageable>();//look fo rdamagable script

                //only damagee if script found
                if (target != null)
                {
                    //damage info
                    Damage damage = new Damage();
                    damage.amount = damageAmount;
                    damage.direction = direction;
                    damage.knockbackForce = knockbackForce;

                    target.Hit(damage);//damage
                    nextDamageTime = Time.time + damageCooldown;//when next damage based on cooldown 
                }
            }
        }
    }
}