namespace DreamSquad.Player.Core
{
    public interface IController
    {
        void Init(PlayerController controller);

        void Update();

        bool IsEnabled { get; }
    }
}
