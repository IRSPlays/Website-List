using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace DoNotSpy
{
    class Program
    {
        // Obfuscated flag parts
        private static readonly byte[] Part1 = new byte[] { 0x62, 0x6C, 0x61, 0x68, 0x61, 0x6A }; // blahaj
        private static readonly byte[] Part2 = new byte[] { 0x7B, 0x64, 0x30, 0x6E }; // {d0n
        private static readonly byte[] Part3 = new byte[] { 0x37, 0x5F, 0x73, 0x70, 0x79 }; // 7_spy
        private static readonly byte[] Part4 = new byte[] { 0x5F, 0x30, 0x6E, 0x5F }; // _0n_
        private static readonly byte[] Part5 = new byte[] { 0x6D, 0x33, 0x7D }; // m3}

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Secure Game Launcher!");
            Console.WriteLine("Loading anti-cheat system...\n");
            
            // Anti-debugging check 1: Check for debugger
            if (AntiDebugCheck1())
            {
                Console.WriteLine("[ANTI-CHEAT] Debugger detected! Exiting...");
                Environment.Exit(1);
            }
            
            // Anti-debugging check 2: Timing attack
            if (AntiDebugCheck2())
            {
                Console.WriteLine("[ANTI-CHEAT] Suspicious timing detected! Exiting...");
                Environment.Exit(1);
            }
            
            // Anti-debugging check 3: Check for common analysis tools
            if (AntiDebugCheck3())
            {
                Console.WriteLine("[ANTI-CHEAT] Analysis tool detected! Exiting...");
                Environment.Exit(1);
            }
            
            Console.WriteLine("[ANTI-CHEAT] All checks passed!");
            Console.WriteLine("\nStarting game...");
            
            // Reveal the flag through obfuscated logic
            RevealSecret();
        }
        
        // Check 1: Direct debugger detection
        private static bool AntiDebugCheck1()
        {
            return Debugger.IsAttached;
        }
        
        // Check 2: Timing-based detection
        private static bool AntiDebugCheck2()
        {
            Stopwatch sw = Stopwatch.StartNew();
            Thread.Sleep(1);
            sw.Stop();
            
            // If execution took more than 10ms for a 1ms sleep, likely being debugged
            return sw.ElapsedMilliseconds > 10;
        }
        
        // Check 3: Process name check
        private static bool AntiDebugCheck3()
        {
            string[] blacklist = { "ida", "ollydbg", "x64dbg", "windbg", "dnspy", "ilspy", "dotpeek" };
            var currentProcess = Process.GetCurrentProcess().ProcessName.ToLower();
            
            var processes = Process.GetProcesses();
            foreach (var process in processes)
            {
                try
                {
                    string processName = process.ProcessName.ToLower();
                    if (blacklist.Any(b => processName.Contains(b)))
                    {
                        return true;
                    }
                }
                catch { }
            }
            return false;
        }
        
        // Obfuscated flag reveal
        private static void RevealSecret()
        {
            // Combine the flag parts
            byte[] combined = new byte[Part1.Length + Part2.Length + Part3.Length + Part4.Length + Part5.Length];
            int offset = 0;
            
            Array.Copy(Part1, 0, combined, offset, Part1.Length);
            offset += Part1.Length;
            
            Array.Copy(Part2, 0, combined, offset, Part2.Length);
            offset += Part2.Length;
            
            Array.Copy(Part3, 0, combined, offset, Part3.Length);
            offset += Part3.Length;
            
            Array.Copy(Part4, 0, combined, offset, Part4.Length);
            offset += Part4.Length;
            
            Array.Copy(Part5, 0, combined, offset, Part5.Length);
            
            // Additional obfuscation: XOR with a key
            byte key = 0x42;
            for (int i = 0; i < combined.Length; i++)
            {
                combined[i] ^= key;
            }
            
            // Decrypt and reveal
            string secret = DecryptSecret(combined, key);
            
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("CONGRATULATIONS!");
            Console.WriteLine(new string('=', 50));
            Console.WriteLine($"\nFlag: {secret}");
            Console.WriteLine("\nYou successfully bypassed all anti-cheat measures!");
            Console.WriteLine(new string('=', 50));
        }
        
        private static string DecryptSecret(byte[] data, byte key)
        {
            byte[] decrypted = new byte[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                decrypted[i] = (byte)(data[i] ^ key);
            }
            return Encoding.ASCII.GetString(decrypted);
        }
    }
}
