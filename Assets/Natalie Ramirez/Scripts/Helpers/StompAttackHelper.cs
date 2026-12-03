using UnityEngine;
using UnityEngine.AI;

namespace NatalieRoman
{
    public class StompAttackHelper : MonoBehaviour
    {
        [SerializeField] GameObject shockwavePrefab;//particles prefab
        [SerializeField] Transform spawnPoint;//whockwave pt at feet 

        public void CreateShockwave()
        {
            Vector3 spawnPosition = spawnPoint.position;//position of spawn pt 

            // find nav mesh pos under boss feet 
            if (NavMesh.SamplePosition(spawnPoint.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                spawnPosition = hit.position;//use as wave pos
            }

            GameObject shockwave = Instantiate(shockwavePrefab,spawnPosition + Vector3.up * 0.05f,Quaternion.identity);//spawn wave on ground
            ParticleSystem particles = shockwave.GetComponent<ParticleSystem>();//start particle

            //if not missing play
            if (particles != null)
            {
                particles.Play();
            }
        }
    }
}
