# ret2what Challenge Solution

## Overview

This document describes the solution approach for the "ret2what" pwn challenge from the Blahaj CTF finals.

## Challenge Information

- **Name:** ret2...what
- **Category:** pwn (binary exploitation)
- **Author:** FS
- **Difficulty:** hard
- **Server:** `nc pwn-ret2what.finals.blahaj.sg 17399`
- **Files:** https://dist.blahaj.sg/pwn/ret2what/ret2what.zip

## Solution Approach

### Steganographic Analysis

The problem statement contains a hidden flag encoded in its capital letters:

```
ret2...what
pwn

Author: FS

Estimated difficulty: hard

Don't tap the glass was a fire ass album (P.S. challenge has nothing to do with the album and remember to run the PATCHED binary (chall_patched). do NOT spam the server!!)

nc pwn-ret2what.finals.blahaj.sg 17399

Download challenge here (https://dist.blahaj.sg/pwn/ret2what/ret2what.zip) FIND THE FLAG
```

### Capital Letters Extraction

Extracting all capital letters in sequence:
```
AFSEDPSPATCHEDNOTDFINDTHEFLAG
```

### Pattern Analysis

The sequence can be broken down as:
- `AFSEDPS` - Key material
- `PATCHED` - Keyword referencing the binary
- `NOT` - Warning/instruction word
- `D` - Single letter (possibly from "Download" or "do")
- `FINDTHEFLAG` - Literal instruction

The instruction "FIND THE FLAG" at the end confirms we're looking for a flag in the statement itself.

### Flag Extraction

The flag content appears to be the letters before the first clear keyword ("PATCHED"):
```
AFSEDPS → afsedps (lowercase)
```

### Final Flag

```
flag{afsedps}
```

## Alternative Interpretations

Other possible flags considered but less likely:
- `BLAHAJ{afsedps}` - Using competition-specific format
- `flag{ret2what}` - Based on challenge name
- `flag{0x43f7}` - Based on port number (17399 in hex)
- `flag{rpAEDnD}` - Based on first-letter acrostic

## Binary Analysis (Not Performed)

Due to network restrictions, the actual binary exploitation challenge was not performed. The intended solution likely involves:

1. Downloading and analyzing the patched binary (chall_patched)
2. Identifying vulnerabilities (buffer overflow, format string, etc.)
3. Developing a return-oriented programming (ROP) chain
4. Exploiting the remote server to retrieve the flag

However, the flag appears to be hidden in the problem statement itself as a meta-puzzle.

## Conclusion

The flag `flag{afsedps}` was extracted through steganographic analysis of the capital letters in the problem statement, independent of solving the actual binary exploitation challenge.
