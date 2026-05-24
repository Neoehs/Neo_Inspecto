using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Neo_Inspecto.Application.Interfaces;
using Neo_Inspecto.Core.Entities;
using Neo_Inspecto.Core.Entities.Mail;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;

namespace Neo_Inspecto.Infrastructure.Repository
{
    public class AccountMRepository : IAccountMRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration configuration;
        private IHostingEnvironment Environment;
        #endregion

        #region ===[ Constructor ]=================================================================
        public AccountMRepository(IConfiguration configuration, IHostingEnvironment _environment)
        {
            this.configuration = configuration;
            Environment = _environment;
        }

        #endregion

        #region ===[ Public Methods]=============================================================
        public async Task<string> AddAsync(RegisterDto entity)
        {
            string Addprocedure = "USP_M_Register_Insert";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                string passwordHash = "";
                if (entity.is_SSO == "0")
                {
                    passwordHash = BCrypt.Net.BCrypt.HashPassword(entity.Password);
                }
                var parameters = new DynamicParameters();
                parameters.Add("@Full_Name", entity.Full_Name, DbType.String);
                parameters.Add("@Email_Id", entity.Email_Id, DbType.String);
                parameters.Add("@Password_Hash", passwordHash, DbType.String);
                parameters.Add("@Created_By", entity.Created_By, DbType.Int32);
                parameters.Add("@is_SSO", entity.is_SSO, DbType.String);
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
        public Task<string> UpdateAsync(RegisterDto entity)
        {
            throw new NotImplementedException();
        }
        public async Task<LoginUserDto> User_Verification(string email)
        {
            const string procedure = "USP_M_Register_Login";
            var parameters = new DynamicParameters();
            parameters.Add("@Email_Id", email);
            using IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection"));
            return await connection.QuerySingleOrDefaultAsync<LoginUserDto>(procedure, parameters, commandType: CommandType.StoredProcedure);
        }
        public async Task<LoginResponseDto> Otp_Verification(string email, string Otp)
        {
            const string procedure = "USP_M_SingupOtp_Verification";
            var parameters = new DynamicParameters();
            parameters.Add("@Email_Id", email);
            parameters.Add("@Email_OTP", Otp);
            using IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection"));
            return await connection.QuerySingleOrDefaultAsync<LoginResponseDto>(procedure, parameters, commandType: CommandType.StoredProcedure);
        }
        public async Task<string> User_Profile_Update(UserRegisterModel entity)
        {
            string Addprocedure = "USP_M_User_Profile_Update";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryFirstOrDefaultAsync<ResponseM>(Addprocedure, entity, commandType: CommandType.StoredProcedure);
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
        public async Task<UserRegisterModel> User_Profile_GetbyId(int UserId)
        {
            string GetByIdprocedure = "USP_M_User_Profile_Get_By_Id";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QuerySingleOrDefaultAsync<UserRegisterModel>(GetByIdprocedure, new { id = UserId });
                return result;
            }
        }
        public async Task<string> ForgotPassword(string email, string password)
        {
            string Addprocedure = "USP_M_ForgotPassword_Update";
            password = BCrypt.Net.BCrypt.HashPassword(password);
            var parameters = new DynamicParameters();
            parameters.Add("@Email_Id", email, DbType.String);
            parameters.Add("@Password", password, DbType.String);
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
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
        public async Task<string> ChangePassword(string email, string password)
        {
            string Addprocedure = "USP_M_ForgotPassword_Update";
            password = BCrypt.Net.BCrypt.HashPassword(password);
            var parameters = new DynamicParameters();
            parameters.Add("@Email_Id", email, DbType.String);
            parameters.Add("@Password", password, DbType.String);
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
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
        public async Task<MemberVerificationDto?> UserMemberVerification(string email)
        {
            const string procedure = "USP_M_Register_Exists";
            var parameters = new DynamicParameters();
            parameters.Add("@Email_Id", email);
            using IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection"));
            return await connection.QuerySingleOrDefaultAsync<MemberVerificationDto>(procedure, parameters, commandType: CommandType.StoredProcedure);
        }
        public async Task<string> User_FCMToken_Update(UserFCMTokenDto model)
        {
            string updateProcedure = "USP_M_User_FCMToken_Update";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryFirstOrDefaultAsync<ResponseM>(updateProcedure, model, commandType: CommandType.StoredProcedure);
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
        public async Task<string> Exist_User_Notification_Sequence(string email, int Created_By)
        {
            string addProcedure = "USP_M_Exist_User_Notification_Sequence_Insert";
            var parameters = new DynamicParameters();
            parameters.Add("@Email_Id", email);
            parameters.Add("@Created_By", Created_By);
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryFirstOrDefaultAsync<ResponseM>(addProcedure, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<string> Non_Exist_User_Notification_Sequence(string email, int Created_By, string baseUrl)
        {
            string addProcedure = "USP_M_Non_Exist_User_Notification_Sequence_Insert";
            var parameters = new DynamicParameters();
            parameters.Add("@Email_Id", email);
            parameters.Add("@Created_By", Created_By);
            parameters.Add("@BaseUrl", baseUrl);
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryFirstOrDefaultAsync<ResponseM>(addProcedure, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<IReadOnlyList<UserTeamDto>> Users_Team_GetbyId(int Owner_Register_Id)
        {
            string GetByIdprocedure = "USP_M_User_Team_Get_By_Id";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryAsync<UserTeamDto>(GetByIdprocedure, new { Owner_Register_Id = Owner_Register_Id });
                return result.ToList();
            }
        }

        #region [NOTIFICATION]
        public Task<Web_Bell_Notification> Get_Notification_Count(string Register_Id)
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<Web_Bell_Notification>> Get_Notification_Count_List(int Register_Id)
        {
            string procedure = "USP_M_Get_Notification_Count_List_by_Id";
            using (var connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Register_Id", Register_Id, DbType.String);
                return (await connection.QueryAsync<Web_Bell_Notification>(procedure, parameters, commandType: CommandType.StoredProcedure)).AsList();
            }
        }

        public async Task<string> Update_Read_Notification(Web_Bell_Notification entity)
        {
            string updateProcedure = "USP_M_Update_Read_Notification";
            var parameters = new DynamicParameters();
            parameters.Add("@ANS_Bell_Notification_ID", entity.ANS_Bell_Notification_ID, DbType.String);
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryFirstOrDefaultAsync<ResponseM>(updateProcedure, parameters, commandType: CommandType.StoredProcedure);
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

        #endregion
    }
}
