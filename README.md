# ChatAppAI

A .NET 9.0 console application that integrates with AI services using Microsoft.Extensions.AI libraries.

## Overview

ChatAppAI is a command-line chat application that leverages Microsoft's Extensions.AI framework to provide AI-powered conversational capabilities. The application is built on .NET 9.0 and provides a simple interface for interacting with AI models.

## Prerequisites

- .NET 9.0 SDK or later
- Visual Studio 2022 or Visual Studio Code (recommended)

## Getting Started

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/llewsor/ChatAppAI
   cd ChatAppAI
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

### Building the Application

To build the application in Debug mode:

```bash
dotnet build
```

To build in Release mode:

```bash
dotnet build --configuration Release
```

### Running the Application

To run the application:

```bash
dotnet run
```

Or run the compiled executable directly:

```bash
./bin/Debug/net9.0/ChatAppAI
```

## Project Structure

```
ChatAppAI/
├── ChatAppAI.csproj          # Project file
├── ChatAppAI.sln             # Solution file
├── Program.cs                # Main application entry point
├── README.md                 # This file
├── bin/                      # Compiled binaries
│   └── Debug/net9.0/         # Debug build output
└── obj/                      # Build artifacts and temporary files
```

## Dependencies

- **Microsoft.Extensions.AI**: Core AI abstractions and utilities
- **Microsoft.Extensions.AI.Abstractions**: AI service abstractions
- **.NET 9.0**: Target framework

## Configuration

To set up user secrets:

```bash
dotnet user-secrets init
dotnet user-secrets set OpenAIKey <your-OpenAI-key>
dotnet user-secrets set ModelName <your-OpenAI-model-name>
```

## Development

### IDE Support

This project is configured to work with:

- Visual Studio 2022
- Visual Studio Code with C# extension
- JetBrains Rider

### Build Configuration

The project targets .NET 9.0 and includes:

- Debug and Release configurations
- Assembly versioning (1.0.0.0)
- Source linking support
- EditorConfig for consistent code formatting

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test your changes
5. Submit a pull request
