using Core.Overlap;
using InGame.Interface;
using InGame.Manager;
using UnityEngine;

namespace InGame.Object
{
    [RequireComponent(typeof(BoxCollider))]
    public class DeathZone : MonoBehaviour, IInGameContextUser, IOverlapListener
    {
        private InGameContext inGameContext;
        
        public void Bind(InGameContext context)
        {
            inGameContext = context;
        }

        public void OnOverlapEnter(GameObject other)
        {
            if (other.TryGetComponent(out EnergyBall energyBall))
            {
                inGameContext.InActivateBall();
                if (inGameContext.ActivatedBallCount == 0)
                {
                    inGameContext.ChangeState(InGameState.Death);
                }
            }
        }
    }
}