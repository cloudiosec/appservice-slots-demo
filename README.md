# CloudSec: App Service Slots Demo

A small, hands-on DevOps project that shows how **one GitHub repository** can build and release **one web app** to **three Azure App Service environments** (dev, qa and production), with no manual deployments and no stored passwords.

## Objective

The goal of this repo is to demonstrate a complete, realistic release flow that you can run and explain end to end:

- **Continuous deployment:** every push to a branch builds the app and deploys it automatically.
- **Environment separation:** each branch maps to its own App Service deployment slot.
- **Safe promotion:** a tested build is promoted to production by swapping slots, so there is no rebuild and no downtime.
- **Passwordless security:** GitHub signs in to Azure with OpenID Connect (OIDC) and a managed identity, so no secrets or publish profiles are stored in the repo.

It is built as a learning and practice project for Azure DevOps and DevSecOps skills (AZ-400 topics).

## How it works

```mermaid
flowchart LR
    A[Push to branch] --> B[GitHub Actions: build and publish .NET app]
    B --> C{Which branch?}
    C -->|dev| D[Dev slot]
    C -->|qa| E[QA slot]
    C -->|main| F[Production]
    E -. swap .-> F
```

| Branch | Deploys to | Purpose |
|--------|------------|---------|
| `dev`  | `dev` slot | Try new changes first |
| `qa`   | `qa` slot | Test before release |
| `main` | Production | Live version |

1. A developer pushes code to `dev`, `qa` or `main`.
2. GitHub Actions restores, builds and publishes the .NET app on a Windows runner.
3. The workflow signs in to Azure through OIDC, using a user-assigned managed identity, and deploys the package to that branch's slot.
4. When a build in QA looks good, it is promoted by using **Deployment slots → Swap** in the Azure portal.

## What you will see when you open the site

The app shows which slot is serving the page. A coloured badge reads **DEV**, **QA** or **PRODUCTION**, and the page also shows the host name and the build version, such as `1.0.12 (a1b2c3d)`. The slot is worked out from the host name, so it stays correct after a swap. The page design differs per branch on purpose, so you can see at a glance which version is running where.

There is also a `/health` endpoint that returns the status, slot, host and version as JSON.

## Tech stack

- **Application:** ASP.NET Core minimal API on .NET 10
- **Hosting:** Azure App Service (Windows) with deployment slots
- **CI/CD:** GitHub Actions
- **Authentication:** OIDC with a user-assigned managed identity (no stored secrets)

## Repository structure

```
.
├── app/
│   ├── HelloApp.csproj      # .NET 10 web project
│   └── Program.cs           # The whole web app (pages and /health)
├── .github/
│   └── workflows/           # Build and deploy workflow for each branch
└── README.md
```

## Run it locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
cd app
dotnet run
```

Open the URL shown in the terminal. Locally the badge reads **LOCAL**, because there is no App Service host name.

## Set up your own copy

1. Create an Azure App Service (Windows, .NET 10) with `dev` and `qa` deployment slots.
2. Fork this repo and create the `dev` and `qa` branches.
3. In the Azure portal, open **Deployment Center** for each slot and for the production app. Choose GitHub, your repo, the matching branch and **User-assigned identity**, then Save. Azure creates the workflow file and the repository secrets for you.
4. In each generated workflow, point the build and publish steps at `app/HelloApp.csproj`.
5. Push to a branch and watch the **Actions** tab.

If login fails with an error such as `AADSTS700213`, the managed identity needs a federated credential that matches the branch.

## Contributors

- [Muktar Mohamed](https://www.linkedin.com/in/muktar-mo/)