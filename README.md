# Thalassemia Patient Management — Backend API

ASP.NET Core Web API that stores and serves the medical records of patients with thalassemia and sickle-cell disease: diagnosis, transfusions, chelation therapy, hospitalizations, complications and follow-up visits.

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

## Author

**Mohamed Yassine Abidi** — [GitHub](https://github.com/Yacineeeen) · [LinkedIn](https://www.linkedin.com/in/mohamed-yassine-abidi/)
