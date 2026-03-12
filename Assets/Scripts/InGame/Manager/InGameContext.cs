using System;
using InGame.Object;
using InGame.Object.Item;

namespace InGame.Manager
{
    public enum InGameState
    {
        None,
        WaitToPlay, // n초 후 Play
        Play, // Play
        Death, // n초 대기 후 Wait -> Play
        GameEnd, // 게임 종료
        GameClear, // Game Clear
    }

    // 게임의 상태를 보유하는 클래스
    public class InGameContext
    {
        public InGameState CurrentState { get; private set; }

        private BausMode bausMode;

        public int Score { get; private set; }
        
        public int Life { get; private set; }
        
        public int VisibleBallCount { get; private set; }
        public int ActivatedBallCount { get; private set; }
        
        public float DefaultBallSpeed { get; private set; }
        public float BallSpeed { get; private set; }
        
        public int SpawnedItemCount { get; private set; }
        
        public int BrickCount { get; private set; }
        
        public int CurrentStage { get; private set; }

        public Action<int> OnUpdateScore;
        public Action<int> OnUpdateLife;
        public Action<int> OnBrickCountUpdate;
        
        public Action<float> OnUpdateBallSpeed;
        
        public Action<BausMode> OnUpdateBausMode;
        
        public Action<InGameState, InGameState> OnChangeGameState;
        
        /// <param name="isRegistered">
        /// true: Register  
        /// false: Unregister
        /// </param>
        public Action<EnergyBall, bool> OnBallRegistered;

        public Action<BaseItem> OnPickItem;

        public void Initialize(float ballSpeed)
        {
            ChangeState(InGameState.None);
            ChangeBausMode(BausMode.Default);
            SetLife(3);
            CurrentStage = 1;
            SetScore(0);
            SpawnedItemCount = 0;
            VisibleBallCount = 0;
            ActivatedBallCount = 0;
            DefaultBallSpeed = ballSpeed;
            SetBallSpeed(ballSpeed);
            SetBrickCount(0);
        }

        public void AddScore(int delta)
        {
            SetScore(Score + delta);
        }
        
        public void AddLife(int delta)
        {
            SetLife(Life + delta);
        }

        public void AddBrickCount(int delta)
        {
            SetBrickCount(BrickCount + delta);
        }

        private void SetBrickCount(int brickCount)
        {
            BrickCount = brickCount;
            OnBrickCountUpdate?.Invoke(BrickCount);
        }
    
        public void ChangeState(InGameState nextState)
        {
            if (CurrentState == nextState)
            {
                return;
            }
        
            InGameState prevState = CurrentState;
            CurrentState = nextState;
            OnChangeGameState?.Invoke(prevState, nextState);
        }

        public void ChangeBausMode(BausMode bausMode)
        {
            if (this.bausMode == bausMode)
            {
                return;
            }
            
            this.bausMode = bausMode;
            OnUpdateBausMode?.Invoke(bausMode);
        }

        public void SetBallSpeed(float ballSpeed)
        {
            BallSpeed = ballSpeed;
            OnUpdateBallSpeed?.Invoke(BallSpeed);
        }

        public void RegisterBall(EnergyBall energyBall)
        {
            VisibleBallCount++;
            ActivatedBallCount++;
            OnBallRegistered?.Invoke(energyBall, true);
        }
        
        public void UnRegisterBall(EnergyBall energyBall)
        {
            VisibleBallCount--;
            OnBallRegistered?.Invoke(energyBall, false);
        }

        public void InActivateBall()
        {
            ActivatedBallCount--;
        }
        
        public void RegisterItem(BaseItem item)
        {
            SpawnedItemCount++;
        }

        public void UnRegisterItem(BaseItem item)
        {
            SpawnedItemCount--;
        }

        public void PickItem(BaseItem item)
        {
            OnPickItem?.Invoke(item);
        }

        private void SetScore(int score)
        {
            Score = score;
            OnUpdateScore?.Invoke(Score);
        }

        private void SetLife(int life)
        {
            Life = life;
            OnUpdateLife?.Invoke(Life);
        }
    }
}