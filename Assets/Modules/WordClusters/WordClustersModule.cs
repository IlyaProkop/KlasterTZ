using Cysharp.Threading.Tasks;
using Domain.Modules;
using Domain.Infrastructure;
using Infrastructure.Modules;
using VContainer;

namespace Modules.WordClusters
{   
    public class WordClustersModule : BaseModule, IGameModule
    {
        public override string ModuleId => "WordClusters";
        public override string Version => "1.0.0";
        
        public WordClustersModule(ILogger logger) : base(logger)
        {
        }
        
        public override void RegisterServices(IContainerBuilder builder)
        {            
            builder.Register<Gameplay.GameplayValidator>(Lifetime.Singleton)
                .As<Gameplay.IGameplayValidator>();
            builder.Register<Presentation.GamePresenter>(Lifetime.Transient);
        }
        
        protected override async UniTask OnInitializeAsync()
        {            
            await UniTask.CompletedTask;
        }
        
        protected override async UniTask OnCleanupAsync()
        {            
            await UniTask.CompletedTask;
        }
        
        public object CreateGamePresenter()
        {            
            throw new System.NotImplementedException("Use DI container to resolve GamePresenter");
        }
        
        public object CreateGameStarter()
        {            
            throw new System.NotImplementedException("Use DI container to resolve GameStart");
        }
        
        public object CreateGameplayValidator()
        {           
            throw new System.NotImplementedException("Use DI container to resolve GameplayValidator");
        }
    }
}
