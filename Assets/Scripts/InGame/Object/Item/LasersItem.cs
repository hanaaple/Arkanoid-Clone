using InGame.Manager;

namespace InGame.Object.Item
{
    public class LasersItem : BaseItem
    {
        public override void ApplyItem(StageManager stageManager)
        {
            inGameContext.ChangeBausMode(BausMode.Laser);
        }
    }
}