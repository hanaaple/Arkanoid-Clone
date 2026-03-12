namespace InGame.Object
{
    public class HardWallBrick : Brick
    {
        protected override int GetScore()
        {
            return inGameContext.CurrentStage * 50;
        }
    }
}