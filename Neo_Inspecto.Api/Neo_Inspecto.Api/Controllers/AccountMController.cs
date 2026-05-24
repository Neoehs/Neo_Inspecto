using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Neo_Inspecto.Api.Extensions;
using Neo_Inspecto.Api.Models;
using Neo_Inspecto.Application.Interfaces;
using Neo_Inspecto.Core.Entities;
using Neo_Inspecto.Core.Entities.Mail;
using Neo_Inspecto.Logging;
using Newtonsoft.Json;

namespace Neo_Inspecto.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AccountMController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        //private readonly JwtExtension _jwtService;

        #endregion

        #region ===[ Constructor ]=================================================================

        /// <summary>
        /// Initialize ContactController by injecting an object type of IUnitOfWork
        /// </summary>
        public AccountMController(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        #endregion

        #region ===[ Public Methods]=============================================================

        [HttpPost]
        public async Task<ApiResponse<string>> LoginAsync(LoginRequestDto dto)
        {
            var response = new ApiResponse<string>();
            try
            {
                var user = await _unitOfWork.AccountM.User_Verification(dto.Email_Id!);

                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Invalid Email";
                    return response;
                }
                if (!user.Is_Active)
                {
                    response.Success = false;
                    response.Message = "Account not verified";
                    response.Status_Code = "400";
                    return response;
                }
                if (user.Is_Locked)
                {
                    response.Success = false;
                    response.Message = "Account locked";
                    response.Status_Code = "400";
                    return response;
                }
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password_Hash);
                if (!isPasswordValid)
                {
                    response.Success = false;
                    response.Message = "Invalid Password";
                    response.Status_Code = "400";
                    return response;
                }
                // JWT TOKEN GENERATION

                //Send OTP 
                RegisterDto registerDto = new RegisterDto
                {
                    Email_Id = dto.Email_Id
                };
                await UserRegister(registerDto);

                string token = "JWT_TOKEN";
                response.Success = true;
                response.Message = "User Verified";
                response.Result = token;
                response.Status_Code = "200";
                return response;
            }
            catch (SqlException ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                Logger.Instance.Error("SQL Exception:", ex);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                Logger.Instance.Error("Exception:", ex);
                return response;
            }
        }

        [HttpPost]
        public async Task<ApiResponse<string>> UserRegister(RegisterDto entity)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.AccountM.AddAsync(entity);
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
        public async Task<ApiResponse<LoginResponseDto>> OtpVerification(SingupOtpDto dto)
        {
            var response = new ApiResponse<LoginResponseDto>();
            try
            {
                var user = await _unitOfWork.AccountM.Otp_Verification(dto.Email_Id!, dto.Email_OTP!);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Invalid OTP";
                    response.Status_Code = "400";
                    return response;
                }
                string token = "";
                //_jwtService.GenerateToken(user);

                //------------------------------------------------
                // RESPONSE
                //------------------------------------------------

                response.Success = true;
                response.Message = "OTP Verified Successfully";
                response.Status_Code = "200";
                response.Result =
                    new LoginResponseDto
                    {
                        Token = token,
                        Register_Id = user.Register_Id,
                        Full_Name = user.Full_Name,
                        Email_Id = user.Email_Id
                    };

                return response;
            }
            catch (SqlException ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.Status_Code = "500";
                Logger.Instance.Error("SQL Exception:", ex);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.Status_Code = "500";
                Logger.Instance.Error("Exception:", ex);
                return response;
            }
        }

        [HttpGet("{id}")]
        public async Task<ApiResponse<UserRegisterModel>> UserGetById(int id)
        {
            var apiResponse = new ApiResponse<UserRegisterModel>();
            try
            {
                var data = await _unitOfWork.AccountM.User_Profile_GetbyId(id);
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
        public async Task<ApiResponse<string>> UserProfileUpdate(UserRegisterModel entity)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.AccountM.User_Profile_Update(entity);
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
        public async Task<ApiResponse<string>> UserVerification(LoginRequestDto dto)
        {
            var response = new ApiResponse<string>();
            try
            {
                var user = await _unitOfWork.AccountM.User_Verification(dto.Email_Id!);

                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Invalid Email";
                    return response;
                }
                if (!user.Is_Active)
                {
                    response.Success = false;
                    response.Message = "Account not verified";
                    response.Status_Code = "400";
                    return response;
                }
                if (user.Is_Locked)
                {
                    response.Success = false;
                    response.Message = "Account locked";
                    response.Status_Code = "400";
                    return response;
                }
                string token = "JWT_TOKEN";
                response.Success = true;
                response.Message = "User Verified";
                response.Result = token;
                response.Status_Code = "200";
                return response;
            }
            catch (SqlException ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                Logger.Instance.Error("SQL Exception:", ex);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                Logger.Instance.Error("Exception:", ex);
                return response;
            }
        }

        [HttpPost]
        public async Task<ApiResponse<string>> ForgotPassword(LoginRequestDto dto)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.AccountM.ForgotPassword(dto.Email_Id!, dto.Password!);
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
        public async Task<ApiResponse<string>> ChangePassword(LoginRequestDto dto)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.AccountM.ChangePassword(dto.Email_Id!, dto.Password!);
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
        public async Task<ApiResponse<string>> UserFCMTokenUpdate(UserFCMTokenDto entity)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.AccountM.User_FCMToken_Update(entity);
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
        public async Task<ApiResponse<string>> UserMemberVerification(UserRegisterModel dto)
        {
            var response = new ApiResponse<string>();

            try
            {
                var user = await _unitOfWork.AccountM.UserMemberVerification(dto.Email_Id!);
                if (user != null)
                {
                    var notification = await _unitOfWork.AccountM.Exist_User_Notification_Sequence(dto.Email_Id!, dto.Created_By);
                    response.Success = true;
                    response.Message = "User exists. Notification sent successfully.";
                    response.Status_Code = "200";
                    return response;
                }
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                var emailNotification = await _unitOfWork.AccountM.Non_Exist_User_Notification_Sequence(dto.Email_Id!, dto.Created_By, baseUrl);
                response.Success = true;
                response.Message = "User not registered. Invitation mail sent.";
                response.Status_Code = "200";
                return response;
            }
            catch (SqlException ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.Status_Code = "500";
                Logger.Instance.Error("SQL Exception:", ex);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.Status_Code = "500";
                Logger.Instance.Error("Exception:", ex);
                return response;
            }
        }

        [HttpGet("{Owner_Register_Id}")]
        public async Task<ApiResponse<List<UserTeamDto>>>  UsersTeamGetbyId(int Owner_Register_Id)
        {
            var apiResponse = new ApiResponse<List<UserTeamDto>>();
            try
            {
                var data = await _unitOfWork.AccountM.Users_Team_GetbyId(Owner_Register_Id);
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


        [HttpGet("{Register_Id}")]
        public async Task<ApiResponse<List<Web_Bell_Notification>>> UsersNotificationCountList(int Register_Id)
        {
            var apiResponse = new ApiResponse<List<Web_Bell_Notification>>();
            try
            {
                var data = await _unitOfWork.AccountM.Get_Notification_Count_List(Register_Id);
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

        [HttpPut]
        public async Task<ApiResponse<string>> UserReadNotificationUpdate(Web_Bell_Notification entity)
        {
            var apiResponse = new ApiResponse<string>();
            try
            {
                var data = await _unitOfWork.AccountM.Update_Read_Notification(entity);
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
