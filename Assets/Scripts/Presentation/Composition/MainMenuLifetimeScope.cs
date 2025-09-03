using VContainer;
using VContainer.Unity;
using Presentation.Utils;
using Presentation.Composition;

public class MainMenuLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<Domain.Infrastructure.ISceneCancellation, SceneCancellationProvider>(Lifetime.Scoped);
        
        
        builder.Register<ModuleStarterFactory>(Lifetime.Singleton);
        
        
        builder.Register<IStartable>(resolver => 
        {
            var factory = resolver.Resolve<ModuleStarterFactory>();
            return factory.CreateMainMenuStarter();
        }, Lifetime.Singleton);
        
        
        builder.Register<Modules.Launcher.Presentation.MainMenuStart>(Lifetime.Singleton);
    }
}

