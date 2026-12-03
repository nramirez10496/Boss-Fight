using UnityEngine;

namespace NatalieRoman
{
    public class AnnihilatorDeathHelper : MonoBehaviour
    {
        [SerializeField] AnnihilatorDeath annihilatorDeath;//boss death script

        public void FinishDeath()
        {
            annihilatorDeath.FinishDeath();//call next scene script
        }
    }
}
