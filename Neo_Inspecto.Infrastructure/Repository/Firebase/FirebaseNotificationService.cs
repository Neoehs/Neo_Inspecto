using Dapper;
using FirebaseAdmin.Messaging;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Neo_Inspecto.Application.Interfaces.Firebase;
using Neo_Inspecto.Core.Entities;
using Neo_Inspecto.Core.Entities.Notification;
using System.Data;

namespace Neo_Inspecto.Infrastructure.Repository.Firebase
{
    public class FirebaseNotificationService : IFirebaseNotificationService
    {
        private readonly FirebaseMessaging _firebaseMessaging;
        private readonly IConfiguration configuration;

        public FirebaseNotificationService(FirebaseMessaging firebaseMessaging, IConfiguration configuration)
        {
            _firebaseMessaging = firebaseMessaging;
            this.configuration = configuration;
        }

        public async Task SendNotificationAsync()
        {
            try
            {
                List<MobileNotification> _list = new List<MobileNotification>();
                _list = await GetNotificationList();
                if (_list != null && _list.Count > 0)
                {
                    foreach (var item in _list)
                    {
                        try
                        {
                            var message = new Message
                            {
                                Token = item.ANS_UserMobile,
                                //Token = "ebdlkRs3TIGz-Cekz7CLhe:APA91bFnIogOCuUj4_HIuXiIBEpRh0AJW4T3C7l5Vd33Cp7IWCIYCSifzcBcNzLRXbUppbrKg0sKkLXYPeGhx9-prRc9m6txgLbsiGC5Ep_7LEktYa4VdHw\r\n ",
                                Notification = new Notification
                                {
                                    Title = item.ANS_Content_Title,
                                    Body = item.ANS_Content_Title_Description
                                },
                                Data = new Dictionary<string, string>
                                {
                                    {"ANS_Event_From", item.ANS_Event_From ==null?"0":item.ANS_Event_From},
                                    {"ANS_Appointment_Category", item.ANS_Appointment_Category ==null?"0":item.ANS_Appointment_Category},
                                    {"click_action", "FLUTTER_NOTIFICATION_CLICK" },
                                }
                            };

                            var result = await _firebaseMessaging.SendAsync(message);
                            if (result != null)
                            {
                                var r1 = await UpdateStatusAsync(item.ANS_Bell_Notification_ID!);
                            }
                        }
                        catch (Exception ex)
                        {
                            // ErrorLog.ErrorLogs(ex, "FirebaseNotificationService/SendNotificationAsync");
                            continue;
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorLogs(ex, "FirebaseNotificationService/SendNotificationAsync");
                throw;
            }
        }

        private async Task<List<MobileNotification>> GetNotificationList()
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
                {
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Action", "1");
                    var query = "[sp_Mobile_NOTIFICATION_GU]";
                    var objUserList = await SqlMapper.QueryAsync<MobileNotification>(connection, query, param, commandType: CommandType.StoredProcedure);

                    return objUserList.ToList();
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorLogs(ex, "FirebaseNotificationService/GetNotificationList");
                return new List<MobileNotification>();
            }
        }


        private async Task<string> UpdateStatusAsync(string id)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
                {
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@ANS_Notification_ID", id);
                    param.Add("@Action", "2");
                    var query = "[sp_Mobile_NOTIFICATION_GU]";
                    var objUserList = await SqlMapper.QueryAsync<ResponseM>(connection, query, param, commandType: CommandType.StoredProcedure);
                    var result = objUserList.SingleOrDefault();
                    return result?.Message ?? "Failed";
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.ErrorLogs(ex, "FirebaseNotificationService/UpdateStatusAsync");
                throw; // Rethrow the exception if needed
            }
        }
    }
}
