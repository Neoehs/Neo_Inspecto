using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using System.ComponentModel;
using System.Data;

namespace Neo_Inspecto.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]

    public class ExcelUploadController : ControllerBase
    {
        private readonly IConfiguration configuration;

        public ExcelUploadController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        [HttpPost("UploadRegisterExcel")]
        public async Task<IActionResult> UploadRegisterExcel(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("File not selected");

                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                List<string> duplicateEmails = new List<string>();
                List<object> duplicateUsers = new List<object>();

                DataTable dt = new DataTable();

                dt.Columns.Add("Full_Name", typeof(string));
                dt.Columns.Add("Email_Id", typeof(string));
                dt.Columns.Add("Password_Hash", typeof(string));
                dt.Columns.Add("Is_Active", typeof(bool));
                dt.Columns.Add("Last_Login_Date", typeof(DateTime));
                dt.Columns.Add("Refresh_Token", typeof(string));
                dt.Columns.Add("Refresh_Token_Expiry", typeof(DateTime));
                dt.Columns.Add("Failed_Login_Attempts", typeof(int));
                dt.Columns.Add("Is_Locked", typeof(bool));
                dt.Columns.Add("Created_By", typeof(int));
                dt.Columns.Add("Created_Date", typeof(DateTime));
                dt.Columns.Add("Updated_By", typeof(int));
                dt.Columns.Add("Updated_Date", typeof(DateTime));
                dt.Columns.Add("Unique_Id", typeof(string));
                dt.Columns.Add("Email_OTP", typeof(string));
                dt.Columns.Add("OTP_Expiry", typeof(DateTime));
                dt.Columns.Add("Country", typeof(int));
                dt.Columns.Add("Phone_Number", typeof(string));
                dt.Columns.Add("is_SSO", typeof(bool));
                dt.Columns.Add("Subscription_Plan_Id", typeof(int));
                dt.Columns.Add("Role_Id", typeof(int));
                dt.Columns.Add("Industry_Id", typeof(int));
                dt.Columns.Add("Standard_Id", typeof(int));
                dt.Columns.Add("Company_Logo", typeof(string));
                dt.Columns.Add("Company_Name", typeof(string));

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);

                    using (var package = new ExcelPackage(stream))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                        int rowCount = worksheet.Dimension.Rows;

                        

                        for (int row = 2; row <= rowCount; row++)
                        {
                            string email = worksheet.Cells[row, 2].Text.Trim();

                            if (await EmailExists(email))
                            {
                                duplicateUsers.Add(new
                                {
                                    Full_Name = worksheet.Cells[row, 1].Text,
                                    Email_Id = email
                                });
                                continue;
                            }

                            dt.Rows.Add(
                                  GetStringValue(worksheet.Cells[row, 1].Text), // Full_Name
                                  email,
                                  BCrypt.Net.BCrypt.HashPassword("Test@123"),
                                  GetBoolValue(worksheet.Cells[row, 4].Text),   // Is_Active
                                  GetDateValue(worksheet.Cells[row, 5].Text),   // Last_Login_Date
                                  GetStringValue(worksheet.Cells[row, 6].Text), // Refresh_Token
                                  GetDateValue(worksheet.Cells[row, 7].Text),   // Refresh_Token_Expiry
                                  GetIntValue(worksheet.Cells[row, 8].Text),    // Failed_Login_Attempts
                                  GetBoolValue(worksheet.Cells[row, 9].Text),   // Is_Locked
                                  GetIntValue(worksheet.Cells[row, 10].Text),   // Created_By
                                  GetDateValue(worksheet.Cells[row, 11].Value),  // Created_Date
                                  GetIntValue(worksheet.Cells[row, 12].Text),   // Updated_By
                                  GetDateValue(worksheet.Cells[row, 13].Text),  // Updated_Date
                                  GetStringValue(worksheet.Cells[row, 14].Text),// Unique_Id
                                  GetStringValue(worksheet.Cells[row, 15].Text),// Email_OTP
                                  GetDateValue(worksheet.Cells[row, 16].Text),  // OTP_Expiry
                                  GetIntValue(worksheet.Cells[row, 17].Text),   // Country
                                  GetStringValue(worksheet.Cells[row, 18].Text),// Phone_Number
                                  GetBoolValue(worksheet.Cells[row, 19].Text),  // is_SSO
                                  GetIntValue(worksheet.Cells[row, 20].Text),   // Subscription_Plan_Id
                                  GetIntValue(worksheet.Cells[row, 21].Text),   // Role_Id
                                  GetIntValue(worksheet.Cells[row, 22].Text),   // Industry_Id
                                  GetIntValue(worksheet.Cells[row, 23].Text),   // Standard_Id
                                  GetStringValue(worksheet.Cells[row, 24].Text), // Company_Logo
                                  GetStringValue(worksheet.Cells[row, 25].Text)  // Company_Name
                            );
                        }
                    }
                }

                using (SqlConnection con =
                       new SqlConnection(configuration.GetConnectionString("DBConnection")))
                {
                    await con.OpenAsync();

                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(con))
                    {
                        bulkCopy.DestinationTableName = "tbl_M_Register";

                        foreach (DataColumn column in dt.Columns)
                        {
                            bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                        }

                        await bulkCopy.WriteToServerAsync(dt);
                    }
                }

                return Ok(new
                {
                    success = true,
                    message = "Excel upload completed",
                    duplicateUsers = duplicateUsers
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        private object GetStringValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return DBNull.Value;

            if (value.Trim().ToUpper() == "NULL")
                return DBNull.Value;

            return value.Trim();
        }

        private object GetDateValue(object value)
        {
            if (value == null)
                return DateTime.Now;

            string dateString = value.ToString()?.Trim();

            if (string.IsNullOrWhiteSpace(dateString))
                return DateTime.Now;

            if (dateString.ToUpper() == "NULL")
                return DateTime.Now;

            string[] formats =
            {
                   "dd-MM-yyyy HH:mm",
                   "dd-MM-yyyy HH:mm:ss",
                   "yyyy-MM-dd HH:mm:ss",
                   "yyyy-MM-dd HH:mm:ss.fff"
               };

            if (DateTime.TryParseExact(
                dateString,
                formats,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime result))
            {
                return result;
            }

            return DateTime.Now;
        }

        private object GetBoolValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            if (value.Trim().ToUpper() == "NULL")
                return false;

            return value.Trim() == "1";
        }

        private object GetIntValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;

            if (value.Trim().ToUpper() == "NULL")
                return 0;

            if (int.TryParse(value, out int result))
                return result;

            return 0;
        }

        private async Task<bool> EmailExists(string email)
        {
            using (SqlConnection con =
                   new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                await con.OpenAsync();

                string query = "SELECT COUNT(1) FROM tbl_M_Register WHERE Email_Id = @Email";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    int count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

                    return count > 0;
                }
            }
        }
    }
}
