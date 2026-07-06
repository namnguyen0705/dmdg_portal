using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;

namespace Common
{
    public class SendMail
    {
        public static bool Sendmail(string tomail, string subject, string body)
        {
            try
            {
                using (var smtpclient = new SmtpClient())
                {
                    smtpclient.EnableSsl = true;
                    smtpclient.Host = ConfigHelper.GetByKey("SmtpHost");
                    smtpclient.Port = int.Parse(ConfigHelper.GetByKey("SmtpPort"));
                    smtpclient.UseDefaultCredentials = false;
                    smtpclient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    var pass = ConfigHelper.GetByKey("PassWordMail");
                    smtpclient.Credentials = new NetworkCredential(ConfigHelper.GetByKey("Mail"), pass);
                    var msg = new MailMessage
                    {
                        IsBodyHtml = true,
                        BodyEncoding = Encoding.UTF8,
                        From = new MailAddress(ConfigHelper.GetByKey("Mail")),
                        Subject = subject,
                        Body = body,
                        Priority = MailPriority.Normal,
                    };
                    msg.To.Add(tomail);
                    smtpclient.Send(msg);
                }
                    return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }
    }
}