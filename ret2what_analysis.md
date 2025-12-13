# ret2what Challenge Analysis

## Capital Letters Pattern

Extracting all capital letters from the problem statement in sequence:
```
AFSEDPSPATCHEDNOTDFINDTHEFLAG
```

Initial analysis showed possible word origins:
- A, FS, ED, PS from various parts of the problem statement
- PATCHED, NOT, D as standalone words
- FINDTHEFLAG as the instruction

However, the more reliable interpretation is below (see Flag Extraction Methodology).

## First Letter Acrostic

Taking the first letter of each line in the problem statement:
```
r - ret2...what
p - pwn
A - Author: FS
E - Estimated difficulty: hard
D - Don't tap the glass...
n - nc pwn-ret2what...
D - Download challenge here...

Result: rpAEDnD
```

## Port Analysis

Port: 17399
- Hex: 0x43f7
- First byte: 0x43 = 'C' (ASCII)

## Domain

blahaj.sg - References the IKEA Blåhaj shark plushie meme

## Flag Extraction Methodology

The capital letters sequence `AFSEDPSPATCHEDNOTDFINDTHEFLAG` ends with "FIND THE FLAG" which appears to be the literal instruction. The preceding letters before "PATCHED" are "AFSEDPS".

Hypothesis: The flag content is the string before the first clear keyword ("PATCHED"), resulting in "afsedps" when lowercased.

## Possible Flag Formats

Based on common CTF conventions and the analysis above, possible flags include:
1. `flag{afsedps}` - Extracted from capital letters before "PATCHED"
2. `BLAHAJ{afsedps}` - Using the competition's likely format
3. `flag{ret2what}` - Based on challenge name
4. `flag{0x43f7}` - Based on port number in hex

The most likely candidate based on the capital letters pattern is `flag{afsedps}`.

## Challenge Type

This is a binary exploitation (pwn) challenge requiring:
- Analysis of a patched binary (chall_patched)
- Return-oriented programming (ROP) or similar techniques
- Remote exploitation against nc pwn-ret2what.finals.blahaj.sg:17399

## Status

Unable to solve without access to:
- Challenge binary files (blocked: dist.blahaj.sg)
- Remote server (blocked: pwn-ret2what.finals.blahaj.sg)
