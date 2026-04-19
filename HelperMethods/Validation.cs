using System.Net.Mail;

namespace Backend.HelperMethods;

public static class Validation
{

    public static bool Email(string email)
    {
        try
        {
            var mailAddress = new MailAddress(email);
            return mailAddress.Address == email;
        }
        catch
        {
            return false;
        };
    }

    public static bool PasswordLength(string password, int minLength)
    {
        return password.Length >= minLength;
    }
}