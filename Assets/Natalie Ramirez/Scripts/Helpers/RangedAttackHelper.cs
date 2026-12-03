using UnityEngine;

namespace NatalieRoman
{
    public class RangedAttackHelper : MonoBehaviour
    {
        [SerializeField] GameObject projectilePrefab;//bullet
        [SerializeField] Transform muzzle;//gun muzzle
        [SerializeField] Transform player; //player target
        [SerializeField] float rotationDuration = 0.3f;//time to turn
        [SerializeField] AudioSource audioSource; //sound player
        [SerializeField] AudioClip firingSound; //gun audio
        bool isRotating;

        public void FireProjectile()
        {
            //ref check
            if (projectilePrefab == null || muzzle == null || player == null)
            {
                return;
            }

            Vector3 direction = player.position - muzzle.position;//calc direction to player
            direction.y = 0f;//horizontal 
            direction.Normalize();
            Quaternion rotation = Quaternion.LookRotation(direction);//projectile face playefr 
            Instantiate(projectilePrefab,muzzle.position,rotation); // spawn bullet at gun muzzle
            audioSource.PlayOneShot(firingSound, 10f);//play gun audio
        }
        public void AlignMuzzle()
        {
            //ref check 
            if (muzzle == null || player == null || isRotating)
            {
                return;
            }

            //calc horiz dir to playr
            Vector3 direction = player.position - muzzle.position;
            direction.y = 0f;

            //dir check 
            if (direction.sqrMagnitude == 0f)
            {
                return;
            }

            direction.Normalize();

            //calc muzzle forward dir
            Vector3 muzzleForward = muzzle.forward;
            muzzleForward.y = 0f;
            muzzleForward.Normalize();

            float angle = Vector3.SignedAngle(muzzleForward, direction, Vector3.up);//calc angle
            Quaternion targetRotation = transform.root.rotation * Quaternion.Euler(0f, angle, 0f);//calc target rotation
            StartCoroutine(RotateToTarget(targetRotation));//rotate to target

        }

        System.Collections.IEnumerator RotateToTarget(Quaternion targetRotation)
        {
            isRotating = true;//rotating now
            Quaternion startingRotation = transform.root.rotation;//annihilator rotation
            float elapsedTime = 0f;//time at 0 

            // rotate to target rotation
            while (elapsedTime < rotationDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / rotationDuration;//calc for rotatuon 
                transform.root.rotation = Quaternion.Slerp(startingRotation,targetRotation, progress);//smooth rotate 
                yield return null;
            }

            transform.root.rotation = targetRotation;//final rotation to target 
            isRotating = false;//finfished rotation
        }
    }
}
