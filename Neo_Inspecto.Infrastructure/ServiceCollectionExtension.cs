using Microsoft.Extensions.DependencyInjection;
using Neo_Inspecto.Application.Interfaces;
using Neo_Inspecto.Application.Interfaces.Firebase;
using Neo_Inspecto.Application.Interfaces.IMailServiceRepo;
using Neo_Inspecto.Infrastructure.Repository;
using Neo_Inspecto.Infrastructure.Repository.Firebase;
using Neo_Inspecto.Infrastructure.Repository.MailServiceRepo;

namespace Neo_Inspecto.Infrastructure
{
    public static class ServiceCollectionExtension
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddTransient<IMailServiceRepository, MailServiceRepository>();
            services.AddTransient<IUnitOfWork, UnitOfWork>();
            services.AddTransient<IAccountMRepository, AccountMRepository>();
            services.AddTransient<ICountryMaster, CountryMasterRepository>();
            services.AddTransient<IMastersMRepository, MastersMRepository>();
            services.AddTransient<IFirebaseNotificationService, FirebaseNotificationService>();
            services.AddTransient<IInvitationRepository, InvitationRepository>();
        }
    }
}
