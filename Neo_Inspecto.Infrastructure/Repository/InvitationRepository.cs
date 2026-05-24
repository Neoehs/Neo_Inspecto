using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Neo_Inspecto.Application.Interfaces;
using Neo_Inspecto.Core.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Neo_Inspecto.Infrastructure.Repository
{
    public class InvitationRepository : IInvitationRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration configuration;
        private IHostingEnvironment Environment;
        #endregion

        #region ===[ Constructor ]=================================================================
        public InvitationRepository(IConfiguration configuration, IHostingEnvironment _environment)
        {
            this.configuration = configuration;
            Environment = _environment;
        }

        #endregion

        #region ===[ Public Methods]=============================================================
        public async Task<bool> AcceptInvitation(Guid token)
        {
            const string procedure = "USP_M_User_Invitation_Accept";
            using IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection"));
            int result = await connection.QuerySingleOrDefaultAsync<int>(procedure, new { Invitation_Token = token }, commandType: CommandType.StoredProcedure);
            return result == 1;
        }

        public Task<string> AddAsync(RegisterDto entity)
        {
            throw new NotImplementedException();
        }

        public Task<string> DeleteAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<RegisterDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<RegisterDto> GetByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> RejectInvitation(Guid token)
        {
            const string procedure = "USP_M_USER_INVITATION_REJECT";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.ExecuteAsync(procedure, new { Invitation_Token = token }, commandType: CommandType.StoredProcedure);
                return result > 0;
            }
        }

        public Task<string> UpdateAsync(RegisterDto entity)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
