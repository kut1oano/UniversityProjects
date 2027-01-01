<h1 align="center">Kutloano Toti</h1>

<p align="center">
  <img src="https://img.shields.io/badge/Full--Stack%20Development%2C%20Information%20Systems%20%26%20AI-0A0A0A?style=for-the-badge" alt="Full-Stack Development, Information Systems & AI">
</p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-0A0A0A?style=flat-square" alt="C#">
  <img src="https://img.shields.io/badge/ASP.NET%20Core%20MVC-0A0A0A?style=flat-square&logo=dotnet&logoColor=E5EE4E" alt="ASP.NET Core MVC">
  <img src="https://img.shields.io/badge/Entity%20Framework%20Core-0A0A0A?style=flat-square" alt="Entity Framework Core">
  <img src="https://img.shields.io/badge/SQL%20Server-0A0A0A?style=flat-square" alt="SQL Server">
  <img src="https://img.shields.io/badge/JavaScript-0A0A0A?style=flat-square&logo=javascript&logoColor=E5EE4E" alt="JavaScript">
  <img src="https://img.shields.io/badge/jQuery-0A0A0A?style=flat-square&logo=jquery&logoColor=E5EE4E" alt="jQuery">
  <img src="https://img.shields.io/badge/Bootstrap-0A0A0A?style=flat-square&logo=bootstrap&logoColor=E5EE4E" alt="Bootstrap">
  <img src="https://img.shields.io/badge/Python-0A0A0A?style=flat-square&logo=python&logoColor=E5EE4E" alt="Python">
  <img src="https://img.shields.io/badge/R-0A0A0A?style=flat-square&logo=r&logoColor=E5EE4E" alt="R">
  <img src="https://img.shields.io/badge/Power%20BI-0A0A0A?style=flat-square" alt="Power BI">
  <img src="https://img.shields.io/badge/Git%20%26%20GitHub-0A0A0A?style=flat-square&logo=github&logoColor=E5EE4E" alt="Git & GitHub">
</p>

I build full-stack web applications and practical AI-assisted workflows. This repository collects my **INF 272 (Advanced Programming)** practicals and major assignments from my BCom specialising in Information Systems at the University of Pretoria—progressing from responsive MVC interfaces and jQuery DOM manipulation to SQL Server-backed apps with Entity Framework Core, LINQ, AJAX, and Excel reporting.

<br>

## Featured projects

### Campus Event Management System
**Full-stack ASP.NET Core MVC web app for managing campus events**

<p>
  <img src="https://img.shields.io/badge/mark-93%25-E5EE4E?style=for-the-badge&labelColor=0A0A0A" alt="Mark: 93%">
  <img src="https://img.shields.io/badge/stack-ASP.NET%20Core%20MVC-ECBDD8?style=for-the-badge&labelColor=0A0A0A" alt="Stack: ASP.NET Core MVC">
  <img src="https://img.shields.io/badge/focus-CRUD%20%26%20RWD-ECBDD8?style=for-the-badge&labelColor=0A0A0A" alt="Focus: CRUD & RWD">
</p>

Built an end-to-end event management web application with consistent navigation in `_Layout.cshtml`, strongly typed Razor views (`IEnumerable` models), responsive Bootstrap tables (`table-striped` wrapped in `table-responsive`), and mobile hamburger navigation via `navbar-toggler`. Implemented full Create, Read, Update, and Delete workflows strictly within the module's Lecture 1–7 boundaries (no external front-end frameworks, Fetch API, or ORM).

**Design takeaway:** tagging each row's **Edit** and **Delete** buttons with `data-id` attributes kept jQuery DOM targeting simple and predictable while maintaining clean separation across the MVC layers.

`C#` `ASP.NET Core MVC` `Razor` `Bootstrap` `jQuery` `RWD`

**[View the project](./Assignment%201%20(CEMS)/u24892272_A01)**

<br>

### FoodBridge
**Database-backed surplus food listing and claiming platform**

<p>
  <img src="https://img.shields.io/badge/mark-73%25-E5EE4E?style=for-the-badge&labelColor=0A0A0A" alt="Mark: 73%">
  <img src="https://img.shields.io/badge/data%20layer-EF%20Core%20%2B%20SQL%20Server-ECBDD8?style=for-the-badge&labelColor=0A0A0A" alt="Data layer: EF Core + SQL Server">
  <img src="https://img.shields.io/badge/constraint-Zero%20AJAX-ECBDD8?style=for-the-badge&labelColor=0A0A0A" alt="Constraint: Zero AJAX">
</p>

