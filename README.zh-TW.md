# ASP.NET Core 專案

[English](README.md)

一個可以直接開始開發的 [ASP.NET Core](https://learn.microsoft.com/zh-tw/aspnet/core/) 小專案，包含 MVC 頁面、示範 API
端點、健康檢查、測試與 Dockerfile。建立後就能執行，不需要先填任何設定。

## 執行

需要先安裝 [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)。只安裝更新的 SDK 時可以建置，但無法執行。

```bash
dotnet run --project src/App
```

- <http://localhost:8080/>：示範頁面
- <http://localhost:8080/hello?name=Amy>：示範 API 端點
- <http://localhost:8080/health>：健康檢查

使用 Visual Studio 時，請開啟 `App.sln`。.NET 10 需要 Visual Studio 2026（18.0）以上。

## 開發

| 想做的事 | 做法 |
|---|---|
| 修改頁面 | 修改 `src/App/Views/Home/Index.cshtml` 與 `src/App/Controllers/HomeController.cs` |
| 新增 API 端點 | 修改 `src/App/Program.cs`，`/hello` 只是示範 |
| 執行測試 | `dotnet test App.sln` |
| 新增套件 | `dotnet add src/App package <套件>` |
| 新增專案 | `dotnet sln App.sln add <專案>`。測試專案請放在 `tests/`，否則 CI job 無法執行 |

## 用容器執行

```bash
docker build -t aspnetcore-app .
docker run --rm -p 8080:8080 aspnetcore-app
```

容器不使用 root 執行。容器的健康檢查會呼叫 `/health`，要改這個端點的路徑時，請一起修改 `Dockerfile`。
映像只用 `src/App` 建置，這個專案參考其他專案時，請在 `Dockerfile` 一起複製進去。

## III DevOps 的 CI/CD

這個範本需要 III DevOps 0.5.0 以上。較舊的版本無法啟動 pipeline，請刪掉 `.gitlab-ci.yml` 裡有 `plugin-ci` 的那一行。

| 檔案 | 用途 |
|---|---|
| `.jobs/test.gitlab-ci.yml` | 每次推送時執行測試。自己的 job 也請放在 `.jobs/` |
| `.gitlab-ci.yml` | 引入平台與各項掃描的 job。使用「**重設 GitLab CI**」會還原成平台的版本 |
| `iiidevops/` | 由平台使用，請保留 |

SonarQube、Semgrep 等掃描請在平台的「**Pipeline 設定**」開啟，不用修改這些檔案。

測試和掃描同時開始，建置與部署的 job 在它們之後才執行。**測試失敗時，不會建置，也不會部署**。從 III DevOps 0.6.0
起，掃描出錯只會顯示警告；更早的版本，有些掃描出錯會讓 pipeline 停下來，不會建置，也不會部署。

只有 SonarQube 掃描會等測試跑完，並讀取測試的覆蓋率，所以測試失敗時不會掃描。它用名稱尋找測試的 job，請保留
`sonarqube::coverage` 這個名稱。沒有開啟 SonarQube 時，這個 job 照樣執行。III DevOps 0.6.0 之前的版本，掃描不會等測試，覆蓋率會是 0%。

## 從 .NET Framework 4.x 遷移

CI job 在 Linux 容器裡執行，無法建置 .NET Framework。各項工作的差別如下：

| 工作 | .NET Framework 4.x | 遷移後 |
|---|---|---|
| 測試 | 無法執行 | 可以使用範本的 `sonarqube::coverage`，支援 MSTest、NUnit 與 xUnit |
| SonarQube | 儲存庫裡只要有一個 `.csproj` 或 `.vbproj` 以 4.x 為目標就會停止 | 所有專案都遷移後可以使用 |
| Semgrep | 不需要建置，可以掃描 `.cs` 檔；不檢查 `.vb` 與 `.aspx` 檔 | 相同 |

因此遷移前可以先開啟 Semgrep，遷移後再開啟 SonarQube。遷移時請注意：

- **所有專案都要遷移或移除。** 只要留下一個 `v4.8` 或 `net48` 的專案，整個 SonarQube 掃描就會停止。
- **測試專案請放在 `tests/`。** 可以繼續使用 MSTest、NUnit 或 xUnit 2，`tests/Directory.Build.props` 會替每個測試專案加上
  產生 CI 報告的套件。使用 Microsoft.Testing.Platform 執行的測試專案不適用這個 job；使用 xUnit v3 時，請和
  `tests/App.Tests` 一樣改用 `xunit.v3.mtp-off` 套件。要計入覆蓋率的測試專案，還需要 `coverlet.collector` 套件。
- **替換 ASP.NET Core 沒有的功能**，例如 `System.Web`、Web Forms（`.aspx`）與 `Global.asax`。做法請看 Microsoft 的
  [遷移指南](https://learn.microsoft.com/zh-tw/aspnet/core/migration/fx-to-core/)。
- **解決方案放在根目錄，並使用 `.sln` 檔。** 部分平台版本的 SonarQube 掃描找不到 `.slnx` 檔。
- **解決方案放在其他目錄時**，例如 `app/Web/`，要告訴掃描位置。請在 `.jobs/` 的檔案加入以下設定，並一起修改
  `.jobs/test.gitlab-ci.yml` 裡的路徑：

  ```yaml
  variables:
    DOTNET_PROJECT_ROOT: app/Web
  ```

- **掃描在建置前需要其他步驟時**，例如設定私有 NuGet 來源，請把指令寫在 `iiidevops/sonarqube/setup.sh`。

## 授權

範本採用 [MIT 授權](LICENSE)；您自己加上的程式要用什麼授權，由您決定。
