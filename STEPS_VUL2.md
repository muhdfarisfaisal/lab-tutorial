# Vulnerability #2: Hard-Coded API Key - Complete Solution

## Overview

This document provides a complete step-by-step solution for separating secrets from source control using:

- **User Secrets** for local development
- **Environment-based injection** for production

## Root Cause

The API key is hard-coded in `SecurityDemoService.cs`:

```csharp
private const string ApiKey = "DEMO-SECRET-12345";
```

This creates these problems:

1. Secrets in source code
2. Secrets in Git history (permanent)
3. Secrets visible to anyone with repo access
4. No way to rotate without redeployment
5. Same secret across all environments

---

# PART 1: LOCAL DEVELOPMENT WITH USER SECRETS

## Step 1: Initialize User Secrets for Your Project

Open PowerShell in your workspace and run:

```powershell
cd C:\AI_SDLC_Labs\Lab02Api
dotnet user-secrets init
```

**What this does:**

- Creates a secrets configuration in a **system-protected location** (not your project folder)
- On Windows: `C:\Users\faris.faisal\AppData\Roaming\Microsoft\UserSecrets\<project-id>\secrets.json`
- Links the secrets to your project via a GUID in `.csproj` file

**Verify it worked:**

```powershell
dotnet user-secrets list
```

Should output: `No secrets configured for this application.`

---

## Step 2: Store Your Secret

Run this command to store the API key:

```powershell
dotnet user-secrets set "ApiKey" "DEMO-SECRET-12345"
```

**What this does:**

- Stores `ApiKey = "DEMO-SECRET-12345"` in the protected secrets file
- This file is **outside your project**, so it **cannot be committed to Git**

**Verify it worked:**

```powershell
dotnet user-secrets list
```

Should output:

```
ApiKey = DEMO-SECRET-12345
```

---

## Step 3: Verify Code Can Read It (Configuration Chain)

Your existing code currently reads from a hardcoded constant:

```csharp
public string GetApiKey()
{
    return ApiKey;  // Hardcoded const
}
```

When you update this to use `IConfiguration` (see implementation below), it will automatically pick up User Secrets.

ASP.NET Core's default configuration chain is (in priority order):

1. **User Secrets** (development only) ← Highest priority
2. **Environment variables**
3. **appsettings.json**
4. **appsettings.{Environment}.json**
5. **Hardcoded defaults** ← Lowest priority

**User Secrets override everything else** in development.

---

## Step 4: Clean Up Before Committing

Before you commit code changes, verify your `.gitignore` excludes secrets (it should by default).

The secrets are automatically excluded because they live in:

- Windows: `%APPDATA%\Microsoft\UserSecrets\`
- Linux/Mac: `~/.microsoft/usersecrets/`

These directories are **never** in your Git repository.

---

# PART 2: PRODUCTION WITH ENVIRONMENT VARIABLES

## Step 1: Understand the Deployment Environment

In production, your application will run in one of these contexts:

- **Docker container** (most common)
- **Azure App Service**
- **AWS Lambda / EC2**
- **On-premises server**
- **Kubernetes pod**

The secret is **injected at startup**, not stored in files.

---

## Step 2: Set Environment Variable (Local Testing)

To test how production will work, you can set environment variables locally:

**PowerShell (Windows):**

```powershell
$env:ApiKey = "PROD-SECRET-XXXXX"
dotnet run
```

**Command Prompt (Windows):**

```cmd
set ApiKey=PROD-SECRET-XXXXX
dotnet run
```

**Bash (Linux/Mac):**

```bash
export ApiKey="PROD-SECRET-XXXXX"
dotnet run
```

Your code (once updated) will read from `$env:ApiKey` because it's in the configuration chain.

---

## Step 3: Verify the Priority (Secrets Override Env Vars in Dev)

When User Secrets is set, it takes priority:

```powershell
# With User Secret set (from Part 1)
$env:ApiKey = "PROD-SECRET-XXXXX"
dotnet run
# Your app will use: "DEMO-SECRET-12345" (from User Secrets)
# User Secrets win in development
```

To test with environment variable only:

```powershell
# Clear User Secrets temporarily
dotnet user-secrets remove ApiKey

