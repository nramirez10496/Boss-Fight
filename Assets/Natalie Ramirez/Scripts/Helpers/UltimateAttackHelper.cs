using UnityEngine;

namespace NatalieRoman
{
    public class UltimateAttackHelper : MonoBehaviour
    {
        [SerializeField] UltimateBeam ultimateBeam;//beam ref

        public void StartUltimateBeam()
        {
            ultimateBeam.StartBeam();//call to activate beam
        }

        public void StopUltimateBeam()
        {
            ultimateBeam.StopBeam();//call to deactivate beam
        }
    }
}
