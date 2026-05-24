using Microsoft.AspNetCore.Http;
using Neo_Inspecto.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Application.Interfaces
{
    public interface IMastersMRepository : IRepository<RoleMaster>
    {
        public Task<string> Add_RoleMaster(RoleMaster entity);
        public Task<string> Update_RoleMaster(RoleMaster entity);
        public Task<IReadOnlyList<RoleMaster>> GetAllRoleMaster();

        public Task<string> Add_IndustryMaster(IndustryMaster entity);
        public Task<string> Update_IndustryMaster(IndustryMaster entity);
        public Task<IReadOnlyList<IndustryMaster>> GetAllIndustryMaster();

        public Task<string> Add_StandardMaster(StandardMaster entity);
        public Task<string> Update_StandardMaster(StandardMaster entity);
        public Task<IReadOnlyList<StandardMaster>> GetAllStandardMaster();

        public Task<IReadOnlyList<SubscriptionPlanModel>> GetAllSubscriptionPlanMaster();
        public Task<SubscriptionPlanModel> GetByIdSubscriptionPlanMaster(int id);

        public List<string> Fileupload(List<IFormFile> file, string Module_Name);

    }
}
