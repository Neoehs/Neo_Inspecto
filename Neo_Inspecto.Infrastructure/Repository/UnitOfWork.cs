using Neo_Inspecto.Application.Interfaces;
using Neo_Inspecto.Application.Interfaces.Firebase;
using Neo_Inspecto.Application.Interfaces.IMailServiceRepo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        public UnitOfWork(IAccountMRepository accountMRepository, IMailServiceRepository MailServiceRepository,
            ICountryMaster CountryMasterRepository, IMastersMRepository MastersMRepository,
            IFirebaseNotificationService FirebaseNotificationRepository, IInvitationRepository InvitationRepository)
        {
            AccountM = accountMRepository;
            MailService = MailServiceRepository;
            CountryMaster = CountryMasterRepository;
            MastersMaster = MastersMRepository;
            FirebaseNotification = FirebaseNotificationRepository;
            InvitationService = InvitationRepository;
        }
        public IAccountMRepository AccountM { get; set; }
        public IMailServiceRepository MailService { get; set; }
        public ICountryMaster CountryMaster { get; set; }
        public IMastersMRepository MastersMaster { get; set; }
        public IFirebaseNotificationService FirebaseNotification { get; set; }
        public IInvitationRepository InvitationService { get; set; }
    }
}
