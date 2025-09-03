namespace Domain.Modules
{
    
    
    
    public interface IGameModule : IModule
    {
        
        
        
        object CreateGamePresenter();
        
        
        
        
        object CreateGameStarter();
        
        
        
        
        object CreateGameplayValidator();
    }
}

