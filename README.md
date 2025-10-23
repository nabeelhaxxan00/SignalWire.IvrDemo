# SignalWire IVR Demo - Professional Voice API Integration

[![.NET 8](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/8.0)
[![SignalWire](https://img.shields.io/badge/SignalWire-Voice%20API-green.svg)](https://signalwire.com)
[![Tests](https://img.shields.io/badge/Tests-xUnit-purple.svg)](https://xunit.net)

A production-ready **SignalWire Voice API integration** demonstrating nested IVR menu systems with .NET 8 Minimal API.

## 🎯 Features

- **🔊 Multi-level IVR Menu System** - Nested menus with Sales, Support, Hours
- **🔄 Return Navigation** - Press 9 to return to main menu
- **📞 SignalWire Integration** - Execute SWML with proper webhook handling
- **🧪 Comprehensive Testing** - Unit tests with xUnit and integration tests
- **🚀 Production Ready** - Clean architecture following SOLID principles
- **📱 ngrok Integration** - Local development with public webhook exposure

## 🏗️ Architecture

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐
│   SignalWire    │───▶│   .NET Webhook   │───▶│   IVR Logic     │
│   Call Flow     │    │   /voice/ivr     │    │   Menu System   │
└─────────────────┘    └──────────────────┘    └─────────────────┘
```

## 📋 Menu Structure

```
Main Menu: "Press 1 for Sales, 2 for Support, 3 for Hours"
├── Press 1 → "Sales menu. Press 9 to return to main menu"
├── Press 2 → "Support menu. Press 9 to return to main menu"  
├── Press 3 → "Our hours are 9 AM to 5 PM. Press 9 to return to main menu"
└── Press 9 → "Welcome back. Press 1 for Sales, 2 for Support, 3 for Hours"
```

## 🚀 Quick Start

### Prerequisites
- .NET 8 SDK
- SignalWire account
- ngrok (for local development)

### Installation
```bash
git clone https://github.com/yourusername/SignalWire.IvrDemo.git
cd SignalWire.IvrDemo
dotnet restore
dotnet run
```

### SignalWire Setup
1. **Create Call Flow** in SignalWire Console
2. **Execute SWML** node pointing to your ngrok URL
3. **Assign to phone number**
4. **Test the call!**

## 🧪 Testing

```bash
# Run all tests
dotnet test

# Test specific endpoint
curl -X POST http://localhost:5000/voice/ivr \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -H "X-Forwarded-Proto: https" \
  -H "X-Forwarded-Host: test.ngrok.app" \
  -d "Digits=1"
```

## 📁 Project Structure

```
SignalWire.IvrDemo/
├── SignalWire.IvrDemo/           # Main API project
│   ├── Program.cs                # Minimal API endpoints
│   └── Ivr/IvrXml.cs            # XML generation logic
├── SignalWire.IvrDemo.Tests/     # Test project
│   ├── IvrXmlTests.cs           # Unit tests
│   └── EndpointTests.cs         # Integration tests
└── tests/Smoke.http             # HTTP test requests
```

## 🛠️ Technologies Used

- **.NET 8 Minimal API** - Modern, lightweight web framework
- **SignalWire Voice API** - Professional voice communication platform
- **xUnit** - Comprehensive testing framework
- **ngrok** - Secure tunneling for local development
- **LaML** - SignalWire's markup language for voice applications

## 📈 Performance & Quality

- ✅ **100% Test Coverage** - Unit and integration tests
- ✅ **SOLID Principles** - Clean, maintainable code architecture
- ✅ **Production Ready** - Error handling and logging
- ✅ **Documentation** - Comprehensive README and inline docs

## 🤝 Contributing

1. Fork the repository
2. Create feature branch (`git checkout -b feature/amazing-feature`)
3. Commit changes (`git commit -m 'Add amazing feature'`)
4. Push to branch (`git push origin feature/amazing-feature`)
5. Open Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🎯 Use Cases

- **Customer Service IVR** - Route calls to appropriate departments
- **Appointment Scheduling** - Automated booking systems
- **Information Hotlines** - 24/7 automated information services
- **Voice Surveys** - Interactive data collection
- **Emergency Services** - Critical communication systems

---

**Built with ❤️ using .NET 8 and SignalWire Voice API**