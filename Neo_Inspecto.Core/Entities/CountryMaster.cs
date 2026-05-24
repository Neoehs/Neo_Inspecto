using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Core.Entities
{
    public class CountryDto : M_Common_Fields
    {
        public int Country_Id { get; set; }
        public string? Country_Name { get; set; }
        public string? Country_Code { get; set; }
    }
}
