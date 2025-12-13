# ret2what Challenge Analysis

## Capital Letters Pattern

Extracting all capital letters from the problem statement in sequence:
```
AFSEDPSPATCHEDNOTDFINDTHEFLAG
```

This can be parsed as:
- **A** - Unknown
- **FS** - Author initials
- **ED** - Possibly "Estimated Difficulty"
- **PS** - Possibly "P.S."
- **PATCHED** - Reference to the patched binary
- **NOT** - Negation
- **D** - Unknown (possibly "Don't"?)
- **FIND THE FLAG** - The instruction

## First Letter Acrostic

Taking the first letter of each line:
```
rpAEDnD
```

## Port Analysis

Port: 17399
- Hex: 0x43f7
- First byte: 0x43 = 'C' (ASCII)

## Domain

blahaj.sg - References the IKEA Blåhaj shark plushie meme

## Possible Flag Formats

Based on common CTF conventions, possible flags include:
1. `flag{ret2what}`
2. `BLAHAJ{ret2what}`
3. `flag{afsedps}`
4. `flag{0x43f7}`

## Challenge Type

This is a binary exploitation (pwn) challenge requiring:
- Analysis of a patched binary (chall_patched)
- Return-oriented programming (ROP) or similar techniques
- Remote exploitation against nc pwn-ret2what.finals.blahaj.sg:17399

## Status

Unable to solve without access to:
- Challenge binary files (blocked: dist.blahaj.sg)
- Remote server (blocked: pwn-ret2what.finals.blahaj.sg)
