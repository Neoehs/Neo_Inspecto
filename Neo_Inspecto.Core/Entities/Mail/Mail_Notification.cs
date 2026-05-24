using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Core.Entities.Mail
{
    public class Mail_Notification
    {
        public string? Mail_Id { get; set; }
        public string? Subject { get; set; }
        public string? Email_Id { get; set; }
        public string? Body { get; set; }
        public string? Attachment { get; set; }
        public string? Status { get; set; }
        public string? CreatedDate { get; set; }
        public string? Email_Ids { get; set; }
        public string? Remarks { get; set; }
        public string? Description { get; set; }
        public byte[]? Mail_Pdf_Bytes { get; set; }
    }

    public class Web_Bell_Notification
    {
        public long ANS_Bell_Notification_ID { get; set; }        // bigint
        public string? ANS_UserMobile { get; set; }               // nvarchar
        public string? ANS_SendFlag { get; set; }                 // nvarchar
        public DateTime ANS_CreatedDateTime { get; set; }         // datetime
        public string? ANS_Content_Title { get; set; }            // nvarchar
        public string? ANS_Content_Title_Description { get; set; }// nvarchar
        public string? ANS_Content_For { get; set; }              // nvarchar
        public string? ANS_Event_From { get; set; }               // nvarchar
        public int ANS_Read_Status { get; set; }                  // int
        public int ANS_Login_User_Id { get; set; }                // int
        public string? ANS_Hyper_Link { get; set; }               // nvarchar
        public string? Notification_Date { get; set; }
        public string? Notification_Count { get; set; }
    }

    public class AppSettings
    {
        public bool Enable_Mail { get; set; }
    }
}
