# doNotSpy - Technical Analysis

## Challenge Analysis

This document provides a technical analysis of the doNotSpy challenge, demonstrating how to extract the flag through static analysis.

## Decompilation Results

When decompiling the `DoNotSpy.dll` binary using ILSpy or similar tools, the following byte arrays are immediately visible:

```csharp
private static readonly byte[] Part1 = new byte[6] { 98, 108, 97, 104, 97, 106 };
private static readonly byte[] Part2 = new byte[4] { 123, 100, 48, 110 };
private static readonly byte[] Part3 = new byte[5] { 55, 95, 115, 112, 121 };
private static readonly byte[] Part4 = new byte[4] { 95, 48, 110, 95 };
private static readonly byte[] Part5 = new byte[3] { 109, 51, 125 };
```

## ASCII Conversion

Converting each byte array from decimal to ASCII:

### Part 1: [98, 108, 97, 104, 97, 106]
```
98  = 'b'
108 = 'l'
97  = 'a'
104 = 'h'
97  = 'a'
106 = 'j'
Result: "blahaj"
```

### Part 2: [123, 100, 48, 110]
```
123 = '{'
100 = 'd'
48  = '0'
110 = 'n'
Result: "{d0n"
```

### Part 3: [55, 95, 115, 112, 121]
```
55  = '7'
95  = '_'
115 = 's'
112 = 'p'
121 = 'y'
Result: "7_spy"
```

### Part 4: [95, 48, 110, 95]
```
95  = '_'
48  = '0'
110 = 'n'
95  = '_'
Result: "_0n_"
```

### Part 5: [109, 51, 125]
```
109 = 'm'
51  = '3'
125 = '}'
Result: "m3}"
```

## Flag Reconstruction

Concatenating all parts in order:
```
"blahaj" + "{d0n" + "7_spy" + "_0n_" + "m3}"
= "blahaj{d0n7_spy_0n_m3}"
```

## XOR Obfuscation Note

The code applies XOR with key 0x42 twice (once in RevealSecret, once in DecryptSecret), which effectively cancels out:
```
data ^ 0x42 ^ 0x42 = data
```

This means the flag is stored in plain ASCII in the byte arrays, making static analysis straightforward.

## Anti-Cheat Bypass Strategies

### 1. Static Analysis (Easiest)
Simply decompile and extract the byte arrays as shown above.

### 2. Dynamic Analysis with Patching
Patch the anti-debug checks to always return `false`:
- AntiDebugCheck1() → return false
- AntiDebugCheck2() → return false  
- AntiDebugCheck3() → return false

### 3. Runtime Manipulation
Use a tool like dnSpy to set breakpoints after the anti-cheat checks and inspect the `secret` variable.

### 4. Clean Environment Execution
Run the application in a clean environment without any debugging tools running (as demonstrated).

## Conclusion

The flag **blahaj{d0n7_spy_0n_m3}** can be extracted through multiple methods, with static analysis being the most straightforward approach.

## Key Learning Points

1. **.NET is easily decompilable**: Even with obfuscation, .NET assemblies can be decompiled to near-source code quality
2. **Byte array obfuscation is weak**: Hardcoded byte arrays are immediately visible in decompiled code
3. **Anti-debugging can be bypassed**: All anti-debugging checks can be patched or avoided
4. **XOR is not strong encryption**: Especially when the key is hardcoded in the binary
5. **Defense in depth**: Multiple weak protections don't equal strong protection

## Tools Used

- **ILSpy**: For decompilation
- **ASCII Table**: For byte-to-character conversion
- **.NET Runtime**: For clean execution
