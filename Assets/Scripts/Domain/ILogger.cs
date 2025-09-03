using System;

namespace Domain.Infrastructure
{
    
    
    
    public interface ILogger
    {
        void Info(string message);
        void Warning(string message);
        void Error(string message);
        void Error(string message, Exception exception);
        void Debug(string message);
    }
}



