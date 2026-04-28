using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class AESHelper
{
    // Ключ должен быть 32 символа (256 бит), IV — 16 символов (128 бит)
    private static readonly string PrivateKey = "vA1!G4t0gi&4qfeuz3P8K4$/2Zt_6S;*"; 
    private static readonly string PrivateIV = "j$R@n;V2A:b!:G#7";

    public static byte[] Encrypt(string plainText)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(PrivateKey);
            aes.IV = Encoding.UTF8.GetBytes(PrivateIV);

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(plainText);
                    }
                    return ms.ToArray();
                }
            }
        }
    }

    public static string Decrypt(byte[] cipherText)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(PrivateKey);
            aes.IV = Encoding.UTF8.GetBytes(PrivateIV);

            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

            using (MemoryStream ms = new MemoryStream(cipherText))
            {
                using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader sr = new StreamReader(cs))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
        }
    }
}