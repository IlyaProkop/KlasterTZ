using VContainer;
using VContainer.Unity;
using Presentation.Utils;
using Presentation.Composition;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<Domain.Infrastructure.ISceneCancellation, SceneCancellationProvider>(Lifetime.Scoped);
        
        
        builder.Register<ModuleStarterFactory>(Lifetime.Singleton);
        
        
        builder.Register<IStartable>(resolver => 
        {
            var factory = resolver.Resolve<ModuleStarterFactory>();
            return factory.CreateGameStarter();
        }, Lifetime.Singleton);
        
        
        builder.Register<Modules.WordClusters.Gameplay.GameplayValidator>(Lifetime.Singleton)
            .As<Modules.WordClusters.Gameplay.IGameplayValidator>();
        builder.Register<Modules.WordClusters.Presentation.GamePresenter>(Lifetime.Transient);
        builder.Register<Modules.WordClusters.Presentation.GameStart>(Lifetime.Singleton);
    }
}

