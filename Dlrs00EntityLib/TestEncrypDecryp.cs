using System;
using System.Collections.Generic;
using System.Text;

namespace Dlrs00EntityLib
{
    internal class TestEncrypDecryp
    {
    }
    /*

    Multiple Process Start
    static void Main(string[] args)
    {
        // Paths to your executable files
        string exePath1 = @"C:\Path\To\YourApp1.exe";
        string exePath2 = @"C:\Path\To\YourApp2.exe";

        // Start the first executable
        Process process1 = new Process();
        process1.StartInfo.FileName = exePath1;
        process1.Start();
        Console.WriteLine($"Started {exePath1}");

        // Start the second executable
        Process process2 = new Process();
        process2.StartInfo.FileName = exePath2;
        process2.Start();
        Console.WriteLine($"Started {exePath2}");

        // Optionally, wait for processes to exit
        process1.WaitForExit();
        process2.WaitForExit();
        Console.WriteLine("Both executables have finished running.");
    }




Here’s an example of encrypting a DLL and loading it at runtime in .NET 9:

Step 1: Encrypt the DLL
Use AES encryption to secure the DLL file.

using System;
using System.IO;
using System.Security.Cryptography;

class EncryptDll
{
    public static void Main(string[] args)
    {
        string dllPath = @"C:\YourFolder\YourDll.dll";
        string encryptedPath = @"C:\YourFolder\EncryptedDll.enc";

        using (Aes aes = Aes.Create())
        {
            aes.Key = GenerateKey();
            aes.IV = GenerateIV();

            using (FileStream fsInput = new FileStream(dllPath, FileMode.Open, FileAccess.Read))
            using (FileStream fsOutput = new FileStream(encryptedPath, FileMode.Create, FileAccess.Write))
            using (CryptoStream csEncrypt = new CryptoStream(fsOutput, aes.CreateEncryptor(), CryptoStreamMode.Write))
            {
                fsInput.CopyTo(csEncrypt);
            }
        }

        Console.WriteLine("DLL encrypted successfully.");
    }

    static byte[] GenerateKey() => new byte[32]; // Replace with actual key generation logic
    static byte[] GenerateIV() => new byte[16]; // Replace with actual IV generation logic
}


 *******************************************************
 *******************************************************

    Step 2: Decrypt and Load the DLL at Runtime
    Decrypt the DLL and load it into memory using Assembly.Load.

using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;

class LoadEncryptedDll
{
    public static void Main(string[] args)
    {
        string encryptedPath = @"C:\YourFolder\EncryptedDll.enc";

        using (Aes aes = Aes.Create())
        {
            aes.Key = GenerateKey();
            aes.IV = GenerateIV();

            using (FileStream fsInput = new FileStream(encryptedPath, FileMode.Open, FileAccess.Read))
            using (CryptoStream csDecrypt = new CryptoStream(fsInput, aes.CreateDecryptor(), CryptoStreamMode.Read))
            {
                byte[] decryptedBytes = ReadFully(csDecrypt);
                Assembly assembly = Assembly.Load(decryptedBytes);
                Console.WriteLine("DLL loaded successfully.");
            }
        }
    }

    static byte[] ReadFully(Stream input)
    {
        using (MemoryStream ms = new MemoryStream())
        {
            input.CopyTo(ms);
            return ms.ToArray();
        }
    }

    static byte[] GenerateKey() => new byte[32]; // Replace with actual key generation logic
    static byte[] GenerateIV() => new byte[16]; // Replace with actual IV generation logic
}
     
     */

}
