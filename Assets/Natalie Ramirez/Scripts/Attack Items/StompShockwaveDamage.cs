using UnityEngine;
using System.Collections.Generic;

namespace NatalieRoman
{
    public class StompShockwaveDamage : MonoBehaviour
    {
        [SerializeField] float expansionSpeed = 5f;//speed wave grows
        [SerializeField] float maxRadius = 7.5f;//vax sixe wave gets
        [SerializeField] int damageAmount = 3;//wave damage 
        [SerializeField] float knockbackForce = 5f;//wave force
        [SerializeField] LayerMask playerLayer;//only hurt player
        float currentRadius = 0f;//size at start 
        HashSet<Damageable> damagedTargets = new HashSet<Damageable>();//track objects damaged by shockwave


        void Update()
        {
            currentRadius += expansionSpeed * Time.deltaTime;//shockwave grows over time
            Collider[] hits = Physics.OverlapSphere(transform.position,currentRadius,playerLayer) ;//check things in wave 

            //each collider detected 
            foreach (Collider hit in hits)
            {
                Damageable target = hit.GetComponentInParent<Damageable>();//find damageable script 

                //ignore things without script or already damaged
                if (target == null || damagedTargets.Contains(target))
                {
                    continue;
                }

                //calc dir away from wave
                Vector3 direction = target.transform.position - transform.position;
                direction.y = 0f;
                direction.Normalize();

                //damage info
                Damage damage = new Damage();
                damage.amount = damageAmount;
                damage.direction = direction;
                damage.knockbackForce = knockbackForce;

                target.Hit(damage);//damage
                damagedTargets.Add(target);//add to already damaged
            }

            // if max size reached destroy wave
            if (currentRadius >= maxRadius)
            {
                Destroy(gameObject);
            }
        }
    }
}
