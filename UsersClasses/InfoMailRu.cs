using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using WindowsFormsApp2.UsersClasses;

namespace WindowsFormsApp2.UsersClasses
{
    public class InfoMailRu : InfoEmail
    {
        public InfoMailRu(StringPair emailAdressTo, string subject, string body)
            : base(emailAdressTo, subject, body)
        {
            SmtpClientAdress = "smtp.mail.ru";
            EmailAdressFrom = new StringPair("67rabota07@mail.ru", "Ракитина Елизавета Игоревна");
            EmailPassword = "7yjuJFmCjr338AtQmbj6";
            Port = -1;
        }
    }
}

