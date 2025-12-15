# AI Agent Documentation

## Overview
The AI agent implementation provides a chat interface for customers to interact with an AI assistant that can help with grooming services and general inquiries.

## Components

### Core Services
- **IAiAgentService**: Interface defining the AI agent contract
- **GeminiAiAgentService**: Implementation using Google Gemini API
- **AiAgentMutations**: GraphQL mutations for chat functionality

### Function Handlers
- **IFunctionHandler**: Interface for AI function calling
- **GetServicesFunction**: Retrieves available grooming services

### Models
- **GeminiModels**: Data transfer objects for Gemini API
- **ChatTypes**: Types for chat messages and responses
- **GeminiSettings**: Configuration model for Gemini API settings

## Configuration

### Development Settings (appsettings.Development.json)
```json
{
  "Gemini": {
    "ApiKey": "your-development-api-key",
    "Model": "gemini-2.0-flash",
    "SystemPrompt": "You are a helpful AI assistant...",
    "MaxIterations": 5
  }
}
```

### Production Settings (appsettings.json)
```json
{
  "Gemini": {
    "Model": "gemini-2.0-flash",
    "SystemPrompt": "You are a helpful AI assistant...",
    "MaxIterations": 3
  }
}
```

**Important**: For production, store the API key as an environment variable:
- Set environment variable: `Gemini__ApiKey=your-production-api-key`
- Remove the ApiKey from appsettings.json for security

## Frontend Integration
The AI chat is implemented as `AIChatWidget.tsx` in the frontend, providing a floating chat interface that integrates with the GraphQL API.

## Architecture
The system uses a hybrid approach where AI function calls reuse existing GraphQL resolvers, ensuring consistency with the main application logic.

## Logging
The system includes comprehensive logging at Debug level for development and Error/Warning levels for production monitoring.