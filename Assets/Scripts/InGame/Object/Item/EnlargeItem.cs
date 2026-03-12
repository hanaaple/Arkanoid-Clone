using InGame.Manager;

namespace InGame.Object.Item
{
    public class EnlargeItem : BaseItem
    {
        public override void ApplyItem(StageManager stageManager)
        {
            inGameContext.ChangeBausMode(BausMode.Expand);
        }
    }
}