using Dapper;
using ImageMagick;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Neo_Inspecto.Application.Interfaces;
using Neo_Inspecto.Core.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Neo_Inspecto.Infrastructure.Repository
{
    public class MastersMRepository : IMastersMRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration configuration;
        private IHostingEnvironment Environment;
        #endregion

        #region ===[ Constructor ]=================================================================
        public MastersMRepository(IConfiguration configuration, IHostingEnvironment _environment)
        {
            this.configuration = configuration;
            Environment = _environment;
        }

        #endregion

        #region ===[ Public Methods]=============================================================
        public Task<string> AddAsync(RoleMaster entity)
        {
            throw new NotImplementedException();
        }

        public async Task<string> Add_IndustryMaster(IndustryMaster entity)
        {
            string Addprocedure = "USP_M_Industry_Insert";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@IndustryM_Name", entity.Industry_Name, DbType.String);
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

        public async Task<string> Add_RoleMaster(RoleMaster entity)
        {
            string Addprocedure = "USP_M_Role_Insert";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@RoleM_Name", entity.Role_Name, DbType.String);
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

        public async Task<string> Add_StandardMaster(StandardMaster entity)
        {
            string Addprocedure = "USP_M_Standard_Insert";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@StandardM_Name", entity.Standard_Name, DbType.String);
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

        public Task<string> DeleteAsync(long id)
        {
            throw new NotImplementedException();
        }   

        public List<string> Fileupload(List<IFormFile> file, string Module_Name)
        {
            try
            {
                string uploadFolder = Path.Combine(Environment.ContentRootPath, "FileUpload", Module_Name);
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                List<string> uploadedFiles = new List<string>();

                if (file.Count <= 5)
                {
                    foreach (IFormFile postedFile in file)
                    {
                        string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".heic", ".heif", ".mp4", ".avi", ".pdf", ".doc", ".docx", ".xls", ".xlsx" };

                        string extension = Path.GetExtension(postedFile.FileName).ToLower();

                        if (allowedExtensions.Contains(extension))
                        {
                            if (postedFile.Length <= 52428800) // 50 MB
                            {
                                string newFileName = Guid.NewGuid().ToString();

                                if (extension == ".heic" || extension == ".heif")
                                {
                                    //Convert HEIC/HEIF → JPG
                                    string convertedPath = Path.Combine(uploadFolder, $"{newFileName}.jpg");
                                    using (var stream = new MemoryStream())
                                    {
                                        postedFile.CopyTo(stream);
                                        stream.Position = 0;

                                        using (var image = new MagickImage(stream))
                                        {
                                            image.Format = MagickFormat.Jpeg;
                                            image.Write(convertedPath);
                                        }
                                    }

                                    string baseUrl = configuration.GetConnectionString("Files");
                                    string relativePath = $"{newFileName}.jpg";
                                    string fullUrl = $"{baseUrl.TrimEnd('/')}/{Module_Name}/{relativePath}";
                                    uploadedFiles.Add(fullUrl);
                                }
                                else
                                {
                                    //Normal file upload
                                    string filePath = Path.Combine(uploadFolder, $"{newFileName}{extension}");
                                    using (var stream = new FileStream(filePath, FileMode.Create))
                                    {
                                        postedFile.CopyTo(stream);
                                    }

                                    string baseUrl = configuration.GetConnectionString("Files");
                                    string relativePath = $"{newFileName}{extension}";
                                    string fullUrl = $"{baseUrl.TrimEnd('/')}/{Module_Name}/{relativePath}";
                                    uploadedFiles.Add(fullUrl);
                                }
                            }
                            else
                            {
                                uploadedFiles.Add("File too large");
                            }
                        }
                        else
                        {
                            uploadedFiles.Add("Invalid Format");
                        }
                    }
                }
                else
                {
                    uploadedFiles.Add("Maximum Allowed 5 Files");
                }

                return uploadedFiles;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public Task<IReadOnlyList<RoleMaster>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<IndustryMaster>> GetAllIndustryMaster()
        {
            string GetAllprocedure = "USP_M_Industry_Get_All";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryAsync<IndustryMaster>(GetAllprocedure);
                return result.ToList();
            }
        }

        public async Task<IReadOnlyList<RoleMaster>> GetAllRoleMaster()
        {
            string GetAllprocedure = "USP_M_Role_Get_All";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryAsync<RoleMaster>(GetAllprocedure);
                return result.ToList();
            }
        }

        public async Task<IReadOnlyList<StandardMaster>> GetAllStandardMaster()
        {
            string GetAllprocedure = "USP_M_Standard_Get_All";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryAsync<StandardMaster>(GetAllprocedure);
                return result.ToList();
            }
        }

        public async Task<IReadOnlyList<SubscriptionPlanModel>> GetAllSubscriptionPlanMaster()
        {
            string GetAllprocedure = "USP_M_SubscriptionPlan_Get_All";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QueryAsync<SubscriptionPlanModel>(GetAllprocedure);
                return result.ToList();
            }
        }

        public Task<RoleMaster> GetByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<SubscriptionPlanModel> GetByIdSubscriptionPlanMaster(int id)
        {
            string GetByIdprocedure = "USP_M_SubscriptionPlan_Get_By_Id";
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                var result = await connection.QuerySingleOrDefaultAsync<SubscriptionPlanModel>(GetByIdprocedure, new { id = id });
                return result;
            }
        }


        public Task<string> UpdateAsync(RoleMaster entity)
        {
            throw new NotImplementedException();
        }

        public async Task<string> Update_IndustryMaster(IndustryMaster entity)
        {
            string Updateprocedure = "USP_M_Industry_Update";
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

        public async Task<string> Update_RoleMaster(RoleMaster entity)
        {
            string Updateprocedure = "USP_M_Role_Update";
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

        public async Task<string> Update_StandardMaster(StandardMaster entity)
        {
            string Updateprocedure = "USP_M_Standard_Update";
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
