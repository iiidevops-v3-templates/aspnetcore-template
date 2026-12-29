# ASP.NET Core project

[繁體中文](README.zh-TW.md)

A small [ASP.NET Core](https://learn.microsoft.com/aspnet/core/) project to start from. It has an MVC page, an example
API endpoint, a health check, tests and a Dockerfile. It runs as it is: there is nothing to fill in first.

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). A newer SDK alone can build the project,
but not run it.

```bash
dotnet run --project src/App
```

- <http://localhost:8080/>: the example page
- <http://localhost:8080/hello?name=Amy>: the example API endpoint
- <http://localhost:8080/health>: the health check

In Visual Studio, open `App.sln`. .NET 10 needs Visual Studio 2026 (18.0) or newer.

## Develop

| To | Do |
|---|---|
| Change the page | Edit `src/App/Views/Home/Index.cshtml` and `src/App/Controllers/HomeController.cs` |
| Add an API endpoint | Edit `src/App/Program.cs`; `/hello` is only an example |
| Run the tests | `dotnet test App.sln` |
| Add a package | `dotnet add src/App package <package>` |
| Add a project | `dotnet sln App.sln add <project>`. Put test projects in `tests/`, or the CI job cannot run them |

## Run it in a container

```bash
docker build -t aspnetcore-app .
docker run --rm -p 8080:8080 aspnetcore-app
```

The container does not run as root. Its health check calls `/health`, so change the `Dockerfile` if you move that
endpoint. The image is built from `src/App` alone: when that project uses another one, copy it in the `Dockerfile` too.

## CI/CD on III DevOps

This template needs III DevOps 0.5.0 or newer. On an older one the pipeline cannot start: remove the line with
`plugin-ci` from `.gitlab-ci.yml`.

| File | What it is for |
|---|---|
| `.jobs/test.gitlab-ci.yml` | Runs the tests on every push. Add your own jobs in `.jobs/` too |
| `.gitlab-ci.yml` | Brings in the jobs of the platform and its scans. **Reset GitLab CI** puts it back to the platform's version |
| `iiidevops/` | Belongs to the platform; leave it in place |

Scans such as SonarQube and Semgrep are switched on under **Pipeline Settings** on the platform, not in these
files.

The tests start together with the scans, and your build and deploy jobs come after them. **When a test fails, nothing is
built or deployed.** From III DevOps 0.6.0 on, a scan that goes wrong is only a warning. In earlier versions some of
them stop the pipeline, and nothing is built or deployed.

The SonarQube scan is the exception: it waits for the tests and reads their coverage, so it does not run when a test
fails. It finds them by the job's name, so keep `sonarqube::coverage`. The job also runs without that scan. Before III
DevOps 0.6.0, the scan does not wait and shows 0% coverage.

## Moving from .NET Framework 4.x

The CI jobs run in Linux containers, where .NET Framework cannot be built. What that means for each job:

| Job | With .NET Framework 4.x | After the move |
|---|---|---|
| Tests | Cannot run | Work with the `sonarqube::coverage` job of this template: MSTest, NUnit and xUnit |
| SonarQube | Stops when any `.csproj` or `.vbproj` in the repository targets 4.x | Works once every project is moved |
| Semgrep | Works on the `.cs` files, as it does not build them. It does not check `.vb` and `.aspx` files | The same |

So Semgrep can be switched on before the move, and SonarQube after it. When you move the code:

- **Move or remove every project.** One project left on `v4.8` or `net48` stops the SonarQube scan of all of them.
- **Put your test projects in `tests/`.** They can stay on MSTest, NUnit or xUnit 2: `tests/Directory.Build.props` gives each
  the package that writes the report for the CI job. Projects that run on Microsoft.Testing.Platform do not work with
  the job; with xUnit v3, use the package `xunit.v3.mtp-off`, as `tests/App.Tests` does. To show in the
  coverage, a test project also needs the package `coverlet.collector`.
- **Replace what ASP.NET Core does not have**, such as `System.Web`, Web Forms (`.aspx`) and `Global.asax`. Microsoft's
  [migration guide](https://learn.microsoft.com/aspnet/core/migration/fx-to-core/) goes through it.
- **Keep the solution in the root directory, as an `.sln` file.** Not every version of the platform's SonarQube scan finds
  an `.slnx` file.
- **If the solution is elsewhere**, for example in `app/Web/`, tell the scan where. Add this to a file in `.jobs/`, and
  change the path in `.jobs/test.gitlab-ci.yml` too:

  ```yaml
  variables:
    DOTNET_PROJECT_ROOT: app/Web
  ```

- **If the scan needs something before it builds**, such as a private NuGet source, put the commands in
  `iiidevops/sonarqube/setup.sh`.

## License

The template is under the [MIT License](LICENSE); how to license the code you add is up to you.
