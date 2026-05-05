# doNotSpy - Reverse Engineering Challenge

**Author:** scuffed  
**Difficulty:** Hard  
**Category:** Reverse Engineering

## Challenge Description

I've decided to add some anti-cheat measures to my .NET games. Try decompiling this one!

## Anti-Cheat Measures Implemented

This challenge implements multiple anti-debugging and anti-analysis techniques:

1. **Debugger Detection**: Checks if a debugger is attached using `Debugger.IsAttached`
2. **Timing Attacks**: Detects debuggers through timing analysis
3. **Process Scanning**: Scans for common reverse engineering tools (IDA, dnSpy, ILSpy, etc.)
4. **String Obfuscation**: Flag is split into multiple byte arrays
5. **XOR Encryption**: Flag components are XOR encrypted with a key

## Solution

The flag is hidden within the application and can be revealed by:
1. Running the application normally (without debuggers attached)
2. Decompiling the .NET binary and analyzing the obfuscated byte arrays
3. Understanding the XOR decryption logic to reconstruct the flag

### Flag Parts (Obfuscated)
- Part1: `{ 0x62, 0x6C, 0x61, 0x68, 0x61, 0x6A }` → "blahaj"
- Part2: `{ 0x7B, 0x64, 0x30, 0x6E }` → "{d0n"
- Part3: `{ 0x37, 0x5F, 0x73, 0x70, 0x79 }` → "7_spy"
- Part4: `{ 0x5F, 0x30, 0x6E, 0x5F }` → "_0n_"
- Part5: `{ 0x6D, 0x33, 0x7D }` → "m3}"

### XOR Decryption
The combined bytes are XOR'd with key `0x42` before being assembled into the flag.

## Flag

```
blahaj{d0n7_spy_0n_m3}
```

## Building and Running

```bash
cd DoNotSpy
dotnet build
dotnet run
```

## Bypassing Anti-Cheat

To successfully run the application and see the flag:
1. Do not attach a debugger
2. Ensure no common RE tools are running (dnSpy, ILSpy, etc.)
3. Run in a normal environment (timing checks pass)

Alternatively, decompile the binary and extract the flag through static analysis.
