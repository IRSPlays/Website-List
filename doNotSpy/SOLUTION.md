# doNotSpy - Solution Walkthrough

## Challenge Overview

This is a .NET reverse engineering challenge with anti-debugging and anti-analysis protections. The goal is to find the hidden flag.

## Method 1: Running Without Debugging

The simplest approach is to run the application without any debuggers or analysis tools:

```bash
dotnet run
```

If all anti-cheat checks pass, the application will reveal the flag:
```
Flag: blahaj{d0n7_spy_0n_m3}
```

## Method 2: Static Analysis / Decompilation

### Step 1: Decompile the Binary
Use a .NET decompiler like dnSpy, ILSpy, or dotPeek to decompile the binary:
- Location: `bin/Debug/net10.0/DoNotSpy.dll`

### Step 2: Analyze the Anti-Cheat Checks
The program implements three anti-cheat checks:

1. **AntiDebugCheck1()**: Checks `Debugger.IsAttached`
2. **AntiDebugCheck2()**: Timing-based debugger detection
3. **AntiDebugCheck3()**: Scans for common RE tool processes

### Step 3: Locate the Flag
The flag is stored in five byte arrays:
```csharp
Part1 = { 0x62, 0x6C, 0x61, 0x68, 0x61, 0x6A } // "blahaj"
Part2 = { 0x7B, 0x64, 0x30, 0x6E }             // "{d0n"
Part3 = { 0x37, 0x5F, 0x73, 0x70, 0x79 }       // "7_spy"
Part4 = { 0x5F, 0x30, 0x6E, 0x5F }             // "_0n_"
Part5 = { 0x6D, 0x33, 0x7D }                   // "m3}"
```

### Step 4: Understand the Decryption
In the `RevealSecret()` method:
1. All parts are concatenated
2. Each byte is XOR'd with key `0x42`
3. Then XOR'd again with `0x42` in `DecryptSecret()` to reveal the original

Since XOR is its own inverse: `data ^ key ^ key = data`

### Step 5: Extract the Flag
Simply concatenate the parts or convert each byte array to ASCII:
```
blahaj + {d0n + 7_spy + _0n_ + m3} = blahaj{d0n7_spy_0n_m3}
```

## Method 3: Patching the Binary

You could also patch the anti-cheat checks to always return `false`, allowing the program to run with debuggers attached.

## The Flag

**blahaj{d0n7_spy_0n_m3}**

## Key Takeaways

1. Anti-debugging measures can be bypassed through static analysis
2. String obfuscation using byte arrays is easily reversible
3. XOR encryption is symmetric and weak without proper key management
4. Multiple layers of obfuscation don't necessarily increase security
5. .NET applications are particularly easy to decompile and analyze
