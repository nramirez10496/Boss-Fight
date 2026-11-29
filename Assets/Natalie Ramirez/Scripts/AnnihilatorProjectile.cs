using UnityEngine;

namespace NatalieRoman
{
    public class AnnihilatorProjectile : MonoBehaviour
    {
        [SerializeField] float speed = 15f; //bullet speed
        [SerializeField] int damageAmount = 1; //player damage 
        [SerializeField] float knockbackForce = 5f; //player knockback 
        [SerializeField] float lifetime = 5f; //bullet lifetime 

        void Start()
        {
            Destroy(gameObject, lifetime);//destroy bullet once lifetime done
        }

        void Update()
        {
            transform.position += transform.forward * speed * Time.deltaTime;//bullet forward
        }

        void OnTriggerEnter(Collider other)
        {
            Damageable target = other.GetComponentInParent<Damageable>();//find damageable

            //none is found
            if (target == null)
            {
                return;
            }

            //calc direction to target
            Vector3 direction = target.transform.position - transform.position;
            direction.y = 0f;
            direction.Normalize();

            //damage info
            Damage damage = new Damage();
            damage.amount = damageAmount;
            damage.direction = direction;
            damage.knockbackForce = knockbackForce;

            target.Hit(damage);//apply damage
            Destroy(gameObject);//destroy bullet
        }
    }
}