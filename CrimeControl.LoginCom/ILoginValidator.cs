using System.Runtime.InteropServices;

namespace CrimeControl.LoginCom {
    [ComVisible(true)]
    [Guid("A1B2C3D4-5678-90AB-CDEF-123456789ABC")]
    public interface ILoginValidator {
        bool ValidateCredentials(string login, string password);
    }
}