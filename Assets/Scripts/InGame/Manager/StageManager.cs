using System.Collections.Generic;
using InGame.Object;
using InGame.Object.Item;
using UnityEngine;
using UnityEngine.Serialization;

namespace InGame.Manager
{
    // Stage를 관리하기 위한 Manager Class
    // GameManager와는 달리 게임 전반이 아닌 Stage에 한하여 관리한다.
    public class StageManager : MonoBehaviour
    {
        [SerializeField] private Baus baus;
        [SerializeField] private GameObject energyBallPrefab;

        [FormerlySerializedAs("acceleration")] [SerializeField] private float ballAcceleration = 0.1f;
        
        private List<EnergyBall> activatedEnergyBalls = new List<EnergyBall>();
        
        private InGameContext inGameContext;

        public void Bind(InGameContext bindObject)
        {
            inGameContext = bindObject;

            inGameContext.OnUpdateBallSpeed += HandleBallSpeedUpdate;
            inGameContext.OnUpdateBausMode += HandleBausModeUpdate;
            inGameContext.OnBallRegistered += HandleBallRegistered;
            inGameContext.OnPickItem += HandleItemPick;
            inGameContext.OnBrickCountUpdate += HandleBrickCountUpdate;
        }

        private void Update()
        {
            if (inGameContext.CurrentState == InGameState.Play)
            {
                inGameContext.SetBallSpeed(inGameContext.BallSpeed + ballAcceleration * Time.deltaTime);

                foreach (var activatedEnergyBall in activatedEnergyBalls)
                {
                    activatedEnergyBall.SetSpeed(inGameContext.BallSpeed);
                }
            }
        }

        public void SpawnAndAttachEnergyBall()
        {
            GameObject energyBallGameObject = InGameSpawner.Spawn(energyBallPrefab, inGameContext);
            EnergyBall energyBall = energyBallGameObject.GetComponent<EnergyBall>();
            baus.AttachEnergyBall(energyBall, 0.3f);
        }

        public EnergyBall GetActiveEnergyBall()
        {
            if (activatedEnergyBalls.Count > 0)
            {
                return activatedEnergyBalls[0];
            }
            
            return null;
        }

        public void InActiveEnergyBalls()
        {
            foreach (var activatedEnergyBall in activatedEnergyBalls)
            {
                activatedEnergyBall.SetActiveBall(false);
            }
        }
        
        public Baus GetBaus()
        {
            return baus;
        }
        
        private void HandleItemPick(BaseItem item)
        {
            item.ApplyItem(this);
        }

        private void HandleBausModeUpdate(BausMode bausMode)
        {
            baus.ChangeMode(bausMode);
        }

        private void HandleBallSpeedUpdate(float speed)
        {
            foreach (var activatedEnergyBall in activatedEnergyBalls)
            {
                activatedEnergyBall.SetSpeed(speed);
            }
        }
        
        private void HandleBallRegistered(EnergyBall energyBall, bool isRegistered)
        {
            if (isRegistered)
            {
                activatedEnergyBalls.Add(energyBall);
            }
            else
            {
                activatedEnergyBalls.Remove(energyBall);
            }
        }
        
        private void HandleBrickCountUpdate(int brickCount)
        {
            if (brickCount == 0 && inGameContext.CurrentState == InGameState.Play)
            {
                inGameContext.ChangeState(InGameState.GameClear);
            }
        }
    }
}
