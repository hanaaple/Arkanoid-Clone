using InGame.Manager;

namespace InGame.Interface
{
    // InGameContext 바인딩 가능한 ContextUser
    // GameManager에 의해 InGame Objects Root 하위 오브젝트가 Bind된다.
    public interface IInGameContextUser
    {
        void Bind(InGameContext context);
    }
}