using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Neo_Inspecto.Api.Models;
using Neo_Inspecto.Application.Interfaces;
using Neo_Inspecto.Core.Entities;
using Neo_Inspecto.Logging;
using Newtonsoft.Json;

namespace Neo_Inspecto.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MastersMController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;

        #endregion

        #region ===[ Constructor ]=================================================================

        /// <summary>
        /// Initialize ContactController by injecting an object type of IUnitOfWork
        /// </summary>
        public MastersMController(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        #endregion

        #region ===[ Public Methods ]==============================================================

        #region [FileUpload]
        [RequestSizeLimit(2147483648)]
        [HttpPost]
        public IActionResult FileUpload(List<IFormFile> formFiles, string Module_Name)
        {
            var data = _unitOfWork.MastersMaster.Fileupload(formFiles, Module_Name);
            return Ok(data);
        }
        #endregion


        [HttpGet]
        public async Task<ApiResponse<List<RoleMaster>>> Role_GetAll()
        {
            var apiResponse = new ApiResponse<List<RoleMaster>>();

            try
            {
                var data = await _unitOfWork.MastersMaster.GetAllRoleMaster();
                apiResponse.Success = true;
                apiResponse.Result = data.ToList();
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("SQL Exception:", ex);
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("Exception:", ex);
            }

            return apiResponse;
        }

        [HttpGet]
        public async Task<ApiResponse<List<IndustryMaster>>> Industry_GetAll()
        {
            var apiResponse = new ApiResponse<List<IndustryMaster>>();

            try
            {
                var data = await _unitOfWork.MastersMaster.GetAllIndustryMaster();
                apiResponse.Success = true;
                apiResponse.Result = data.ToList();
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("SQL Exception:", ex);
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("Exception:", ex);
            }

            return apiResponse;
        }

        [HttpGet]
        public async Task<ApiResponse<List<StandardMaster>>> Standard_GetAll()
        {
            var apiResponse = new ApiResponse<List<StandardMaster>>();

            try
            {
                var data = await _unitOfWork.MastersMaster.GetAllStandardMaster();
                apiResponse.Success = true;
                apiResponse.Result = data.ToList();
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("SQL Exception:", ex);
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("Exception:", ex);
            }

            return apiResponse;
        }

        [HttpGet]
        public async Task<ApiResponse<List<SubscriptionPlanModel>>> SubscriptionPlan_GetAll()
        {
            var apiResponse = new ApiResponse<List<SubscriptionPlanModel>>();

            try
            {
                var data = await _unitOfWork.MastersMaster.GetAllSubscriptionPlanMaster();
                apiResponse.Success = true;
                apiResponse.Result = data.ToList();
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("SQL Exception:", ex);
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("Exception:", ex);
            }

            return apiResponse;
        }

        [HttpGet("{id}")]
        public async Task<ApiResponse<SubscriptionPlanModel>> SubscriptionPlan_GetbyId(int id)
        {
            var apiResponse = new ApiResponse<SubscriptionPlanModel>();
            try
            {
                var data = await _unitOfWork.MastersMaster.GetByIdSubscriptionPlanMaster(id);
                apiResponse.Success = true;
                apiResponse.Result = data;
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("SQL Exception:", ex);
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("Exception:", ex);
            }

            return apiResponse;
        }

        [HttpPost]
        public async Task<ApiResponse<string>> AddRoleM(RoleMaster entity)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.MastersMaster.Add_RoleMaster(entity);
                var companyResponse = JsonConvert.DeserializeObject<ResponseM>(data);
                apiResponse.Status_Code = companyResponse?.Status_Code;
                apiResponse.Message = companyResponse?.Message;
                apiResponse.Success = true;
                apiResponse.Result = data;
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("SQL Exception:", ex);
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("Exception:", ex);
            }
            return apiResponse;
        }

        [HttpPost]
        public async Task<ApiResponse<string>> AddIndustryeM(IndustryMaster entity)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.MastersMaster.Add_IndustryMaster(entity);
                var companyResponse = JsonConvert.DeserializeObject<ResponseM>(data);
                apiResponse.Status_Code = companyResponse?.Status_Code;
                apiResponse.Message = companyResponse?.Message;
                apiResponse.Success = true;
                apiResponse.Result = data;
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("SQL Exception:", ex);
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("Exception:", ex);
            }
            return apiResponse;
        }

        [HttpPost]
        public async Task<ApiResponse<string>> AddStandardM(StandardMaster entity)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.MastersMaster.Add_StandardMaster(entity);
                var companyResponse = JsonConvert.DeserializeObject<ResponseM>(data);
                apiResponse.Status_Code = companyResponse?.Status_Code;
                apiResponse.Message = companyResponse?.Message;
                apiResponse.Success = true;
                apiResponse.Result = data;
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("SQL Exception:", ex);
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
                Logger.Instance.Error("Exception:", ex);
            }
            return apiResponse;
        }
        #endregion
    }
}
