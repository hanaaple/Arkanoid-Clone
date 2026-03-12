using InGame.Manager;

namespace InGame.Object.Item
{
    public class SlowItem : BaseItem
    {
        public override void ApplyItem(StageManager stageManager)
        {
            inGameContext.ChangeBausMode(BausMode.Default);
            
            float ballSpeed = inGameContext.BallSpeed * 0.5f;
            inGameContext.SetBallSpeed(ballSpeed);
        }
    }
}