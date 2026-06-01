using System;
using System.Net.Http;
using System.Net.Mail;

namespace Philoflix.Services;

public static class EmailService
{
    public static string SendEmail(string inputEmail, string subject, string body)
    {

        string returnString = "";
        
        try
        {
            MailMessage email = new MailMessage();
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";

            // set up the Gmail server
            smtp.EnableSsl = true;
            smtp.Port = 587;
            smtp.Credentials = new System.Net.NetworkCredential("socialmediaapp585@gmail.com", "qwng cjlw wyyv ligy");
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtp.UseDefaultCredentials = false;
            smtp.EnableSsl = true;
            // draft the email
            MailAddress fromAddress = new MailAddress("socialmediaapp585@gmail.com");
            email.From = fromAddress;
            email.To.Add(inputEmail);
            email.Subject = subject;
            email.Body = body;
            email.IsBodyHtml = true;

            smtp.Send(email);

            returnString = "Success! Please check your e-mail.";
        }
        catch (Exception ex)
        {
            returnString = "Error: " + ex.ToString();
        }
        return returnString;
    }


}