# Set environment variable
$env:ApiKey = "PROD-SECRET-XXXXX"
dotnet run
# Your app will use: "PROD-SECRET-XXXXX" (from environment variable)

# Restore User Secrets when done testing
dotnet user-secrets set "ApiKey" "DEMO-SECRET-12345"
```

---

## Step 4: Production Deployment Patterns

### Docker Compose

```yaml
version: "3"
services:
  api:
    image: lab02api:latest
    environment:
      ApiKey: ${PROD_API_KEY} # Read from host environment
```

Run with:

```bash
export PROD_API_KEY="actual-production-key-here"
docker-compose up
```

### Azure App Service (Portal)

1. Go to Configuration → Application settings
2. Add new setting:
   - Name: `ApiKey`
   - Value: `actual-production-key-here`
3. Click Save (encrypted at rest by Azure)

### Kubernetes

```yaml
apiVersion: v1
kind: Secret
metadata:
  name: api-secrets
type: Opaque
stringData:
  ApiKey: actual-production-key-here
---
apiVersion: apps/v1
kind: Deployment
metadata:
  name: lab02api
spec:
  template:
    spec:
      containers:
        - name: lab02api
          env:
            - name: ApiKey
              valueFrom:
                secretKeyRef:
                  name: api-secrets
                  key: ApiKey
```

---

# PART 3: CODE IMPLEMENTATION

## Update SecurityDemoService.cs

Replace the hardcoded constant with dependency injection:

```csharp
using Microsoft.Extensions.Configuration;

public class SecurityDemoService
{
    private readonly IConfiguration _configuration;

    public SecurityDemoService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string BuildCustomerQuery(string customerName)
    {
        return
            "SELECT * FROM Customers " +
            "WHERE Name = '" +
            customerName +
            "'";
    }

    public string GetApiKey()
    {
        return _configuration["ApiKey"]
            ?? throw new InvalidOperationException("ApiKey not configured");
    }

    public string GetDetailedError(Exception exception)
    {
        return exception.ToString();
    }
}
```

**Key changes:**

1. Remove hardcoded `ApiKey` constant
2. Inject `IConfiguration` via constructor
3. Read from configuration in `GetApiKey()`
4. Throw if not configured (fail-fast)

---

## Register in Program.cs (if not already done)

```csharp
builder.Services.AddScoped<SecurityDemoService>();
```

The configuration system is automatically available via `IConfiguration`.

---

# PART 4: PRACTICAL WORKFLOW

## Developer Setup

```powershell
# Clone the repo
git clone <repo>
cd Lab02Api

# Initialize User Secrets (one time only per developer)
dotnet user-secrets init

# Set your local dev key
dotnet user-secrets set "ApiKey" "my-local-dev-key"

# Run locally
dotnet run

# Your app reads from User Secrets ✓
```

## Teammate Setup

Each developer does their own setup (no conflicts):

```powershell
# Clone the same repo
git clone <repo>
cd Lab02Api

# Initialize User Secrets (one time, creates their own secrets file)
dotnet user-secrets init

# Set THEIR local dev key (different from yours, completely isolated)
dotnet user-secrets set "ApiKey" "their-local-dev-key"

# Run locally
dotnet run

# Their app reads from their User Secrets ✓
# No conflicts, no shared secrets in Git ✓
```

## Production Deployment

CI/CD pipeline (e.g., GitHub Actions, Azure DevOps):

```bash
# Build
docker build -t lab02api:v1.0 .

# Deploy to production
docker run \
  -e ApiKey="$PRODUCTION_API_KEY" \
  lab02api:v1.0

# Secret is injected from secure store (GitHub Secrets, Azure Key Vault, etc.)
# No secrets in Dockerfiles or configs
```

---

# PART 5: WHAT GETS COMMITTED TO GIT

## ✓ COMMIT THESE FILES

```
Lab02Api.csproj
  - Contains User Secrets GUID (not the actual secrets)
  - Safe to commit

