using InGame.Manager;

namespace InGame.Object.Item
{
    public class PlayerItem : BaseItem
    {
        public override void ApplyItem(StageManager stageManager)
        {
            inGameContext.ChangeBausMode(BausMode.Default);
            inGameContext.AddLife(1);
        }
    }
}