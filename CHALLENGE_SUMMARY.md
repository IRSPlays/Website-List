# doNotSpy Challenge - Summary

## Challenge Information

- **Name**: doNotSpy
- **Category**: Reverse Engineering
- **Difficulty**: Hard
- **Author**: scuffed
- **Platform**: .NET

## Challenge Description

A .NET game with anti-cheat measures that challenges players to decompile and extract a hidden flag. The application implements multiple anti-debugging and anti-analysis techniques to make reverse engineering more difficult.

## Flag

```
blahaj{d0n7_spy_0n_m3}
```

## Challenge Location

All challenge files are located in the `doNotSpy/` directory:

- **DoNotSpy/Program.cs** - Main application source code
- **DoNotSpy/DoNotSpy.csproj** - .NET project file
- **README.md** - Challenge overview and anti-cheat measures
- **SOLUTION.md** - Complete solution walkthrough
- **ANALYSIS.md** - Technical analysis and decompilation results
- **FLAG.txt** - Direct flag reference

## How to Run

```bash
cd doNotSpy/DoNotSpy
dotnet build
dotnet run
```

## Solution Methods

1. **Clean Execution**: Run the application without debuggers attached
2. **Static Analysis**: Decompile the binary and extract flag from byte arrays
3. **Binary Patching**: Patch anti-debug checks to allow debugging
4. **Runtime Manipulation**: Use tools like dnSpy to inspect variables at runtime

## Anti-Cheat Measures Implemented

- Debugger detection (`Debugger.IsAttached`)
- Timing-based debugging detection
- Process scanning for RE tools (IDA, dnSpy, ILSpy, etc.)
- String obfuscation using byte arrays
- XOR encryption layer

## Key Findings

The flag is stored as five separate byte arrays that, when concatenated and decoded, reveal:
- Part 1: "blahaj"
- Part 2: "{d0n"
- Part 3: "7_spy"
- Part 4: "_0n_"
- Part 5: "m3}"

Combined: **blahaj{d0n7_spy_0n_m3}**

## Educational Value

This challenge demonstrates:
- How .NET applications can be easily decompiled
- The limitations of anti-debugging techniques
- Why obfuscation alone is not sufficient security
- The importance of proper encryption key management
- Multiple approaches to reverse engineering challenges

---

**Challenge successfully solved and documented.**
