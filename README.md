# Student Portal – ASP.NET Core Web API (ADO.NET) + AngularJS

Full-stack Windows web app: **ASP.NET Core Web API + ADO.NET + SQL Server + AngularJS**, JWT auth,
role-based authorization (Student = read, Teacher = full CRUD), xUnit + Moq backend tests,
Jasmine + Karma frontend tests, **Swagger API documentation**, deployed locally on **IIS Express**.
The UI is a dashboard-style design (sidebar, top bar, cards).

## Project layout
```
StudentPortal/
├── database/schema.sql                      SQL Server tables, stored procedure, sample data
├── backend/
│   ├── StudentPortal.Api/                   ASP.NET Core Web API (also hosts the AngularJS UI in wwwroot)
│   │   ├── Controllers/  AuthController, CoursesController
│   │   ├── Data/         ICourseRepository/CourseRepository, IUserRepository/UserRepository  (ADO.NET DAL)
│   │   ├── Models/       Course, User, DTOs, Designations
│   │   ├── Services/     PasswordHasher (PBKDF2), TokenService (JWT)
│   │   ├── Swagger/      SecurityRequirementsOperationFilter (padlock + 401/403 docs in Swagger)
│   │   ├── wwwroot/      index.html, css/site.css, img/*.svg, views/*.html (login, register, dashboard, courses),
│   │   │                 js/app.js, js/core/*.js  (AngularJS)
│   │   ├── appsettings.json   connection string + JWT settings
│   │   └── Program.cs
│   └── StudentPortal.Tests/                 xUnit + Moq tests
└── frontend/                                Jasmine + Karma test tooling (package.json, karma.conf.js, tests/*.spec.js)
```

## 1. Prerequisites (install once)
| Tool | Notes |
|------|-------|
| Visual Studio Community | Workload: **ASP.NET and web development** (includes IIS Express + SQL Server LocalDB) |
| .NET SDK matching `TargetFramework` | Project targets `net10.0`. On VS 2022 / .NET 8 SDK, change `net10.0` → `net8.0` in both `.csproj` files and `10.0.*` → `8.0.*` for the JwtBearer package |
| SQL Server (LocalDB is fine) + SSMS | `sqlcmd` comes with SQL Server tools |
| Node.js LTS + Google Chrome | For Karma/Jasmine tests |
| Git + GitHub account | Source control |
| ASP.NET Core Hosting Bundle | Only needed if you run the published app with standalone `iisexpress.exe` |

Verify:
```bash
dotnet --version
node --version
git --version
sqlcmd -?
```

## 2. Create the database
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -i database\schema.sql
```
(Or open `database/schema.sql` in SSMS, connect to `(localdb)\MSSQLLocalDB`, and press **F5**.)

Using full SQL Server instead of LocalDB? Edit `ConnectionStrings:DefaultConnection` in
`backend/StudentPortal.Api/appsettings.json`.

## 3. Create the solution file (one-time) and build
```bash
cd backend
dotnet new sln -n StudentPortal
dotnet sln add StudentPortal.Api/StudentPortal.Api.csproj
dotnet sln add StudentPortal.Tests/StudentPortal.Tests.csproj
dotnet restore
dotnet build
```
Open `backend/StudentPortal.sln` in Visual Studio if you prefer the IDE.

## 4. Run the backend unit tests (xUnit + Moq)
```bash
cd backend
dotnet test
```
Or in Visual Studio: **Test → Test Explorer → Run All**.

## 5. Run the frontend unit tests (Jasmine + Karma)
```bash
cd frontend
npm install
npm test
```
If Karma can't find Chrome: `set CHROME_BIN=C:\Program Files\Google\Chrome\Application\chrome.exe`

## 6. Run the app locally
**A. Visual Studio + IIS Express (assignment requirement)**
1. Open `StudentPortal.sln`, set `StudentPortal.Api` as startup project.
2. Pick the **IIS Express** profile in the run dropdown and press **F5**.
3. Browser opens the app (default `http://localhost:5080/index.html`; VS may assign its own port).

**B. Terminal (Kestrel, quick check)**
```bash
cd backend/StudentPortal.Api
dotnet run --launch-profile http
```
Open http://localhost:5080

**Try it:** Register one *Teacher* and one *Student* account → log in as each.
Teacher sees Add/Edit/Delete; Student sees a read-only table.

