# Overview

This is a mod that removes spiders from the game UnderMine.

# How to Install

1. Install BepInEx https://docs.bepinex.dev/articles/user_guide/installation/index.html
2. Copy NoSpidersUnderMine.dll into your BepInEx/plugins/ directory

# Building the Mod

If you want to build the mod yourself, follow these steps:

1. Clone this repo
2. Install the .NET SDK
3. Create a directory called `lib` in this project directory
4. Copy UnderMine.dll and BehaviorDesigner.dll from your UnderMine install (UnderMine/UnderMine_Data/Managed) into the `./lib` directory
5. Run `dotnet build`
