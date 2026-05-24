using System;
using System.Collections.Generic;
using System.Text;

namespace Neo_Inspecto.Core.Entities.Mail
{
    public class Mail_Model
    {
        public string? Name { set; get; }
        public string? Email { set; get; }
        public List<string>? Emails { get; set; }
        public string? Location { set; get; }
        public DateTime? StartDate { set; get; }
        public DateTime? EndDate { set; get; }
        public string? Subject { set; get; }
        public string? Body { set; get; }
        public string? Description { set; get; }
        public string? CC_Email { set; get; }
        public byte[]? MailPDF { set; get; }
    }
}
