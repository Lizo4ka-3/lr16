using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp2.UsersClasses;

namespace WindowsFormsApp2.UsersClasses
{
    public class InfoGMail : InfoEmail
    {
        public InfoGMail(StringPair emailAdressTo, string subject, string body)
            : base(emailAdressTo, subject, body)
        {
            SmtpClientAdress = "smtp.gmail.com";
            EmailAdressFrom = new StringPair("rakitina.liza2306@gmail.com", "Ракитина Елизавета Игоревна");
            EmailPassword = "ebia etug vamv tuwl";
            Port = 587;
        }
    } 
}
