using Cysharp.Threading.Tasks;
using Domain.Modules;
using Domain.Infrastructure;
using Infrastructure.Modules;
using VContainer;

namespace Modules.Launcher
{   
    public class LauncherModule : BaseModule, ILauncherModule
    {
        public override string ModuleId => "Launcher";
        public override string Version => "1.0.0";
        
        public LauncherModule(ILogger logger) : base(logger)
        {
        }        
        public override void RegisterServices(IContainerBuilder builder)
        {
            
        }        
        protected override async UniTask OnInitializeAsync()
        {            
            await UniTask.CompletedTask;
        }        
        protected override async UniTask OnCleanupAsync()
        {            
            await UniTask.CompletedTask;
        }        
        public object CreateMainMenuStarter()
        {
            throw new System.NotImplementedException("Use DI container to resolve MainMenuStart");
        }
        
        public object CreateVictoryStarter()
        {
            throw new System.NotImplementedException("Use DI container to resolve VictoryStart");
        }
    }
}
