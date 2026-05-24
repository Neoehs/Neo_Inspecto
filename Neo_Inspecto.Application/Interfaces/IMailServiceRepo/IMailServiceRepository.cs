using Neo_Inspecto.Core.Entities.Mail;
using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Application.Interfaces.IMailServiceRepo
{
    public interface IMailServiceRepository
    {
        public Task Send_Mail_Notification();
    }
}
