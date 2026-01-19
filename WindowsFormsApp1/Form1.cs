using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        // Diffie-hellman, S-DES

        private byte[] sharedKey;

        private static readonly int[] IP = { 1, 5, 2, 0, 3, 7, 4, 6 };
        private static readonly int[] FP = { 3, 0, 2, 4, 6, 1, 7, 5 };
        private static readonly int[] EP = { 3, 0, 1, 2, 1, 2, 3, 0 };
        private static readonly int[,] S0 = {
            { 1, 0, 3, 2 },
            { 3, 2, 1, 0 },
            { 0, 2, 1, 3 },
            { 3, 1, 3, 2 }
        };
        private static readonly int[,] S1 = {
            { 0, 1, 2, 3 },
            { 2, 0, 1, 3 },
            { 3, 0, 1, 0 },
            { 2, 1, 0, 3 }
        };
        private static readonly int[] P4 = { 1, 3, 2, 0 };

        // ...........................................................................

        // AES
        private string encryptionKey;

        // ...........................................................................

        // RSA

        UnicodeEncoding ByteConverter = new UnicodeEncoding();
        RSACryptoServiceProvider Rsa = new RSACryptoServiceProvider(); 
        byte[] encryptedtext;

        // ...........................................................................

        public Form1()
        {
            InitializeComponent();
            // AES
            GenerateEncryptionKey();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Diffie-hellman, S-DES

            // Perform the Diffie-Hellman key exchange protocol
            using (var dh = new ECDiffieHellmanCng())
            {
                dh.KeyDerivationFunction = ECDiffieHellmanKeyDerivationFunction.Hash;
                dh.HashAlgorithm = CngAlgorithm.Sha256;

                // Generate your private key
                byte[] privateKey = dh.Key.Export(CngKeyBlobFormat.EccPrivateBlob);

                // Share your public key with the other party
                byte[] publicKey = dh.PublicKey.ToByteArray();

                // Use your public key as the other party's public key (self-loop)
                byte[] otherPartyPublicKey = publicKey;

                // Derive the shared secret key
                sharedKey = dh.DeriveKeyMaterial(CngKey.Import(otherPartyPublicKey, CngKeyBlobFormat.EccPublicBlob));

                // The sharedKey is now ready for encryption and decryption
            }

            // ...........................................................................
        }

        //Diffie-hellman, S-DES

        private void DH_btnEncrypt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaintext.Text))
            {
                MessageBox.Show("Please enter the plaintext to encrypt.");
                return;
            }

            string plaintext = txtPlaintext.Text;

            string encryptedtext = EncryptText(plaintext, sharedKey);

            DH_txtEncrypted.Text = encryptedtext;
        }

        private void DH_btnDecrypt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DH_txtEncrypted.Text))
            {
                MessageBox.Show("Please enter the ciphertext to decrypt.");
                return;
            }

            string encryptedtext = DH_txtEncrypted.Text;

            string decryptedText = DecryptText(encryptedtext, sharedKey);

            DH_txtDecrypted.Text = decryptedText;
        }

        private string EncryptText(string plainText, byte[] key)
        {
            byte[] plaintextBytes = Encoding.ASCII.GetBytes(plainText);
            byte[] encryptedBytes = new byte[plaintextBytes.Length];

            for (int i = 0; i < plaintextBytes.Length; i++)
            {
                byte encryptedByte = EncryptByte(plaintextBytes[i], key);
                encryptedBytes[i] = encryptedByte;
            }

            return Convert.ToBase64String(encryptedBytes);
        }

        private string DecryptText(string ciphertext, byte[] key)
        {
            byte[] encryptedBytes = Convert.FromBase64String(ciphertext);
            byte[] decryptedBytes = new byte[encryptedBytes.Length];

            for (int i = 0; i < encryptedBytes.Length; i++)
            {
                byte decryptedByte = DecryptByte(encryptedBytes[i], key);
                decryptedBytes[i] = decryptedByte;
            }

            return Encoding.ASCII.GetString(decryptedBytes);
        }

        private byte EncryptByte(byte plaintextByte, byte[] key)
        {
            byte[] subkeys = GenerateSubkeys(key);

            byte initialPermutation = Permute(plaintextByte, IP);

            byte fkResult = ApplyFk(initialPermutation, subkeys[0]);
            byte middleStep = ((byte)(fkResult << 4 | fkResult >> 4));

            byte swResult = ApplySw(middleStep);

            byte encryptedByte = Permute(swResult, FP);

            return encryptedByte;
        }

        private byte DecryptByte(byte encryptedByte, byte[] key)
        {
            byte[] subkeys = GenerateSubkeys(key);

            byte initialPermutation = Permute(encryptedByte, IP);

            byte fkResult = ApplyFk(initialPermutation, subkeys[1]);

            byte middleStep = ((byte)(fkResult << 4 | fkResult >> 4));

            byte swResult = ApplySw(middleStep);

            byte decryptedByte = Permute(swResult, FP);

            return decryptedByte;
        }

        private byte ApplyFk(byte value, byte subkey)
        {
            byte expandedValue = Permute(value, EP);

            byte xorResult = ((byte)(expandedValue ^ subkey));

            byte left4bits = (byte)(xorResult >> 4);
            byte right4bits = (byte)(xorResult & 0x0F);

            byte s0Result = (byte)S0[left4bits >> 2, left4bits & 0x03];
            byte s1Result = (byte)S1[right4bits >> 2, right4bits & 0x03];

            byte mergedResult = (byte)(s0Result << 2 | s1Result);

            byte p4Result = Permute(mergedResult, P4);

            byte fkResult = ((byte)(value ^ p4Result));

            return fkResult;
        }

        private byte ApplySw(byte value)
        {
            byte leftHalf = (byte)(value >> 4);
            byte rightHalf = (byte)(value & 0x0F);

            byte swResult = (byte)(rightHalf << 4 | leftHalf);

            return swResult;
        }

        private byte[] GenerateSubkeys(byte[] key)
        {
            byte[] subkeys = new byte[2];

            byte p10Result = Permute(key[0], new int[] { 2, 4, 1, 6, 3, 9, 0, 8, 7, 5 });
            byte p8Result = Permute(p10Result, new int[] { 5, 2, 6, 3, 7, 4, 9, 8 });

            subkeys[0] = p8Result;

            byte leftShiftedKey = (byte)((key[0] << 1) | (key[1] >> 3));
            byte p10Result2 = Permute(leftShiftedKey, new int[] { 2, 4, 1, 6, 3, 9, 0, 8, 7, 5 });
            byte p8Result2 = Permute(p10Result2, new int[] { 5, 2, 6, 3, 7, 4, 9, 8 });

            subkeys[1] = p8Result2;

            return subkeys;
        }

        private byte Permute(byte value, int[] permutation)
        {
            byte result = 0;

            for (int i = 0; i < permutation.Length; i++)
            {
                int bitPosition = permutation[i];
                byte bitValue = (byte)((value >> (7 - bitPosition)) & 0x01);
                result |= (byte)(bitValue << (permutation.Length - 1 - i));
            }

            return result;
        }

        // ...........................................................................

        // AES

        private void AES_btnEncrypt_Click(object sender, EventArgs e)
        {
            string plaintext = txtPlaintext.Text;

            string encryptedText = EncryptAES(plaintext, encryptionKey);
            AES_txtEncrypted.Text = encryptedText;
        }

        private void AES_btnDecrypt_Click(object sender, EventArgs e)
        {
            string encryptedText = AES_txtEncrypted.Text;

            string decryptedText = DecryptAES(encryptedText, encryptionKey);
            AES_txtDecrypted.Text = decryptedText;
        }

        private void GenerateEncryptionKey()
        {
            byte[] keyBytes = new byte[32]; // 256 bits
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(keyBytes);
            }

            encryptionKey = Convert.ToBase64String(keyBytes);
        }

        private string EncryptAES(string plaintext, string key)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Convert.FromBase64String(key);
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                byte[] encryptedBytes = null;
                using (var msEncrypt = new System.IO.MemoryStream())
                {
                    msEncrypt.Write(aesAlg.IV, 0, aesAlg.IV.Length); // Append IV to the beginning of the encrypted data

                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
                        csEncrypt.Write(plaintextBytes, 0, plaintextBytes.Length);
                        csEncrypt.FlushFinalBlock();
                    }

                    encryptedBytes = msEncrypt.ToArray();
                }

                return Convert.ToBase64String(encryptedBytes);
            }
        }

        private string DecryptAES(string encryptedText, string key)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Convert.FromBase64String(key);
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.PKCS7;

                byte[] encryptedBytes = Convert.FromBase64String(encryptedText);

                byte[] iv = new byte[aesAlg.BlockSize / 8];
                Array.Copy(encryptedBytes, 0, iv, 0, iv.Length);
                aesAlg.IV = iv;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                string decryptedText = null;

                using (var msDecrypt = new System.IO.MemoryStream(encryptedBytes, iv.Length, encryptedBytes.Length - iv.Length))
                using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (var srDecrypt = new System.IO.StreamReader(csDecrypt))
                {
                    decryptedText = srDecrypt.ReadToEnd();
                }

                return decryptedText;
            }
        }

        // ...........................................................................

        // MD5
        private void MD5_btnEncrypt_Click(object sender, EventArgs e)
        {
            string inputText = txtPlaintext.Text.Trim();
            if (!string.IsNullOrEmpty(inputText))
            {
                string encryptedText = Encrypt(inputText);
                MD5_txtEncrypted.Text = encryptedText;
            }
        }

        private void MD5_btnDecrypt_Click(object sender, EventArgs e)
        {
            string encryptedText = txtPlaintext.Text.Trim();
            if (!string.IsNullOrEmpty(encryptedText))
            {
                string decryptedText = Decrypt(encryptedText);
                MessageBox.Show("MD5 is a one-way hash function, decryption is not possible");
            }
        }
        private string Encrypt(string input)
        {
            // Create an instance of MD5 using MD5CryptoServiceProvider
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                // Compute the hash of the input string
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Convert the byte array to a hexadecimal string
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }
        private string Decrypt(string input)
        {
            return "Decryption is not possible for MD5 hash.";
        }

        //...........................................................................

        //DES

        private void DES_btnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                string originalString = txtPlaintext.Text;
                string cryptedString = DES_Encrypt(originalString);
                DES_txtEncrypted.Text = cryptedString;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Encryption failed: {ex.Message}", "Encryption Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DES_btnDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                string cryptedString = DES_txtEncrypted.Text;
                string decryptedString = DES_Decrypt(cryptedString);
                DES_txtDecrypted.Text = decryptedString;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Decryption failed: {ex.Message}", "Decryption Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static string DES_Encrypt(string originalString)
        {
            if (String.IsNullOrEmpty(originalString))
            {
                throw new ArgumentNullException("The string which needs to be encrypted can not be null.");
            }

            byte[] bytes = ASCIIEncoding.ASCII.GetBytes("ZeroCool");
            DESCryptoServiceProvider cryptoProvider = new DESCryptoServiceProvider();
            MemoryStream memoryStream = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoProvider.CreateEncryptor(bytes, bytes), CryptoStreamMode.Write);
            StreamWriter writer = new StreamWriter(cryptoStream);

            try
            {
                writer.Write(originalString);
            }
            finally
            {
                writer.Close();
                cryptoStream.Close();
                memoryStream.Close();
            }

            return Convert.ToBase64String(memoryStream.ToArray());
        }
        public static string DES_Decrypt(string cryptedString)
        {
            if (String.IsNullOrEmpty(cryptedString))
            {
                throw new ArgumentNullException("The string which needs to be decrypted can not be null.");
            }

            byte[] bytes = ASCIIEncoding.ASCII.GetBytes("ZeroCool");
            DESCryptoServiceProvider cryptoProvider = new DESCryptoServiceProvider();
            MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(cryptedString));
            CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoProvider.CreateDecryptor(bytes, bytes), CryptoStreamMode.Read);
            StreamReader reader = new StreamReader(cryptoStream);

            try
            {
                string decryptedText = reader.ReadToEnd();
                return decryptedText;
            }
            finally
            {
                reader.Close();
                cryptoStream.Close();
                memoryStream.Close();
            }
        }

        //...........................................................................

        // RSA
        private void RSA_btnEncrypt_Click(object sender, EventArgs e)
        {
            byte[] plaintext = ByteConverter.GetBytes(txtPlaintext.Text);
            encryptedtext = RSA_Encryption(plaintext, Rsa.ExportParameters(false), false);
            RSA_txtEncrypted.Text = Convert.ToBase64String(encryptedtext);
        }

        private void RSA_btnDecrypt_Click(object sender, EventArgs e)
        {
            byte[] decryptedtext = RSA_Decryption(encryptedtext, Rsa.ExportParameters(true), false);
            RSA_txtDecrypted.Text = ByteConverter.GetString(decryptedtext);
        }

        static public byte[] RSA_Encryption(byte[] Data, RSAParameters RSAKey, bool DoOAEPPadding)
        {
            try
            {
                byte[] encryptedData; using (RSACryptoServiceProvider RSA = new RSACryptoServiceProvider())
                {
                    RSA.ImportParameters(RSAKey);
                    encryptedData = RSA.Encrypt(Data, DoOAEPPadding);
                }
                return encryptedData;
            }
            catch (CryptographicException e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
        }
        static public byte[] RSA_Decryption(byte[] Data, RSAParameters RSAKey, bool DoOAEPPadding)
        {
            try
            {
                byte[] decryptedData;
                using (RSACryptoServiceProvider RSA = new RSACryptoServiceProvider())
                {
                    RSA.ImportParameters(RSAKey); decryptedData = RSA.Decrypt(Data, DoOAEPPadding);
                }
                return decryptedData;
            }
            catch (CryptographicException e)
            {
                Console.WriteLine(e.ToString());
                return null;
            }
        }
    }
}
