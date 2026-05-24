using Neo_Inspecto.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Application.Interfaces
{
    public interface IInvitationRepository : IRepository<RegisterDto>
    {
        public Task<bool> AcceptInvitation(Guid token);

        public Task<bool> RejectInvitation(Guid token);
    }
}
