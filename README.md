# AI Document Analyzer - .NET Web API

A production-ready REST API built with .NET 8 that leverages Hugging Face's AI models to analyze, summarize, and extract insights from text documents.

## 🎯 Purpose

Built to demonstrate full-stack development skills for enterprise applications:
- **Backend:** C# / .NET 8 Web API
- **AI Integration:** Hugging Face Inference API
- **Architecture:** Clean, scalable RESTful design

## ✨ Features

- **Document Summarization** - Condense long text into key points using BART-Large-CNN
- **Sentiment Analysis** - Detect positive/negative sentiment with DistilBERT
- **RESTful API** - Clean endpoints with proper HTTP semantics
- **Swagger Documentation** - Interactive API testing interface
- **CORS Enabled** - Ready for frontend integration

## 🚀 Tech Stack

- .NET 8
- C#
- ASP.NET Core Web API
- Hugging Face Transformers (BART, DistilBERT)
- Swagger/OpenAPI

## 📋 API Endpoints

### Analyze Document
```http
POST /api/analyze
Content-Type: application/json

{
  "text": "Your document text here...",
  "task": "summarize"  // or "sentiment"
}
```

**Response:**
```json
{
  "originalText": "Your document text...",
  "result": "AI-generated summary or sentiment",
  "task": "summarize",
  "model": "Hugging Face",
  "processedAt": "2026-01-12T16:00:00Z"
}
```

## 🛠️ Local Setup

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Installation

1. Clone the repository
```bash
git clone https://github.com/yourusername/AIDocAnalyzer.git
cd AIDocAnalyzer/AIDocAnalyzer
```

2. Restore dependencies
```bash
dotnet restore
```

3. Run the application
```bash
dotnet run
```

4. Open Swagger UI
```
http://localhost:5020/swagger
```

## 📝 Usage Examples

### Summarize a Document
```bash
curl -X POST http://localhost:5020/api/analyze \
  -H "Content-Type: application/json" \
  -d '{
    "text": "Long document text here...",
    "task": "summarize"
  }'
```

### Analyze Sentiment
```bash
curl -X POST http://localhost:5020/api/analyze \
  -H "Content-Type: application/json" \
  -d '{
    "text": "This product is amazing!",
    "task": "sentiment"
  }'
```

## 🏗️ Architecture
```
AIDocAnalyzer/
├── Models/
│   └── DocumentRequest.cs      # Request/Response DTOs
├── Services/
│   └── AIService.cs            # Hugging Face API integration
└── Program.cs                  # API endpoints & configuration
```

## 🔧 Configuration

No API keys required! Uses Hugging Face's public inference API.

**Note:** First request may take 20-30 seconds as models "wake up" on free tier.

## 🎓 Learning Outcomes

This project demonstrates:
- ✅ Building production REST APIs with .NET
- ✅ Integrating third-party AI services
- ✅ Proper error handling and async/await patterns
- ✅ API documentation with Swagger
- ✅ Clean architecture principles

## 📄 License

MIT License - Free to use and modify

## 👤 Author

**Your Name**
- GitHub: [@yourusername](https://github.com/yourusername)
- LinkedIn: [Your LinkedIn](https://linkedin.com/in/yourprofile)

---

**Built with .NET 8 and Hugging Face AI Models**