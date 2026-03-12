using InGame.Manager;

namespace InGame.Object.Item
{
    public class CatchItem : BaseItem
    {
        public override void ApplyItem(StageManager stageManager)
        {
            inGameContext.ChangeBausMode(BausMode.Catch);
        }
    }
}