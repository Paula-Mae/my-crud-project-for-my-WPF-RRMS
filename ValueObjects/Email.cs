using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RJCode.Domain.ValueObjects
{
    public class Email
    {
        public string Address { get; private set; }

        private Email() { }

        public Email(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Email cannot be empty");

            if (!IsValidEmail(address))
                throw new ArgumentException("Invalid email format");

            Address = address;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public override bool Equals(object obj)
        {
            if (obj is Email email)
                return Address == email.Address;
            return false;
        }

        public override int GetHashCode() => Address.GetHashCode();
    }
}
