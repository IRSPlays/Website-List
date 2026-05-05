# PROXY.SYS

A single-file web proxy powered by Scramjet.

## Features

- **Single HTML File**: Completely self-contained, no external dependencies after build
- **Scramjet Proxy**: Uses @mercuryworkshop/scramjet for powerful web proxying
- **Unique UI**: Custom brutalist design with IBM Plex Mono and Inter typography
- **Navigation**: Full browser-like controls (back, forward, reload)
- **URL Handling**: Smart URL normalization and search integration

## Usage

Simply open `index.html` in a web browser. The proxy will automatically initialize and you can start browsing.

## Technical Details

- Built with Vite+ for single-file bundling
- Service Worker-based proxy architecture
- Inline JavaScript and CSS (no external resources)
- XOR codec for URL encoding
