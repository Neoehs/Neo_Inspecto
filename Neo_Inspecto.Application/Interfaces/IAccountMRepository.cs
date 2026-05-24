using Neo_Inspecto.Core.Entities;
using Neo_Inspecto.Core.Entities.Mail;
using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Application.Interfaces
{
    public interface IAccountMRepository : IRepository<RegisterDto>
    {
        public Task<LoginUserDto> User_Verification(string email);
        public Task<LoginResponseDto> Otp_Verification(string email, string Otp);
        public Task<string> User_Profile_Update(UserRegisterModel model);
        public Task<UserRegisterModel> User_Profile_GetbyId(int UserId);
        public Task<string> ForgotPassword(string email, string password);
        public Task<string> ChangePassword(string email, string password);
        public Task<MemberVerificationDto> UserMemberVerification(string email);
        public Task<string> User_FCMToken_Update(UserFCMTokenDto model);
        public Task<string> Exist_User_Notification_Sequence(string email, int Created_By);
        public Task<string> Non_Exist_User_Notification_Sequence(string email, int Created_By,string baseUrl);
        public Task<IReadOnlyList<UserTeamDto>> Users_Team_GetbyId(int Owner_Register_Id);

        #region [NOTIFICATION]
        public Task<Web_Bell_Notification> Get_Notification_Count(string Register_Id);
        public Task<IReadOnlyList<Web_Bell_Notification>> Get_Notification_Count_List(int Register_Id);
        public Task<string> Update_Read_Notification(Web_Bell_Notification entity);
        #endregion
    }
}
