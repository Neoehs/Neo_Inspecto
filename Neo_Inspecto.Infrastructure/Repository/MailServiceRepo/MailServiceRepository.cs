using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Neo_Inspecto.Application.Interfaces.IMailServiceRepo;
using Neo_Inspecto.Core.Entities;
using Neo_Inspecto.Core.Entities.Mail;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;

namespace Neo_Inspecto.Infrastructure.Repository.MailServiceRepo
{
    public class MailServiceRepository : IMailServiceRepository
    {

        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration configuration;
        private readonly AppSettings _appSettings;

        #endregion

        #region ===[ Constructor ]=================================================================

        public MailServiceRepository(IConfiguration configuration, IOptions<AppSettings> appSettings)
        {
            this.configuration = configuration;
            _appSettings = appSettings.Value;
        }

        #endregion

        #region [SEND_MAIL]
        public async Task Send_Mail_Notification()
        {
            try
            {
                if (!_appSettings.Enable_Mail)
                {
                    Console.WriteLine("Mail sending is disabled");
                    return;
                }
                List<Mail_Notification> inc_list = [];
                inc_list = await GetNotificationList();
                if (inc_list.Count != 0)
                {
                    foreach (var item in inc_list)
                    {
                        if (item.Email_Ids != "" && item.Email_Id == "")
                        {
                            Mail_Model mail = new Mail_Model
                            {
                                Name = "",
                                Email = item.Email_Ids,
                                Location = "",
                                Subject = item.Subject,
                                Body = item.Body,
                                Description = item.Description,
                                MailPDF = item.Mail_Pdf_Bytes,
                            };
                            string result = await SendEmailAsync(mail);
                            if (result == "True")
                            {
                                string status = UpdateMailTable(item.Mail_Id!);
                            }
                        }
                        else if (item.Email_Ids != "" && item.Email_Id != "")
                        {
                            Mail_Model mail = new Mail_Model
                            {
                                Name = "",
                                Email = item.Email_Ids,
                                Location = "",
                                Subject = item.Subject,
                                Body = item.Body,
                                Description = item.Description,
                                CC_Email = item.Email_Id,
                            };
                            string result = await SendEmailAsync(mail);
                            if (result == "True")
                            {
                                string status = UpdateMailTable(item.Mail_Id!);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        private string UpdateMailTable(string id)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
                {
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", id);
                    var query = "[sp_HangFire_Email_Status_Update]";
                    var objUserList = SqlMapper.Query<ResponseM>(connection, query, param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    if (objUserList != null)
                    {
                        return objUserList.Message!;
                    }
                    else
                    {
                        return "Failed";
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private async Task<List<Mail_Notification>> GetNotificationList()
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
                {
                    string query = @"SELECT TOP 10 * 
                             FROM [tbl_W_HangFire_Email_Notification] 
                             WHERE Status = 0
                             AND Email_Ids IS NOT NULL
                             AND LTRIM(RTRIM(Email_Ids)) <> ''
                             AND Email_Ids <> 'NULL'";
                    List<Mail_Notification> obj = (await connection.QueryAsync<Mail_Notification>(sql: query)).ToList();
                    return obj;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private async Task<string> SendEmailAsync(Mail_Model mail)
        {
            try
            {
                var _email = "gobicsk35@gmail.com";
                var _epass = "hkzn hjhh evgz yani";
                var _dispName = mail.Subject!;

                MailMessage msg = new MailMessage();

                msg.To.Add(mail.Email!);
                msg.From = new MailAddress(_email, _dispName);
                msg.Subject = mail.Subject!;
                msg.Body = mail.Body!;
                msg.IsBodyHtml = true;
                if (mail.MailPDF != null)
                {
                    WebClient client = new WebClient();
                    byte[] fileBytes = mail.MailPDF;
                    MemoryStream ms = new MemoryStream(fileBytes);
                    Attachment att = new Attachment(ms, "Report.pdf", "application/pdf");
                    msg.Attachments.Add(att);
                }
                //msg.AlternateViews.Add(Mail_Body(mail.Body!));

                using (SmtpClient smtp = new SmtpClient())
                {
                    smtp.Host = "smtp.gmail.com";
                    smtp.Port = 587;
                    smtp.EnableSsl = true;
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(_email, _epass);
                    await smtp.SendMailAsync(msg);
                }
                return "True";
            }
            catch (Exception ex)
            {
                return "False";
                throw;
            }
        }

        #endregion

        #region [WEB_BELL_NOTIFICATION]
        //public async Task<ResponseM> UpdateWebBellReadStatus(Web_Bell_Notification entity)
        //{
        //    try
        //    {
        //        string procedure = "sp_W_Web_Bell_Read_Status_Update";
        //        using (var connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
        //        {
        //            var parameters = new
        //            {
        //                ANS_Notification_ID = entity.ANS_Bell_Notification_ID,
        //                Login_User_Id = entity.ANS_Login_User_Id,
        //            };
        //            return (await connection.QueryAsync<ResponseM>(procedure, parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false)).SingleOrDefault();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string Repo = "UpdateWebBellReadStatus";
        //        throw;
        //    }
        //}
        #endregion
    }
}
