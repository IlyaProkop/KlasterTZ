using System.Threading;

namespace Domain.Infrastructure
{
    
    
    
    public interface ISceneCancellation
    {
        
        
        
        CancellationToken Token { get; }
        
        
        
        
        CancellationToken CreateChildToken();
        
        
        
        
        void Cancel();
    }
}



