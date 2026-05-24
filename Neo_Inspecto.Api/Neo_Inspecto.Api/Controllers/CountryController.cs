using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Neo_Inspecto.Api.Models;
using Neo_Inspecto.Application.Interfaces;
using Neo_Inspecto.Core.Entities;
using Neo_Inspecto.Logging;
using Newtonsoft.Json;

namespace Neo_Inspecto.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;

        #endregion

        #region ===[ Constructor ]=================================================================

        /// <summary>
        /// Initialize ContactController by injecting an object type of IUnitOfWork
        /// </summary>
        public CountryController(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        #endregion

        #region ===[ Public Methods ]==============================================================
        [HttpGet]
        public async Task<ApiResponse<List<CountryDto>>> GetAll()
        {
            var apiResponse = new ApiResponse<List<CountryDto>>();

            try
            {
                var data = await _unitOfWork.CountryMaster.GetAllAsync();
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
        public async Task<ApiResponse<CountryDto>> GetById(int id)
        {
            var apiResponse = new ApiResponse<CountryDto>();
            try
            {
                var data = await _unitOfWork.CountryMaster.GetByIdAsync(id);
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
        public async Task<ApiResponse<string>> Add(CountryDto entity)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.CountryMaster.AddAsync(entity);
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

        [HttpPut]
        public async Task<ApiResponse<string>> Update(CountryDto entity)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.CountryMaster.UpdateAsync(entity);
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

        [HttpDelete("{id}")]
        public async Task<ApiResponse<string>> Delete(int id)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.CountryMaster.DeleteAsync(id);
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
