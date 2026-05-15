# 🏋️ SporSalonuProjesi

<div align="center">

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-6C2BD9?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework-Core-68217A?style=for-the-badge)
![License](https://img.shields.io/github/license/baauozar/SporSalonuProjesi?style=for-the-badge)

A modern gym management web application built with ASP.NET Core MVC, SQL Server, Entity Framework Core, Identity, and AI-based recommendation support.

</div>

---

## 📌 About The Project

**SporSalonuProjesi** is a gym management web application developed with **ASP.NET Core MVC**.  
The project provides a complete website structure for a sports and fitness center, including trainers, classes, appointments, services, prices, VIP requests, contact forms, user authentication, and AI-based recommendation features.

The goal of this project is to demonstrate a real-world MVC application with database integration, Identity authentication, seed data, service layers, and a clean folder structure.

---

## ✨ Main Features

- 🏠 Public website pages
- 👤 User registration and login
- 🔐 ASP.NET Core Identity support
- 🧑‍💼 Admin management structure
- 🏋️ Trainers page
- 📅 Appointment system
- 💳 Pricing page
- 📚 Classes and services pages
- 📩 Contact form
- ⭐ VIP request module
- 🤖 AI recommendation service
- 📧 Email sender service
- 🗄️ SQL Server database support
- 🌱 Database migration and seed data support

---

## 🛠️ Tech Stack

| Category | Technology |
|---|---|
| Framework | ASP.NET Core MVC |
| Runtime | .NET 8 |
| Language | C# |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Identity |
| Frontend | HTML, CSS, JavaScript, SCSS |
| AI Integration | OpenAI API |
| IDE | Visual Studio |

---

## 📁 Project Structure

~~~text
SporSalonuProjesi/
│
├── Areas/
│   └── Identity/
│
├── Controllers/
│   ├── AIRecommendationController.cs
│   ├── AboutUsController.cs
│   ├── AccountController.cs
│   ├── AdminController.cs
│   ├── AiController.cs
│   ├── AppointmentController.cs
│   ├── ClassesController.cs
│   ├── ContactController.cs
│   ├── HomeController.cs
│   ├── PriceController.cs
│   ├── ServicesController.cs
│   ├── TrainersController.cs
│   └── VipRequestController.cs
│
├── Data/
├── Migrations/
├── Models/
├── Seed/
├── Service/
│   ├── EmailSender.cs
│   ├── IAIRecommendationService.cs
│   └── OpenAIRecommendationService.cs
│
├── Views/
├── wwwroot/
├── appsettings.json
├── Program.cs
└── SporSalonuProjesi.csproj
~~~

---

## 🚀 Getting Started

### 1. Clone the repository

~~~bash
git clone https://github.com/baauozar/SporSalonuProjesi.git
cd SporSalonuProjesi
~~~

### 2. Open the solution

Open the following file in Visual Studio:

~~~text
SporSalonuProjesi.sln
~~~

### 3. Restore packages

~~~bash
dotnet restore
~~~

### 4. Configure database connection

Open:

~~~text
SporSalonuProjesi/appsettings.json
~~~

Update the connection string:

~~~json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=GymDb;Integrated Security=True;TrustServerCertificate=True"
  }
}
~~~

### 5. Configure OpenAI API key

The project contains an OpenAI configuration section.  
For security, do not push real API keys to GitHub.

Recommended local setup:

~~~bash
dotnet user-secrets init --project SporSalonuProjesi
dotnet user-secrets set "OpenAI:ApiKey" "YOUR_OPENAI_API_KEY" --project SporSalonuProjesi
~~~

### 6. Apply database migrations

~~~bash
dotnet ef database update --project SporSalonuProjesi
~~~

### 7. Run the application

~~~bash
dotnet run --project SporSalonuProjesi
~~~

---

## 🔐 Security Notes

- Do not commit real API keys.
- Do not commit real database passwords.
- Keep `.vs/`, `bin/`, and `obj/` ignored.
- Use environment variables or user secrets for sensitive values.
- Review Identity roles and permissions before production deployment.

---

## 🤖 AI Recommendation Feature

The project includes an AI recommendation module through the following files:

~~~text
IAIRecommendationService.cs
OpenAIRecommendationService.cs
AIRecommendationController.cs
~~~

This structure separates AI logic from controllers and keeps the project easier to maintain.

---

## 📸 Screenshots

Add screenshots here after running the project:

~~~text
docs/screenshots/home.png
docs/screenshots/trainers.png
docs/screenshots/appointments.png
docs/screenshots/admin.png
~~~

Example:

~~~markdown
![Home Page](docs/screenshots/home.png)
~~~

---

## 🧭 Future Improvements

- [ ] Improve admin dashboard UI
- [ ] Add role-based authorization
- [ ] Add trainer schedule management
- [ ] Add membership/payment module
- [ ] Add unit tests
- [ ] Add deployment guide
- [ ] Add Docker support
- [ ] Add screenshots and demo video

---

## 👨‍💻 Author

**Haithm Ba Auozar**

GitHub: [@baauozar](https://github.com/baauozar)

---

## 📄 License

This project is licensed under the MIT License.
