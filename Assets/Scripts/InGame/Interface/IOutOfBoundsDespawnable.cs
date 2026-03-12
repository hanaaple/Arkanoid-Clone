namespace InGame.Interface
{
    // 범위를 나갈 경우 자동으로 Despawn되는 Interface
    public interface IOutOfBoundsDespawnable
    {
        void Despawn();
    }
}