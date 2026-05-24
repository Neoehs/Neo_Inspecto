using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Core.Entities
{
    public class M_Common_Fields
    {
        public string? Action { get; set; }
        public string? Unique_Id { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public string? IsActive { get; set; }
        public string? Created_Date { get; set; }
        public string? Updated_Date { get; set; }
        public string? Created_By { get; set; }
        public string? Updated_By { get; set; }
        public string? Remarks { get; set; }
        public string? Role_Id { get; set; }
        public string? Module_Name { get; set; }
        public string? Hyper_Link { get; set; }
        public string? Schedule_Type_Id { get; set; }
        public byte[]? Mail_Remarks { get; set; }
    }
}
