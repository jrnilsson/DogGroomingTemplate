## 💼 Portfolio Highlights

This project demonstrates professional full-stack development skills:

**Technical Skills:**
- ✅ **Backend**: .NET 9, Entity Framework Core, GraphQL (HotChocolate)
- ✅ **Frontend**: React 19, TypeScript, Apollo Client, Vite
- ✅ **Database**: SQL Server with normalized schema design
- ✅ **AI Integration**: Google Gemini API with function calling
- ✅ **Security**: User Secrets, environment variables, CORS configuration
- ✅ **DevOps**: Docker-ready, CI/CD friendly architecture

**Software Engineering Practices:**
- 📐 Clean Architecture with separation of concerns
- 🔒 Security-first approach (no hardcoded secrets)
- 📝 Comprehensive documentation
- 🧪 Type-safe development (TypeScript + GraphQL codegen)
- 🎨 Modern UI/UX with responsive design

**Key Technical Decisions:**
- Chose GraphQL for flexible frontend queries
- Implemented AI agent pattern for extensible chatbot
- Used session-based architecture for chat persistence

# 🐕 Hundesalon - Dog Grooming Salon Management System

A modern, full-stack web application for managing a dog grooming salon, built with .NET 9, React, and GraphQL. The system includes appointment scheduling, customer management, service tracking, and an AI-powered chat assistant.

## ✨ Features

### 🏢 Business Management
- **Pet & Owner Management**: Comprehensive database for pets, owners, and clients
- **Appointment Scheduling**: Time slot management with service and product associations
- **Service Catalog**: Organized services with categories and pricing
- **Product Management**: Inventory tracking with categories
- **Breed Database**: Extensive breed information for proper pet categorization

### 🤖 AI Assistant
- **Smart Chat Bot**: Google Gemini-powered AI assistant
- **Service Recommendations**: Intelligent suggestions based on pet needs
- **Function Calling**: AI can access real-time service data
- **Session Management**: Persistent chat conversations

### 🌐 Modern Web Interface
- **Responsive Design**: Mobile-first approach with Mantine UI components
- **Real-time Updates**: GraphQL subscriptions for live data
- **Interactive Gallery**: Showcase grooming work
- **Contact Forms**: Easy customer communication
- **Privacy Compliant**: GDPR-ready with cookie management

## 🏗️ Architecture

### Backend (.NET 9)
```
backend/
├── Program.cs              # Application entry point
├── AI/                     # AI agent implementation
│   ├── GeminiAiAgentService.cs
│   ├── AiAgentMutations.cs
│   └── Function handlers
├── Model/                  # Entity models
│   ├── Pet.cs
│   ├── Appointment.cs
│   ├── Owner.cs
│   └── Service.cs
├── Schema/                 # GraphQL schema
│   ├── Queries/
│   ├── Mutations/
│   └── Types/
└── Services/              # Business logic
```

### Frontend (React + TypeScript)
```
frontend/
├── src/
│   ├── components/        # React components
│   ├── lib/              # Apollo GraphQL client
│   └── assets/           # Static resources
├── package.json
└── vite.config.ts        # Vite build configuration
```

## 🚀 Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 18+](https://nodejs.org/)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB or full instance)
- [Google Gemini API Key](https://ai.google.dev/) (for AI features)

### 1. Clone the Repository
```bash
git clone https://github.com/jrnilsson/hundesalon.git
cd hundesalon
```

### 2. Database Setup
```bash
cd backend
dotnet ef database update
```

### 3. ⚠️ Backend Configuration & Security

**IMPORTANT: Never commit API keys to Git!**

#### Required Configuration Files

Create `backend/appsettings.Development.json` (for local settings only):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=HundesalonDb;Trusted_Connection=true;"
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173"],
    "AllowCredentials": true
  },
  "Gemini": {
    "ApiKey": "",  // Leave empty - use User Secrets below
    "Model": "gemini-2.0-flash",
    "SystemPrompt": "You are a helpful AI assistant for a dog grooming salon...",
    "MaxIterations": 5
  }
}
```

#### Setting Up Gemini API Key (User Secrets)

**For Development:**

1. **Get your API key:**
   - Visit [Google AI Studio](https://makersuite.google.com/app/apikey)
   - Create or copy your API key

2. **Store securely using User Secrets:**
   ```bash
   cd backend
   dotnet user-secrets init
   dotnet user-secrets set "Gemini:ApiKey" "YOUR_API_KEY_HERE"
   ```

3. **Verify it's set:**
   ```bash
   dotnet user-secrets list
   # Should show: Gemini:ApiKey = AIzaSy...
   ```

**For Production:**

Use environment variables (note the double underscore):
```bash
# Linux/macOS
export Gemini__ApiKey="your-production-key"

# Windows PowerShell
$env:Gemini__ApiKey="your-production-key"

# Docker
docker run -e Gemini__ApiKey="your-key" ...
```

Or use Azure Key Vault for enterprise deployments.

📚 More info: [Microsoft User Secrets Documentation](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)

---

### 4. Frontend Configuration

**For Development:**
1. Copy the example file:
   ```bash
   cd frontend
   cp .env.example .env.local
   ```

2. Update `.env.local` with your local backend URL:
   ```env
   VITE_GRAPHQL_ENDPOINT=http://localhost:5020/graphql
   VITE_API_BASE_URL=http://localhost:5020
   ```

**For Production:**
Create `.env` with your production URLs when deploying.

⚠️ **Never commit `.env` or `.env.local` to Git!**

See `.env.example` for required variables.

### 5. Start Backend
```bash
cd backend
dotnet run
```
Backend will be available at `https://localhost:7089`

### 6. Start Frontend
```bash
cd frontend
npm install
npm run dev
```
Frontend will be available at `http://localhost:5173`

## 🔧 Technology Stack

### Backend
- **Framework**: .NET 9 Web API
- **Database**: Entity Framework Core with SQL Server
- **API**: GraphQL with HotChocolate
- **AI**: Google Gemini API integration
- **Authentication**: Session-based (extensible)

### Frontend
- **Framework**: React 19 with TypeScript
- **Build Tool**: Vite
- **UI Library**: Mantine + Ant Design components
- **GraphQL Client**: Apollo Client
- **Routing**: React Router v7
- **Icons**: Lucide React

### Key Dependencies
- **HotChocolate**: GraphQL server implementation
- **Apollo Client**: GraphQL client with caching
- **Entity Framework Core**: ORM for database operations
- **Mantine**: Modern React components library

## 📊 Database Schema

The application uses a comprehensive relational database with the following main entities:

- **Person/Owner/Client**: Customer hierarchy
- **Pet**: Pet information with breed relationships
- **Appointment**: Booking system with time slots
- **Service/Product**: Catalog management with categories
- **TimeSlot**: Flexible scheduling system

## 🤖 AI Features

The AI assistant is powered by Google Gemini and includes:

- **Natural Language Processing**: Understands customer inquiries
- **Function Calling**: Can query real services and availability
- **Context Awareness**: Maintains conversation state
- **Extensible**: Easy to add new AI functions

See the [AI Documentation](backend/AI/README.md) for detailed implementation details.

## 🚀 Deployment

### Backend Deployment
1. Update `appsettings.json` for production
2. Set environment variable: `Gemini__ApiKey=your-production-key`
3. Configure connection string for production database
4. Run migrations: `dotnet ef database update`
5. Deploy using your preferred method (Azure, Docker, etc.)

### Frontend Deployment
1. Update GraphQL endpoint in Apollo client configuration
2. Build: `npm run build`
3. Deploy `dist/` folder to your hosting provider

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
