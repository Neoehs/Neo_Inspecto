using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Application.Interfaces.Firebase
{
    public interface IFirebaseNotificationService
    {
        public Task SendNotificationAsync();
    }
}
