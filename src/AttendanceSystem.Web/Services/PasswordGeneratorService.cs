using System.Security.Cryptography;

namespace AttendanceSystem.Web.Services;

public interface IPasswordGeneratorService
{
    string GenerateTemporaryPassword();
}

public class PasswordGeneratorService : IPasswordGeneratorService
{
    private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@#$%";

    public string GenerateTemporaryPassword()
    {
        Span<byte> bytes = stackalloc byte[12];
        RandomNumberGenerator.Fill(bytes);
        var chars = new char[12];
        for (var i = 0; i < bytes.Length; i++)
        {
            chars[i] = Chars[bytes[i] % Chars.Length];
        }
        return new string(chars);
    }
}
