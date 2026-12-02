using UnityEngine;
using UnityEngine.AI;

namespace NatalieRoman
{
    public class UltimateBeam : MonoBehaviour
    {
        [SerializeField] LineRenderer lineRenderer;//line beam ref
        [SerializeField] Transform spawnPoint;//pt beam appears
        [SerializeField] Transform player;//player
        [SerializeField] float beamLength = 30f;//how far beam reaches 
        [SerializeField] float trackingSpeed = 45f;//speed it turns to player
        Vector3 currentDirection;//beams dir
        [SerializeField] Transform annihilatorRoot;//boss to rotate
        [SerializeField] float annihilatorTurnSpeed = 90f;//how quick boss rotates
        public Vector3 CurrentDirection => currentDirection;//beam direction
        public bool IsFiring => lineRenderer.enabled;//beam active

        void Awake()
        {
            lineRenderer.enabled = false;//disabled at start s
        }

        public void StartBeam()
        {
            Vector3 direction = player.position - spawnPoint.position;//calc dir to player
            currentDirection = direction.normalized;
            lineRenderer.enabled = true;//enabled
        }

        void Update()
        {
            //ref check
            if (!lineRenderer.enabled || player == null || spawnPoint == null)
            {
                return;
            }

            Vector3 targetDirection = player.position - spawnPoint.position;//calc dir to player current pos
            targetDirection.Normalize();
            currentDirection = Vector3.RotateTowards(currentDirection,targetDirection,trackingSpeed * Mathf.Deg2Rad * Time.deltaTime,0f);//rotate beam to player
            Vector3 horizontalDirection = Vector3.ProjectOnPlane(currentDirection,Vector3.up).normalized;//no up/down

            //h dir check 
            if (horizontalDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(horizontalDirection);//boss face beam dir
                annihilatorRoot.rotation = Quaternion.RotateTowards(annihilatorRoot.rotation,targetRotation,annihilatorTurnSpeed * Time.deltaTime);//rotate boss to tartg
            }

            Vector3 endPosition = spawnPoint.position + currentDirection * beamLength;//calc beam end pos 
            lineRenderer.SetPosition(0, spawnPoint.position);//render start pt is spawn pt
            lineRenderer.SetPosition(1, endPosition);//render end pt is end pos
        }

        public void StopBeam()
        {
            lineRenderer.enabled = false;//disable beam
        }
    }
}
