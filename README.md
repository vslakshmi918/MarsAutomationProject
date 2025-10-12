# Mars Automation Project

## Overview
This repository contains the **Mars Automation Project** — an automation test framework for the Project Mars web application. 
The framework is implemented in **.NET 8**, uses **Reqnroll** for BDD, **Selenium WebDriver** for browser automation, and **NUnit** as the test runner.
The solution demonstrates a professional QA automation structure: Page Object Model (POM), Hooks, feature files (.feature), step definitions, configuration, reporting and WebDriver management.

---

## What is there in this project
- **Feature files (BDD)**: 4 feature flows under `Features/` (Language, Skills, Signup, SignIn).
- **Step definition classes**: `Steps/` contains step implementations for each feature.
- **Page Objects**: `Pages/` contains page classes (LanguagePage, SkillsPage, SignupPage, SignInPage).
- **Hooks**: `Hooks/Hooks.cs` implements WebDriver setup/teardown and test lifecycle logic.
- **Configuration**: `settings.json` controls Browser type, headless option, timeouts, report path and base URL.
- **Packages**: project references include Selenium.WebDriver, WebDriverManager, Reqnroll, ExtentReports, DotNetSeleniumExtras.WaitHelpers, and others (see .csproj).
- **Branching**: Git branches exist for `main`, `develop`, and feature branches `feature/language-test`, `feature/signup-test`, `feature/signin-test`, `feature/skills-test`, and a `bugfix` branch.
- **Test reporting**: ExtentReports is referenced and settings.json includes `Report.Path` (`TestReport.html`).

---

## Project structure (actual)
```
MarsAutomationProject/
├─ MarsAutomationProject.sln
├─ MarsAutomationProject.csproj
├─ Features/
│  ├─ Language.feature
│  ├─ Skills.feature
│  ├─ Signup.feature
│  └─ SignIn.feature
├─ Steps/
│  ├─ LanguageSteps.cs
│  ├─ SkillsSteps.cs
│  ├─ SignupSteps.cs
│  └─ SignInStep.cs
├─ Pages/
│  ├─ LanguagePage.cs
│  ├─ SkillsPage.cs
│  ├─ SignupPage.cs
│  └─ SignInPage.cs
├─ Hooks/
│  └─ Hooks.cs
├─ settings.json
├─ reqnroll.json
└─ README_GENERATED.md  (this file)
```

---

## Important files & configuration
- **settings.json** (located at project root)

Example values (found in repo):
```json
{
  "Browser": {
    "Type": "Chrome",
    "Headless": true,
    "TimeoutSeconds": 30
  },
  "Report": {
    "Path": "TestReport.html",
    "Title": "Test Automation Report"
  },
  "Environment": {
    "BaseUrl": "http://the-internet.herokuapp.com"
  }
}
```

- **reqnroll.json** controls Reqnroll execution and parallel settings (parallelExecution.enabled = true).

- **MarsAutomationProject.csproj** references notable NuGet packages:
  - Selenium.WebDriver
  - WebDriverManager (automatically downloads correct browser driver)
  - Reqnroll
  - DotNetSeleniumExtras.WaitHelpers
  - ExtentReports
  - NUnit & test SDK packages
  - coverlet.collector (for coverage)

---

## How to run the tests (locally)

### Prerequisites
- .NET 8 SDK installed
- Visual Studio 2022 (recommended) or `dotnet` CLI
- Google Chrome browser (if using Chrome in settings)
- Internet access for WebDriverManager to download drivers (first run)

### Run from command-line
```bash
git clone <your-repo-url>
cd MarsAutomationProject/MarsAutomationProject
dotnet restore
dotnet test
```
`dotnet test` will execute the Reqnroll/NUnit tests. The framework uses **WebDriverManager**, so you don't need to manually download ChromeDriver. Tests will run according to `settings.json` (for example headless mode).

### Run from Visual Studio
- Open `MarsAutomationProject.sln` in Visual Studio.
- Build solution (Ctrl+Shift+B).
- Open Test Explorer and run tests or run the suite using Reqnroll runner integration.

---

## Key implementation details (based on source)

### Hooks (Hooks/Hooks.cs)
- Centralizes WebDriver initialization and cleanup using `[BeforeScenario]` and `[AfterScenario]` attributes.
- Uses WebDriverManager to download and setup the appropriate browser driver.
- Respects `settings.json` values like `Headless` and `TimeoutSeconds`.

### Page Objects (Pages/*.cs)
- `LanguagePage`, `SkillsPage`, `SignupPage`, `SignInPage` contain UI locators and methods such as `AddLanguage`, `IsLanguageListed`, `AddSkill`, `IsSkillListed`, `SignUp`, `SignIn`.
- Methods follow single-responsibility and are used by step definitions to keep tests readable and small (<40 lines per method where possible).

### Step Definitions (Steps/*.cs)
- Each feature has corresponding step definition class that maps Gherkin steps to POM methods and asserts expected outcomes using NUnit assertions.
- Assertions are descriptive (e.g., `Assert.That(IsLanguageListed(...), Is.True, "message")`).

### Examples (extracted)
**Feature snippet** (`Features/Language.feature`):
```gherkin
Feature: Manage Languages
  Background:
    Given I navigate to the login page
    And I login with email "subhavangalapudi@gmail.com" and password "Subha1982"
    And I am on the Home page

  Scenario: Add a single language
    When I click on the Add New button
    And I enter "Spanish" as the language name and "Basic" as the language level
    And I click on the Add button
    Then the language "Spanish" with level "Basic" should be listed in my languages
```

**Hook snippet** (`Hooks/Hooks.cs`) (simplified):
```csharp
[BeforeScenario]
public void BeforeScenario()
{
    // WebDriverManager setup and ChromeDriver instantiation
    // Navigate to base URL from settings.json
}

[AfterScenario]
public void AfterScenario()
{
    driver.Quit();
}
```

---

## Recommendations & Next steps (optional)
- Update `settings.json` `Environment.BaseUrl` to the local Project Mars URL when testing your local instance (for example `http://localhost:5003`) if you plan to run against local app.
- Add README badges (build status, tests) when CI is configured.
- Add contribution guidelines and PR template for consistent pull requests.
- If you want test reports saved per run, configure ExtentReports path and persist results under a `Reports/` folder.

---

