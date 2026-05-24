using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Core.Entities
{
    public class RoleMaster : M_Common_Fields
    {
        public int RoleM_Id { get; set; }
        public string? Role_Name { get; set; }
    }


    public class IndustryMaster : M_Common_Fields
    {
        public int IndustryM_Id { get; set; }
        public string? Industry_Name { get; set; }
    }

    public class StandardMaster : M_Common_Fields
    {
        public int StandardM_Id { get; set; }
        public string? Standard_Name { get; set; }
    }

    public class SubscriptionPlanModel 
    {
        public int Subscription_Plan_Id { get; set; }
        public string? Plan_Name { get; set; }
        public string? Plan_Code { get; set; }
        public string? Product_Type { get; set; }
        public int User_Limit { get; set; }
        public decimal Price { get; set; }
        public string? Duration_Type { get; set; }
        public int Duration_Days { get; set; }
        public string? Features { get; set; }
        public bool Is_AI_Enabled { get; set; }
        public bool Is_Customization_Allowed { get; set; }
    }
}
