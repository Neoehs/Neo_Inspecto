using Neo_Inspecto.Application.Interfaces.Firebase;
using Neo_Inspecto.Application.Interfaces.IMailServiceRepo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Application.Interfaces
{
    public interface IUnitOfWork
    {
        IAccountMRepository AccountM { get; set; }
        IMailServiceRepository MailService { get; set; }
        ICountryMaster CountryMaster { get; set; }
        IMastersMRepository MastersMaster { get; set; }
        IFirebaseNotificationService FirebaseNotification { get; set; }
        IInvitationRepository InvitationService { get; set; }
    }
}
