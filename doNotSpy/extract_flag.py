#!/usr/bin/env python3
"""
Flag extraction script for doNotSpy challenge
Extracts the flag from decompiled byte arrays

This script demonstrates how to extract the flag through static analysis
by converting the byte arrays visible in the decompiled code to ASCII strings.
"""

# Byte arrays from decompiled code
part1 = [98, 108, 97, 104, 97, 106]  # "blahaj"
part2 = [123, 100, 48, 110]          # "{d0n"
part3 = [55, 95, 115, 112, 121]      # "7_spy"
part4 = [95, 48, 110, 95]            # "_0n_"
part5 = [109, 51, 125]               # "m3}"

def bytes_to_string(byte_array):
    """Convert a byte array to an ASCII string."""
    return ''.join(chr(b) for b in byte_array)

def main():
    print("=" * 50)
    print("doNotSpy Flag Extraction")
    print("=" * 50)
    print()
    
    # Extract all parts
    parts = [part1, part2, part3, part4, part5]
    flag_parts = []
    
    print("Byte Array Analysis:")
    print("-" * 50)
    for i, part in enumerate(parts, 1):
        string_value = bytes_to_string(part)
        flag_parts.append(string_value)
        print(f"Part {i}: {part}")
        print(f"        -> \"{string_value}\"")
        print()
    
    # Combine all parts
    flag = ''.join(flag_parts)
    
    print("=" * 50)
    print(f"Flag: {flag}")
    print("=" * 50)

if __name__ == "__main__":
    main()
