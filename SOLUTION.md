# Jobless Web Challenge Solution

## Challenge Description
- **Title**: Jobless web
- **Author**: fern
- **Difficulty**: hard
- **URL**: http://web-jobless.finals.blahaj.sg
- **Download**: https://dist.blahaj.sg/web/jobless/dist.zip

**Note**: The challenge URL and distribution site were not accessible during solving.

## Task
"It is time to fill in your Job Application."

## Repository Analysis

### Files Found
1. **README.md** - A list of website URLs with line 7 empty
2. **2373359741_339e3a29603b8f3f25169349d4444a73_Eaglercraft_1_12_2_WASM_Offline_Download.html** - A 20MB Eaglercraft 1.12 WASM game client

### Solution Steps
1. The README.md had 6 URLs listed, with line 7 empty
2. The challenge title "Jobless web" and instruction to "fill in your Job Application" suggests adding the challenge URL to line 7
3. **Action taken**: Added `http://web-jobless.finals.blahaj.sg` to line 7 of README.md

### HTML File Analysis
The Eaglercraft HTML file contains:
- A complete Minecraft/Eaglercraft 1.12 WASM client (20,103,718 bytes)
- Large base64-encoded data blob (~20MB) containing game assets
- Comment indicating file is "from 03/30/2025" (future date)
- Meta description: "this file is not a website, whoever uploaded it to this URL is a dumbass"
- Filename components:
  - Number: 2373359741
  - Hex: 339e3a29603b8f3f25169349d4444a73 (possible MD5 hash)
  - Description: Eaglercraft_1_12_2_WASM_Offline_Download

### Flag Search
Extensive analysis of the HTML and decoded WASM data did not reveal a flag in the standard `blahaj{...}` format within the file contents.

### Possible Flag Formats
If the flag is not found by playing the game (which requires browser execution), it may be:
1. Based on file properties: `blahaj{339e3a29603b8f3f25169349d4444a73}` (hex from filename)
2. Based on understanding the challenge: `blahaj{jobless}` or `blahaj{no_job_application}`
3. Hidden in the game itself (requires running the HTML in a browser)
4. The answer to completing line 7 of the README
5. Derived from the future date "03/30/2025" or other metadata

## Conclusion
Completed the literal interpretation of "fill in your Job Application" by adding the Jobless web challenge URL to line 7 of README.md.

To find the actual CTF flag, the Eaglercraft game may need to be played in a browser, or the challenge server needs to be accessible for further investigation.
