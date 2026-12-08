using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Scrinalis.Domain.Helper
{
    public static class CryptoHelper
    {

        /// <summary>
        /// AES-GCM 加密Guid，返回base64字符串
        /// key固定32字节(AES256)
        /// </summary>
        public static string Encrypt(Guid guid, byte[] key)
        {
            if (key.Length != 32) throw new ArgumentException("key必须32字节(AES256)");
            var plain = guid.ToByteArray();
            var nonce = new byte[12]; // GCM标准nonce 12字节
            RandomNumberGenerator.Fill(nonce);

            var cipher = new byte[plain.Length];
            var tag = new byte[16];

            using var gcm = new AesGcm(key);
            gcm.Encrypt(nonce, plain, cipher, tag);

            // nonce(12) + cipher(16) + tag(16)
            var result = new byte[12 + 16 + 16];
            Buffer.BlockCopy(nonce, 0, result, 0, 12);
            Buffer.BlockCopy(cipher, 0, result, 12, 16);
            Buffer.BlockCopy(tag, 0, result, 28, 16);
            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// 解密base64，还原Guid；被篡改会抛异常
        /// </summary>
        public static Guid Decrypt(string base64Str, byte[] key)
        {
            if (key.Length != 32) throw new ArgumentException("key必须32字节(AES256)");
            var all = Convert.FromBase64String(base64Str);
            if (all.Length != 44) throw new CryptographicException("密文长度非法");

            var nonce = new byte[12];
            var cipher = new byte[16];
            var tag = new byte[16];

            Buffer.BlockCopy(all, 0, nonce, 0, 12);
            Buffer.BlockCopy(all, 12, cipher, 0, 16);
            Buffer.BlockCopy(all, 28, tag, 0, 16);

            var plain = new byte[16];
            using var gcm = new AesGcm(key);
            gcm.Decrypt(nonce, cipher, tag, plain);
            return new Guid(plain);
        }

        /// <summary>生成32字节安全密钥，只生成一次存配置</summary>
        public static byte[] GenerateAes256Key()
        {
            var k = new byte[32];
            RandomNumberGenerator.Fill(k);
            return k;
        }

    }
}
