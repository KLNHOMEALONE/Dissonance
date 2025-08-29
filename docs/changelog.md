## [2025-08-29] - Test App UI and Authentication

### Added

- Created a new Blazor WebAssembly test app `Dissonance.TestApp`.
- Configured the test app for authentication with the `Dissonance.Auth` service.
- Created a welcome page with "Login" and "Register" buttons.
- Styled the login and register pages with a Facebook-like theme.

### Changed

- Removed the default pages from the test app.

## [2025-08-29] - Initial Project Creation

### Added

- Created the `Dissonance.Auth` project.
- Set up the basic project structure with `Controllers`, `Data`, `Repositories`, and `Views`.
- Added initial dependencies for ASP.NET Core, Entity Framework Core, and OpenIddict.
- Created `ApplicationDbContext` for data access.
- Implemented a generic repository and unit of work pattern.
- Added basic controllers for `Account`, `Authorization`, and `Home`.
- Created initial views for `Login` and `Home`.
