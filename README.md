<div align="center">

# Thalassemia Patient Management — Backend API

ASP.NET Core Web API that stores and serves the medical records of patients with thalassemia and sickle-cell disease: diagnosis, transfusions, chelation therapy, hospitalizations, complications and follow-up visits.

<img src="https://img.shields.io/badge/Internship-Extech_Clouds_2024-14B8A6?style=flat-square" alt="Internship · Extech Clouds 2024"> <img src="https://img.shields.io/badge/C%23-0B2233?style=flat-square" alt="C#"> <img src="https://img.shields.io/badge/ASP.NET_Core-0B2233?style=flat-square&logo=dotnet&logoColor=5EEAD4" alt="ASP.NET Core"> <img src="https://img.shields.io/badge/EF_Core-0B2233?style=flat-square" alt="EF Core"> <img src="https://img.shields.io/badge/SQL_Server-0B2233?style=flat-square&logo=microsoftsqlserver&logoColor=5EEAD4" alt="SQL Server">

[Demo](#-demo) · [Features](#features) · [Tech stack](#tech-stack) · [Run it locally](#run-it-locally)

</div>

<p align="center"><img src="https://capsule-render.vercel.app/api?type=rect&color=0:06131F,50:14B8A6,100:34D399&height=3&section=header" width="100%" alt=""></p>

## 🎬 Demo

> 📸 Screenshots and a demo video are on the way.

<!-- ✏️ TO ADD from "Projects Github": 2–3 screenshots (docs/screenshots/), demo video or live link -->

Built during my software internship at **Extech Clouds** (Jun – Jul 2024). Frontend: [thalessemia_Frontend_mytaskk](https://github.com/Yacineeeen/thalessemia_Frontend_mytaskk).

## Features

- REST endpoints for patients and their clinical history: diagnosis, transfusion therapy and transfusion card, chelation (current and over 12 months), hydroxyurea, splenectomy, bone-marrow transplant, stroke risk factors, thrombophilia work-up, hospitalizations since last visit
- 74 Entity Framework Core models covering complications, periodic check-ups (monthly to yearly), prescriptions and visits
- Users and roles

## Tech stack

C# · .NET 8 · ASP.NET Core Web API · Entity Framework Core 8 · SQL Server Express

## Run it locally

```bash
# set ConnectionStrings:DefaultConnection in appsettings.json to your SQL Server instance
dotnet restore
dotnet run
```

Sample requests are in `ThalasemiaBackEnd.http`.

> ✏️ **To fill in:** how the database is created (migration or SQL script) and a screenshot of the Swagger page.

<p align="center"><img src="https://capsule-render.vercel.app/api?type=rect&color=0:06131F,50:14B8A6,100:34D399&height=3&section=header" width="100%" alt=""></p>

<div align="center">

**Mohamed Yassine Abidi** — Data Science & AI Engineering student at ESPRIT

<a href="https://github.com/Yacineeeen"><img src="https://img.shields.io/badge/More_projects-0B2233?style=for-the-badge&logo=github&logoColor=5EEAD4" alt="More projects"></a>
<a href="https://www.linkedin.com/in/mohamed-yassine-abidi/"><img src="https://img.shields.io/badge/LinkedIn-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white" alt="LinkedIn"></a>

</div>
