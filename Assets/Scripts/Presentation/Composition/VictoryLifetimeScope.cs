using VContainer;
using VContainer.Unity;
using Presentation.Utils;
using Presentation.Composition;

public class VictoryLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<Domain.Infrastructure.ISceneCancellation, SceneCancellationProvider>(Lifetime.Scoped);
        
        
        builder.Register<ModuleStarterFactory>(Lifetime.Singleton);
        
        
        builder.Register<IStartable>(resolver => 
        {
            var factory = resolver.Resolve<ModuleStarterFactory>();
            return factory.CreateVictoryStarter();
        }, Lifetime.Singleton);
        
        
        builder.Register<Modules.Launcher.Presentation.VictoryStart>(Lifetime.Singleton);
    }
}

