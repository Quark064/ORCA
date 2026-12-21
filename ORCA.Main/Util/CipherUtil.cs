using Kzrnm.Convert.Base32768;
using System.IO.Compression;
using System.Security.Cryptography;

namespace ORCA.Main.Util;

public static class CipherUtil
{
    public static string Encrypt(ReadOnlySpan<byte> plainText, byte[] key)
    {
        using Aes aes = Aes.Create();

        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.Key = key;
        aes.GenerateIV();

        using var ms = new MemoryStream();
        ms.Write(aes.IV);

        using (var encryptor = aes.CreateEncryptor())
        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write, leaveOpen: true))
        using (var brotli = new BrotliStream(cs, CompressionLevel.Optimal))
        {
            brotli.Write(plainText);
        }

        return Base32768.Encode(ms.GetBuffer().AsSpan(0, (int)ms.Length));
    }

    public static byte[] Decrypt(string cipherText, byte[] key)
    {
        byte[] data = Base32768.Decode(cipherText);

        using Aes aes = Aes.Create();

        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.Key = key;
        aes.IV = data.AsSpan(0, 16).ToArray();

        using var decryptor = aes.CreateDecryptor();

        using var ms = new MemoryStream(data, 16, data.Length - 16);
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var brotli = new BrotliStream(cs, CompressionMode.Decompress);
        using var plainText = new MemoryStream();

        brotli.CopyTo(plainText);
        return plainText.ToArray();
    }
}
