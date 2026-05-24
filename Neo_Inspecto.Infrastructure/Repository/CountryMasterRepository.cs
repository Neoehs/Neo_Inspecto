using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Neo_Inspecto.Application.Interfaces;
using Neo_Inspecto.Core.Entities;
using Newtonsoft.Json;
using System.Data;

namespace Neo_Inspecto.Infrastructure.Repository
{
    public class CountryMasterRepository : ICountryMaster
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration configuration;

        #endregion

        #region ===[ Constructor ]=================================================================

        public CountryMasterRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        #endregion

        #region ===[ ICountryMasterRepository Methods ]==================================================
        public async Task<string> AddAsync(CountryDto entity)
        {
            string Addprocedure = "USP_M_Country_Insert";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Country_Name", entity.Country_Name, DbType.String);
                parameters.Add("@Country_Code", entity.Country_Code, DbType.String);
                parameters.Add("@Created_By", entity.Created_By, DbType.Int32);
                var result = await connection.QueryFirstOrDefaultAsync<ResponseM>(Addprocedure, parameters, commandType: CommandType.StoredProcedure);
                if (result != null)
                {
                    return JsonConvert.SerializeObject(result);
                }
                else
                {
                    return JsonConvert.SerializeObject(new { Status_Code = "500", Message = "No response from procedure." });
                }
            }
        }

        public async Task<string> DeleteAsync(long id)
        {
            string Deleteprocedure = "USP_M_Country_Delete";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryFirstOrDefaultAsync<ResponseM>(Deleteprocedure, new { id = id }, commandType: CommandType.StoredProcedure);
                if (result != null)
                {
                    return JsonConvert.SerializeObject(result);
                }
                else
                {
                    return JsonConvert.SerializeObject(new { Status_Code = "500", Message = "No response from procedure." });
                }
            }
        }

        public async Task<IReadOnlyList<CountryDto>> GetAllAsync()
        {
            string GetAllprocedure = "USP_M_Country_Get_All";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryAsync<CountryDto>(GetAllprocedure);
                return result.ToList();
            }
        }

        public async Task<CountryDto> GetByIdAsync(long id)
        {
            string GetByIdprocedure = "USP_M_Country_Get_By_Id";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QuerySingleOrDefaultAsync<CountryDto>(GetByIdprocedure, new { id = id });
                return result;
            }
        }

        public async Task<string> UpdateAsync(CountryDto entity)
        {
            string Updateprocedure = "USP_M_Country_Update";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryFirstOrDefaultAsync<ResponseM>(Updateprocedure, entity, commandType: CommandType.StoredProcedure);
                if (result != null)
                {
                    return JsonConvert.SerializeObject(result);
                }
                else
                {
                    return JsonConvert.SerializeObject(new { Status_Code = "500", Message = "No response from procedure." });
                }
            }
        }
        #endregion
    }
}
