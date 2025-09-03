using System;
using System.Collections.Generic;
using Domain.Modules;
using Presentation.Abstractions;
using VContainer;
using VContainer.Unity;

namespace Presentation.Composition
{
    
    
    
    public class ModuleStarterFactory
    {
        private readonly IObjectResolver _resolver;
        private readonly IModuleManager _moduleManager;
        
        public ModuleStarterFactory(IObjectResolver resolver, IModuleManager moduleManager)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            _moduleManager = moduleManager ?? throw new ArgumentNullException(nameof(moduleManager));
        }
        
        
        
        
        public IStartable CreateMainMenuStarter()
        {
            var launcherModule = _moduleManager.GetModule<ILauncherModule>();
            if (launcherModule != null)
            {
                
                return _resolver.Resolve<Modules.Launcher.Presentation.MainMenuStart>();
            }
            
            throw new InvalidOperationException("Launcher module not found");
        }
        
        
        
        
        public IStartable CreateVictoryStarter()
        {
            var launcherModule = _moduleManager.GetModule<ILauncherModule>();
            if (launcherModule != null)
            {
                return _resolver.Resolve<Modules.Launcher.Presentation.VictoryStart>();
            }
            
            throw new InvalidOperationException("Launcher module not found");
        }
        
        
        
        
        public IStartable CreateGameStarter()
        {
            var gameModule = _moduleManager.GetModule<IGameModule>();
            if (gameModule != null)
            {
                return _resolver.Resolve<Modules.WordClusters.Presentation.GameStart>();
            }
            
            throw new InvalidOperationException("Game module not found");
        }
    }
}

