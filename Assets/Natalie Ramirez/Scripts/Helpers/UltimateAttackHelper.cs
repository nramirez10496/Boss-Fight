using UnityEngine;

namespace NatalieRoman
{
    public class UltimateAttackHelper : MonoBehaviour
    {
        [SerializeField] UltimateBeam ultimateBeam;//beam ref
        [SerializeField] AudioSource audioSource; //sound player
        [SerializeField] AudioClip chargeUpSound; //charge up audio
        [SerializeField] AudioClip beamFireSound; //firing audio

        public void StartUltimateBeam()
        {
            ultimateBeam.StartBeam();//call to activate beam
            audioSource.PlayOneShot(beamFireSound, 15f);//play firing audio

        }

        public void StopUltimateBeam()
        {
            ultimateBeam.StopBeam();//call to deactivate beam
        }

        public void PlayChargeUpSound()
        {
            audioSource.PlayOneShot(chargeUpSound,8f);//play charge up audio
        }
    }
}
