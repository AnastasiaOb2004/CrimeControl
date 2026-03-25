using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CrimeControl.LoginCom
{
    [ComVisible(true)]
    [Guid("D3B6E2A1-8C5F-4B2A-9F6A-123456789ABC")] 
    [ClassInterface(ClassInterfaceType.None)]
    public class LoginValidator : ILoginValidator {
        public bool ValidateCredentials(string login, string password) {
            if (string.IsNullOrWhiteSpace(login))
                return false;

            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (password.Length < 4)
                return false;

            return true;
        }
    }
}