Engineered a SQL Server-backed ASP.NET Core MVC application to list, filter, and claim surplus food items. Designed `ListingsViewModel` and `ClaimViewModel` to coordinate multiple lists per view, dynamic `IQueryable` / LINQ `.Where()` filtering in `FoodItemController`, Base64 image rendering directly from the database inside a Bootstrap card grid, and Entity Framework Core updates via `_context.SaveChanges()`.

**Design takeaway:** because AJAX was outside the permitted assignment scope, both interactive features were built client-side with pure jQuery DOM manipulation—injecting `ItemTypes` from Razor into a JavaScript array for cascading Category → Item Type dropdowns, and storing phone numbers in `data-phone` option attributes for instant lookup on the Claim screen.

`C#` `ASP.NET Core MVC` `Entity Framework Core` `LINQ` `SQL Server` `ViewModels` `jQuery`

**[View the project](./Assignment%202%20(FoodBridge)/u24892272_HW02)**

<br>

## Practical assignments

| Folder | What it covers | Key tech / concepts |
| ------ | -------------- | ------------------- |
| **[Practical 1](./Practical%201/StudentRegistrationMVC)** | Student registration MVC web app (`StudentController` & `Student` model) | ASP.NET Core MVC, C#, Razor |
| **[Practical 2](./Practical%202/StudyGroupWebsite)** | Multi-page study group site with individual member HTML pages and MVC controllers | HTML/CSS, MVC, Controllers |
| **[Practical 3](./Practical%203/S1L05_RWD_Lecture_Code)** | Responsive Web Design exercise | HTML, CSS, Bootstrap, RWD |
| **[Practical 4](./Practical%204/u24892272_INF272_Prac_4)** | JavaScript and Responsive Web Design demo (`JavaScriptRWDDemo`) | JavaScript, RWD, Bootstrap |
| **[Practical 5](./Practical%205/u24892272_INF272_Prac_5)** | Customer Management MVC page using jQuery and browser `localStorage` to validate, add, load, and delete records without refreshing | ASP.NET Core MVC (.NET 8), jQuery, `localStorage`, DOM manipulation, Validation |
| **[Practical 6](./Practical%206/u24892272_INF272_Prac6)** | In-memory library book collection (`List<Book>`) queried with LINQ to filter by genre, sort by rating, and compute count and max values | C#, LINQ, `List<T>`, `Where()`, `OrderByDescending()`, `Count()`, `Max()` |
| **[Practical 7](./Practical%207/u24892272_INF272_Prac7)** | Database-backed student repository connected to SQL Server (`Practical_7_Db`) | C#, SQL Server, Repository pattern |
| **[Practical 8](./Practical%208/u24892272_INF272_Prac8)** | Hospital Equipment Maintenance System backed by SQL Server (`EnsureCreated()`), demonstrating LINQ queries plus Eager, Explicit, and Lazy Loading | ASP.NET Core MVC, C#, EF Core, LINQ, SQL Server, EF Core Proxies, Eager/Explicit/Lazy Loading |
| **[Practical 9](./Practical%209/u24892272_Prac09)** | Asynchronously loads a product table from a JSON endpoint without refreshing, plus `.xlsx` import and export | JSON, jQuery AJAX, EPPlus (Excel) |

> **Running database projects locally:** Update the SQL Server `Data Source` inside `appsettings.json` (or `StudentRepository.cs` for Practical 7) to match your local SQL Express instance, and run the included `.sql` scripts (such as `App_Data/u24892272_HW02_DB.sql` in FoodBridge) before starting the app.

<br>

## Certifications & other work

- **AI Transcriber — Yenda (Mar–Aug 2026):** Transcribed client audio, reviewed AI-generated transcripts, and ran QA checks on the Verbit platform.
- **Sci-Enza Exhibit Improvement — JCP 201 (Feb–Oct 2026, 85%):** Built a permanent stand and repaired the buzzer on an interactive electrical steady-hand game exhibit.
- **Certifications:** AI Literacy & AI Fundamentals (IBM SkillsBuild).

`QA & AI Review` `IBM SkillsBuild` `Agentic AI Workflows` `DevOps (Git/GitHub)`

<br>

## About me

I'm a BCom specialising in Information Systems student at the University of Pretoria (Feb 2025 – Nov 2027), currently holding a **71.76% cumulative GPA** with **15 distinctions** across completed modules.

I'm working toward becoming a **Full-Stack Developer / AI Engineer**—and long-term, an **AI Solutions Architect**—with a strong interest in combining reliable web engineering with practical agentic AI workflows.

## Contact

South African Citizen · Pretoria, South Africa · Available for vacation work, internships, and part-time work.

[LinkedIn](https://www.linkedin.com/in/kutloano-toti-814258391/) | [GitHub](https://github.com/kut1oano) | [Email](mailto:Kutloano.toti@gmail.com)
