using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Application.Interfaces
{
    /// <summary>
    /// Logger class contract.
    /// </summary>
    public interface ILogger
    {

        void Debug(object message);
        void Info(object message);
        void Warn(object message);
        void Error(object message);
        void Fatal(object message);


        void Debug(object message, Exception exception);
        void Info(object message, Exception exception);
        void Warn(object message, Exception exception);
        void Error(object message, Exception exception);
        void Fatal(object message, Exception exception);


        void Error(Exception exception);
        void Fatal(Exception exception);
    }
}