Program.cs
  - Contains dependency injection setup
  - Safe to commit

appsettings.json
  - Contains configuration structure (no secrets)
  - Example: { "Logging": { ... } }
  - Safe to commit

appsettings.Development.json
  - May contain non-sensitive dev settings
  - No actual API keys
  - Safe to commit

README.md
  - Developer setup instructions
  - How to initialize User Secrets
  - Safe to commit

.gitignore
  - Excludes secrets files
  - Safe to commit
```

## ✗ NEVER COMMIT THESE

```
C:\Users\faris.faisal\AppData\Roaming\Microsoft\UserSecrets\...
  - User Secrets file (outside project, can't commit anyway)

appsettings.*.local.json
  - Local overrides with secrets
  - Should be in .gitignore

.env files
  - If using environment variable files
  - Should be in .gitignore

Hardcoded secrets in .cs files
  - Never again!

Secrets in configuration files
  - appsettings.json with real API keys
  - appsettings.Production.json with real credentials
```

---

# PART 6: CONFIGURATION PRIORITY SUMMARY

| Stage             | Secret Stored Where                            | How Accessed                  | Isolation       | Security                          |
| ----------------- | ---------------------------------------------- | ----------------------------- | --------------- | --------------------------------- |
| **Local Dev**     | User Secrets (system-protected, per-developer) | `dotnet user-secrets set ...` | Per-developer   | Per-developer, can't be committed |
| **Local Testing** | Environment variable (temporary session)       | `$env:ApiKey = "..."`         | Session-scoped  | Isolated to session               |
| **Production**    | Secret Manager / Env Vars (injected by deploy) | Deployment pipeline           | Per-environment | Encrypted, no files, audit logged |

---

# PART 7: VERIFICATION CHECKLIST

Before committing code changes:

- [ ] Run `dotnet user-secrets init`
- [ ] Run `dotnet user-secrets set "ApiKey" "test-value"`
- [ ] Run `dotnet user-secrets list` and verify the key is there
- [ ] Update `SecurityDemoService.cs` with dependency injection
- [ ] Verify code compiles: `dotnet build`
- [ ] Run locally: `dotnet run`
- [ ] Verify application reads the API key correctly
- [ ] Check `.gitignore` contains User Secrets exclusions (it should)
- [ ] Run `git status` and confirm no secrets files appear
- [ ] Commit and push safely ✓

---

# PART 8: TROUBLESHOOTING

## User Secrets not found at runtime

**Problem:** `InvalidOperationException: ApiKey not configured`

**Solution:**

1. Verify User Secrets initialized: `dotnet user-secrets init`
2. Verify key is set: `dotnet user-secrets list`
3. Check project GUID: Open `.csproj` and look for `<UserSecretsId>` tag
4. Restart the application after setting secrets

## Application reads wrong secret value

**Problem:** Using old hardcoded value instead of User Secrets

**Solution:**

1. Remove hardcoded constant from code
2. Ensure `IConfiguration` is injected
3. Ensure `_configuration["ApiKey"]` is called
4. Restart application

## User Secrets cleared accidentally

**Recovery:**

```powershell
# Re-initialize and re-set
dotnet user-secrets init
dotnet user-secrets set "ApiKey" "your-key-here"
```

The GUID changes, so you may need to update your `.csproj`, but that's fine.

---

# SUMMARY

**Before:** Hard-coded secret in source code → Committed to Git → Visible to everyone

**After:**

- **Dev:** Secret in User Secrets (per-developer, outside project folder)
- **Prod:** Secret injected by deployment pipeline (encrypted, managed)
- **Git:** No secrets ever in repository ✓

This approach is:
✓ **Secure** - Secrets never in source control
✓ **Flexible** - Different secrets per environment
✓ **Scalable** - Works with any deployment platform
✓ **Standard** - Recommended by Microsoft, OWASP, industry best practices
