using VContainer;
using VContainer.Unity;

namespace Game
{
    // Root DI scope for the whole app. Register services here; scene-specific scopes become children.
    public sealed class GameLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<GameEntryPoint>();
        }
    }
}
