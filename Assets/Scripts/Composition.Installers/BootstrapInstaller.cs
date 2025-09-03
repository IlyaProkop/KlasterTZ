using VContainer;
using Domain.Repositories;
using Domain.Infrastructure;
using Domain.Services;
using Domain.Modules;
using Domain.Events;
using Infrastructure.Repositories;
using Infrastructure.ProgressStores;
using Infrastructure.Services;
using Infrastructure.Logging;
using Infrastructure.Resources;
using Infrastructure.Events;
using Infrastructure.Modules;
using Application.UseCases;
using UnityEngine;

namespace Composition.Installers
{
    public static class BootstrapInstaller
    {
        public static void Install(IContainerBuilder builder)
        {
            builder.Register<Domain.Infrastructure.ILogger>(resolver => new UnityLogger(Infrastructure.Constants.ResourcePaths.LOGGER_NAME), Lifetime.Singleton);
            builder.Register<IResourceProvider, ResourcesProvider>(Lifetime.Singleton);
            builder.Register<IProgressStore>(resolver =>
                new PlayerPrefsProgressStore(Infrastructure.Constants.ResourcePaths.PROGRESS_KEY, resolver.Resolve<Domain.Infrastructure.ILogger>()),
                Lifetime.Singleton);

            builder.Register<Infrastructure.UI.UIObjectPool>(resolver =>
            {
                var go = new GameObject("UIObjectPool");
                Object.DontDestroyOnLoad(go);
                return go.AddComponent<Infrastructure.UI.UIObjectPool>();
            }, Lifetime.Singleton);

            builder.Register<IProgressService, ProgressService>(Lifetime.Singleton);
            builder.Register<IGameLogicService, GameLogicService>(Lifetime.Singleton);
            builder.Register<ILevelRepository, ResourcesLevelRepository>(Lifetime.Singleton);

            builder.Register<IDomainEventPublisher, DomainEventPublisher>(Lifetime.Singleton);

            builder.Register<IModuleManager, ModuleManager>(Lifetime.Singleton);

            builder.Register<LevelManagementUseCase>(Lifetime.Singleton);
            builder.Register<ProgressManagementUseCase>(Lifetime.Singleton);
            builder.Register<GameplayUseCase>(Lifetime.Singleton);

            builder.RegisterBuildCallback(resolver =>
            {
                var eventPublisher = resolver.Resolve<IDomainEventPublisher>();
                GameEvents.Initialize(eventPublisher);
            });

            Infrastructure.Logging.UnityLogger.Enabled = false; 
        }
    }
}


