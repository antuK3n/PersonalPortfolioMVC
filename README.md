# Personal Portfolio MVC

A simple ASP.NET Core MVC personal portfolio website showcasing full stack development.

## Features

- Home page with hero section
- About page with personal information
- Projects showcase page
- Skills display with progress bars
- Contact form with validation

## Technologies Used

- ASP.NET Core 8.0 MVC
- C#
- Bootstrap 5
- Font Awesome
- HTML5/CSS3
- JavaScript

## Project Structure

```
PersonalPortfolio/
├── Controllers/
│   └── HomeController.cs
├── Models/
│   ├── Project.cs
│   ├── Skill.cs
│   ├── ContactMessage.cs
│   └── ErrorViewModel.cs
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml
│   │   ├── About.cshtml
│   │   ├── Projects.cshtml
│   │   ├── Skills.cshtml
│   │   ├── Contact.cshtml
│   │   └── Error.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       └── _ValidationScriptsPartial.cshtml
├── wwwroot/
│   ├── css/
│   │   └── site.css
│   └── js/
│       └── site.js
├── Program.cs
└── PersonalPortfolio.csproj
```

## How to Run

1. Make sure you have .NET 8.0 SDK installed
2. Clone the repository
3. Navigate to the project folder
4. Run `dotnet restore`
5. Run `dotnet run`
6. Open browser and go to `https://localhost:5001`
