using VContainer;
using VContainer.Unity;

using UnityEngine;
using Presentation.Abstractions;
using Presentation.Navigation;
using Composition.Installers;
using Presentation.Utils;
using Domain.Modules;
using Domain.Infrastructure;

public class BootstrapLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        DontDestroyOnLoad(gameObject);

        BootstrapInstaller.Install(builder);

        
        builder.Register<ISceneNavigator, SceneNavigator>(Lifetime.Singleton);

        
        builder.Register<Domain.Infrastructure.ISceneCancellation, SceneCancellationProvider>(Lifetime.Scoped);

        
        RegisterModules(builder);

        
        builder.Register<IStartable, BootstrapStart>(Lifetime.Singleton);
    }
    
    private void RegisterModules(IContainerBuilder builder)
    {
        
        builder.Register<Modules.Launcher.LauncherModule>(resolver =>
        {
            var logger = resolver.Resolve<Domain.Infrastructure.ILogger>();
            return new Modules.Launcher.LauncherModule(logger);
        }, Lifetime.Singleton).As<ILauncherModule>().As<IModule>();
        
        builder.Register<Modules.WordClusters.WordClustersModule>(resolver =>
        {
            var logger = resolver.Resolve<Domain.Infrastructure.ILogger>();
            return new Modules.WordClusters.WordClustersModule(logger);
        }, Lifetime.Singleton).As<IGameModule>().As<IModule>();
        
        
        builder.RegisterBuildCallback(resolver =>
        {
            var moduleManager = resolver.Resolve<IModuleManager>();
            var launcherModule = resolver.Resolve<ILauncherModule>();
            var gameModule = resolver.Resolve<IGameModule>();
            
            moduleManager.RegisterModule(launcherModule);
            moduleManager.RegisterModule(gameModule);
        });
    }
}

