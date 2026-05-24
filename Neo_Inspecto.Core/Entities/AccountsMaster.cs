using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Core.Entities
{
    public class RegisterDto : M_Common_Fields
    {
        public int? Register_Id { get; set; }
        public string? Full_Name { get; set; }
        public string? Email_Id { get; set; }
        public string? Password { get; set; }
        public string? is_SSO { get; set; }
    }

    public class LoginRequestDto
    {
        public string? Email_Id { get; set; }
        public string? Password { get; set; }
    }

    public class LoginUserDto
    {
        public int Register_Id { get; set; }

        public string? Full_Name { get; set; }

        public string? Email_Id { get; set; }

        public string? Password_Hash { get; set; }

        public bool Is_Active { get; set; }

        public bool Is_Locked { get; set; }
    }

    public class SingupOtpDto
    {
        public string? Email_Id { get; set; }
        public string? Email_OTP { get; set; }
    }

    public class LoginResponseDto
    {
        public string? Token { get; set; }
        public int Register_Id { get; set; }
        public string? Full_Name { get; set; }
        public string? Email_Id { get; set; }
    }

    public class UserRegisterModel
    {
        public int Register_Id { get; set; }

        public string? Full_Name { get; set; }

        public string? Email_Id { get; set; }

        public int Created_By { get; set; }

        public int? Country_Id { get; set; }

        public string? Phone_Number { get; set; }

        public int? Subscription_Plan_Id { get; set; }

        public int? Role_Id { get; set; }

        public int? Industry_Id { get; set; }

        public int? Standard_Id { get; set; }

        public string? Company_Logo { get; set; }
        public string? Company_Name { get; set; }
    }

    public class MemberVerificationDto
    {
        public int Register_Id { get; set; }

        public string? Full_Name { get; set; }

        public string? Email_Id { get; set; }

        public bool Is_Active { get; set; }
    }

    public class UserFCMTokenDto
    {
        public string? Email_Id { get; set; }

        public string? FCMToken { get; set; }
    }

    public class UserTeamDto
    {
        public int Team_Id { get; set; }

        public int Owner_Register_Id { get; set; }

        public int? Member_Register_Id { get; set; }

        public string? Member_Email { get; set; }

        public string? Member_Name { get; set; }

        public string? Member_Role { get; set; }

        public string? Invitation_Status { get; set; }

        public bool Is_Active { get; set; }

        public int? Created_By { get; set; }

        public DateTime Created_Date { get; set; }
    }
}
