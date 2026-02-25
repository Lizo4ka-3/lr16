using System;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using WindowsFormsApp2.UsersClasses;

namespace WindowsFormsApp2.UsersClasses
{
    public class StringPair
    {
        public StringPair(string emailAdress, string name)
        {
            EmailAdress = String.IsNullOrWhiteSpace(emailAdress) ?
            throw new Exception("Нельзя вставлять пробелы и пустое значение!") :
            emailAdress;

            Name = String.IsNullOrWhiteSpace(name) ?
            throw new Exception("Нельзя вставлять пробелы и пустое значение!") :
            name;
        }

        public string EmailAdress { get; set; }
        public string Name { get; set; }
    }

    public class InfoEmailSending
    {
        public InfoEmailSending(string smtpClientAdress,
        StringPair emailAdressFrom,
        string emailPassword,
        StringPair emailAdressTo,
        string subject,
        string body)
        {
            SmtpClientAdress = String.IsNullOrWhiteSpace(smtpClientAdress) ?
            throw new Exception("Нельзя вставлять пробелы и пустое значение!") :
            smtpClientAdress;

            EmailAdressFrom = emailAdressFrom ?? throw new ArgumentNullException(nameof(emailAdressFrom));

            EmailPassword = String.IsNullOrWhiteSpace(emailPassword) ?
            throw new Exception("Нельзя вставлять пробелы и пустое значение!") :
            emailPassword;

            EmailAdressTo = emailAdressTo ?? throw new ArgumentNullException(nameof(emailAdressTo));

            Subject = subject ?? throw new ArgumentNullException(nameof(subject));

            Body = body ?? throw new ArgumentNullException(nameof(body));
        }

        public string SmtpClientAdress { get; set; }
        public StringPair EmailAdressFrom { get; set; }
        public string EmailPassword { get; set; }
        public StringPair EmailAdressTo { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
    public abstract class InfoEmail
    {
            private string _smtpClientAdress;
            private StringPair _emailAdressFrom;
            private string _emailPassword;
            private StringPair _emailAdressTo;
            private string _subject;
            private string _body;
            private int _port;

            public string SmtpClientAdress
            {
                get { return _smtpClientAdress; }
                set
                {
                    _smtpClientAdress = String.IsNullOrWhiteSpace(value) ?
                        throw new ArgumentNullException(nameof(_smtpClientAdress)) :
                        value;
                }
            }

            public StringPair EmailAdressFrom
            {
                get { return _emailAdressFrom; }
                set
                {
                    _emailAdressFrom = value ??
                    throw new ArgumentNullException(nameof(_emailAdressFrom));
                }
            }

            public string EmailPassword
            {
                get { return _emailPassword; }
                set
                {
                    _emailPassword = String.IsNullOrWhiteSpace(value) ?
                        throw new ArgumentNullException(nameof(_emailPassword)) :
                        value;
                }
            }

            public StringPair EmailAdressTo
            {
                get { return _emailAdressTo; }
                set
                {
                    _emailAdressTo = value ??
                    throw new ArgumentNullException(nameof(_emailAdressTo));
                }
            }

            public string Subject
            {
                get { return _subject; }
                set
                {
                    _subject = String.IsNullOrWhiteSpace(value) ?
                        throw new ArgumentNullException(nameof(_subject)) :
                        value;
                }
            }

            public string Body
            {
                get { return _body; }
                set
                {
                    _body = String.IsNullOrWhiteSpace(value) ?
                        throw new ArgumentNullException(nameof(value)) :
                        value;
                }
            }

            public int Port
            {
                get { return _port; }
                set { _port = value; }
            }

            protected InfoEmail(StringPair emailAdressTo, string subject, string body)
            {
                EmailAdressTo = emailAdressTo;

                Subject = subject;

                Body = body;
            }
    }
}