## 7. Deploy to IIS Express (publish + host)
```bash
cd backend/StudentPortal.Api
dotnet publish -c Release -o C:\StudentPortalPublish
"C:\Program Files\IIS Express\iisexpress.exe" /path:C:\StudentPortalPublish /port:8080
```
Open http://localhost:8080 . Run the tests again (`dotnet test`, `npm test`) before every deployment (regression testing).

## 8. Source control (Git + GitHub)
```bash
cd StudentPortal
git init
git add .
git commit -m "Initial commit: Student Portal"
git branch -M main
git remote add origin https://github.com/<your-username>/StudentPortal.git
git push -u origin main
```
Day-to-day check-in / check-out:
```bash
git pull                              # get latest
git checkout -b feature/my-change     # start work
git add . && git commit -m "Describe change"
git push -u origin feature/my-change  # check in, then open a Pull Request on GitHub
git checkout main && git pull         # check out the merged result
```

## 9. REST API
| Method | Route | Access |
|--------|-------|--------|
| POST | `/api/auth/register` | Anonymous (name, dateOfBirth, designation, email, password) |
| POST | `/api/auth/login` | Anonymous → `{ token, name, email, role }` |
| GET | `/api/courses`, `/api/courses/{id}` | Student + Teacher |
| POST | `/api/courses` | Teacher |
| PUT | `/api/courses/{id}` | Teacher |
| DELETE | `/api/courses/{id}` | Teacher |

## 9b. Swagger (API documentation + testing)
Swagger UI is available while the app is running at **`/swagger`**:
* `http://localhost:5080/swagger` (Kestrel / `dotnet run`) or `http://localhost:8080/swagger` (IIS Express publish), or use the **API Docs** link in the app's sidebar.
* Or start it directly: `dotnet run --launch-profile Swagger`.

Try the protected endpoints (JWT + roles work exactly as before):
1. Expand **POST /api/auth/register**, click **Try it out**, register a Teacher and a Student (`"designation": "Teacher"` / `"Student"`).
2. Expand **POST /api/auth/login**, log in, and **copy the `token`** from the response.
3. Click **Authorize** (top right), paste the token (just the token, no word "Bearer"), click **Authorize**, then **Close**.
4. Call **GET /api/courses** - works for both roles. Call **POST / PUT / DELETE** with the Teacher token - works.
   Repeat with the **Student** token - Swagger shows **403 Forbidden**. With no token - **401 Unauthorized**.

Swagger is documentation only: it does not change authentication or authorization. The endpoint descriptions come from the XML comments
on the controllers (`GenerateDocumentationFile` is enabled in `StudentPortal.Api.csproj`; package `Swashbuckle.AspNetCore` 6.9.0).

## 10. Requirement checklist
| Requirement | Where |
|-------------|-------|
| ADO.NET (SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter+DataSet), parameterized queries, stored proc, no ORM | `Data/CourseRepository.cs`, `Data/UserRepository.cs`, `database/schema.sql` |
| Connection string in appsettings.json, injected via configuration | `appsettings.json`, repository constructors |
| Dedicated DAL / Repository | `Data/` |
| JWT authentication, hashed passwords | `Services/TokenService.cs`, `Services/PasswordHasher.cs`, `Program.cs` |
| Role-based authorization (Student read, Teacher CRUD) | `[Authorize(Roles = "Teacher")]` in `CoursesController`; `vm.isTeacher` + `ng-if` in `courses.html` |
| Registration: Name, DOB, Designation, Email, Password | `AuthController.Register`, `views/register.html`, `schema.sql` |
| AngularJS, `$http`, HTTP interceptor sending JWT | `wwwroot/js/core/*.js` |
| Swagger / OpenAPI with JWT "Authorize" button | `Program.cs`, `Swagger/`, section 9b |
| Dashboard-style UI (sidebar, top bar, cards, role-based controls) | `wwwroot/index.html`, `css/site.css`, `views/dashboard.html`, `views/courses.html` |
| xUnit + Moq, AAA pattern, ≥5 tests (valid, edge, SqlException) | `StudentPortal.Tests/` (≈35 test cases) |
| Jasmine + Karma, ≥2 services/controllers, `$httpBackend`, success/error/role-based UI | `frontend/tests/*.spec.js` |
| IIS Express deployment | `launchSettings.json`, section 7 |
| Git + GitHub | section 8 |

## Production notes
* Replace `Jwt:Key` (≥32 random chars) – keep it out of Git, e.g. `dotnet user-secrets set "Jwt:Key" "<secret>"`.
* Use HTTPS outside local development.
