# GTC Audio System

## Project overview

GTC Audio System is a Windows desktop prototype for switching between shared and independent audio modes. The design uses Voicemeeter and VBAN to send and receive audio.

## Technology

- **C#, WPF, and .NET 8** — the Windows desktop interface in `GTC.NETAudioSystem`.
- **ASP.NET Core** — the local receiver API in `GTC.AudioReceiver`.
- **Voicemeeter and VBAN** — the intended audio routing and transport.

## Workflow

The desktop interface sends an HTTP request to the local receiver when the user selects shared or independent audio. The receiver exposes endpoints for those modes and a status endpoint.

## Implementation status

This repository contains the desktop and API source code. The receiver's Voicemeeter service methods are placeholders. End-to-end audio transmission through Voicemeeter and VBAN requires the routing commands and verification on Windows.
