using System.Security.Cryptography;
using System.Text;

namespace RestaurantDbPractica.Data;

public static class HashHelper
{
    public static string HashPassword(string password)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.Unicode.GetBytes(password)));
    }
}
