using UnityEngine;

namespace NatalieRoman
{
    public class StompAttackHelper : MonoBehaviour
    {
        [SerializeField] GameObject shockwavePrefab;//particles prefab
        [SerializeField] Transform spawnPoint;//whockwave pt at feet 

        public void CreateShockwave()
        {
            GameObject shockwave = Instantiate(shockwavePrefab,spawnPoint.position,Quaternion.identity);//spawn shockwave at feet pos 
            ParticleSystem particles = shockwave.GetComponent<ParticleSystem>();//start particle 

            //if not missing play 
            if (particles != null)
            {
                particles.Play();
            }
        }
    }
}
