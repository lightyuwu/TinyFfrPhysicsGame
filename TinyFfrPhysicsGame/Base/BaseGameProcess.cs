namespace TinyFfrPhysicsGame.Base;

public abstract class BaseGameProcess
{
    public abstract void Initialize(GameWindow window);

    public abstract void Update(GameWindow window, float deltaTime);

    public abstract void EarlyRender(GameWindow window, float deltaTime);

    public abstract void RenderImGui(GameWindow window, float deltaTime);

    public virtual void LateRender(GameWindow window, float deltaTime) {}
}