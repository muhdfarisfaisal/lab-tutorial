# Lab 8 — Package and Dependency Vulnerability Analysis

## 1. Project

**Lab02Api**

- Target Framework: net10.0
- Project Type: ASP.NET Core Web API
- Review Date: 2026-08-11

## 2. Dependency Inventory

### Direct Dependencies

| Package                      | Version | Source |
| ---------------------------- | ------- | ------ |
| Microsoft.AspNetCore.OpenApi | 10.0.10 | NuGet  |
| Microsoft.OpenApi            | 2.7.5   | NuGet  |

**Total Direct Dependencies:** 2

### Transitive Dependencies

| Package         | Version | Introduced By |
| --------------- | ------- | ------------- |
| (None detected) | —       | —             |

**Total Transitive Dependencies:** 0

**Scan Command:** `dotnet list package --include-transitive`

## 3. Vulnerability Scan

### Scan Result

**Source:** `vulnerabilities.txt` (dotnet restore --audit)

```
The given project `Lab02Api` has no vulnerable packages given the current sources.
```

**Sources Used:**

- https://api.nuget.org/v3/index.json
- C:\Program Files (x86)\Microsoft SDKs\NuGetPackages\

### Vulnerable Packages Found

**Count:** 0

No packages with known security vulnerabilities were identified during the audit.

## 4. NuGet Audit

### Restore Audit Result

**Source:** `restore-audit.txt`

```
Determining projects to restore...
All projects are up-to-date for restore.
```

**Status:** ✓ Clean

- No audit warnings
- No build errors
- All dependencies resolved successfully
- No package integrity issues detected

## 5. Dependency Path Analysis

### Microsoft.OpenApi (2.7.5)

Microsoft.OpenApi is included in the project via two paths:

**Path 1 — Direct Dependency:**

```
Lab02Api
└── Microsoft.OpenApi (v2.7.5) [Direct]
```

**Path 2 — Transitive Dependency:**

```
Lab02Api
└── Microsoft.AspNetCore.OpenApi (v10.0.10) [Direct]
    └── Microsoft.OpenApi (v2.7.5) [Transitive]
```

**Dependency Graph Command:**

```
dotnet nuget why Lab02Api.csproj Microsoft.OpenApi
```

**Result:** Microsoft.OpenApi 2.7.5 is used in the project without detected vulnerabilities.

## 6. Risk Assessment

### Vulnerability Risk Matrix

| Package                      | Version | Direct/Transitive   | Severity | Risk Level | Priority |
| ---------------------------- | ------- | ------------------- | -------- | ---------- | -------- |
| Microsoft.AspNetCore.OpenApi | 10.0.10 | Direct              | None     | Low        | Low      |
| Microsoft.OpenApi            | 2.7.5   | Direct + Transitive | None     | Low        | Low      |

### Overall Security Posture

**Status:** ✓ **PASS** — No known vulnerabilities detected

- Vulnerable packages: 0
- Deprecated packages: 0
- High-severity packages: 0
- Medium-severity packages: 0

## 7. Remediation Plan

### Recommended Actions

#### 1. Microsoft.OpenApi (2.7.5)

**Status:** Outdated but not vulnerable

- **Current Version:** 2.7.5
- **Latest Version:** 3.9.0
- **Action:** Plan upgrade path for future release
- **Priority:** Low
- **Reason:** Version is outdated; latest version available. No known vulnerabilities in current version, but upgrading may provide new features and bug fixes.

**Upgrade Considerations:**

- Requires testing against Microsoft.AspNetCore.OpenApi 10.0.10
- Verify API compatibility before promotion to production
- Check release notes for breaking changes

#### 2. Microsoft.AspNetCore.OpenApi (10.0.10)

**Status:** Current

- **Current Version:** 10.0.10
- **Action:** Monitor for .NET 10.0 updates
- **Priority:** Low
- **Reason:** No updates available; framework is current.

### No Immediate Remediation Required

The project has no vulnerable, deprecated, or critical dependencies requiring immediate action.

## 8. Remediation Performed

**Status:** None

**Justification:**

- No vulnerable packages identified
- All scan results indicate clean dependency status
- No packages modified or upgraded during this analysis

**Files Modified:** None

## 9. Validation

### Pre-Remediation Baseline

#### dotnet restore

```
Status: SUCCESS
Output: All projects are up-to-date for restore.
```

#### dotnet build

```
Status: SUCCESS
Build succeeded
```

#### dotnet test

```
Status: NOT RUN
Reason: No test projects detected in Lab02Api
```

#### Functional Testing

```
Status: COMPLETED
Test Method: Manual endpoint testing via Lab02Api.http
Result: /status endpoint responds with expected JSON
```

### Test Results

- API endpoints respond correctly
- No dependency-related runtime errors observed
- Application starts and runs successfully

## 10. Rescan Result

### Before (vulnerabilities-before.txt)

```
The given project `Lab02Api` has no vulnerable packages given the current sources.
```

### After (vulnerabilities.txt)

```
The given project `Lab02Api` has no vulnerable packages given the current sources.
```

### Comparison

| Metric                | Before  | After   | Change    |
| --------------------- | ------- | ------- | --------- |
| Vulnerable Packages   | 0       | 0       | No change |
| Deprecated Packages   | 0       | 0       | No change |
| Restored Successfully | Yes     | Yes     | No change |
| Build Status          | Success | Success | No change |

**Delta:** No vulnerabilities introduced or resolved (baseline already clean)

## 11. Conclusion

**Lab 8 Analysis Summary**

### Findings

The Lab02Api project has a **clean dependency security posture** with the following confirmed status:

- **2 direct dependencies**, both current or from current framework
- **0 transitive vulnerabilities**
- **0 known CVEs or security advisories**
- **0 deprecated packages**
- **1 outdated package** (Microsoft.OpenApi 2.7.5 → 3.9.0 available, but not vulnerable)

### Key Takeaways

1. **No immediate security action required** — all packages pass NuGet audit without warnings
2. **Outdated package identified** — Microsoft.OpenApi has a newer version available; upgrade can be planned for future release cycle
3. **Dependency surface is minimal** — only 2 direct dependencies, reducing attack surface
4. **Restoration and build validation successful** — no integrity or compatibility issues detected

### Recommendations

1. **Short-term:** Continue monitoring for new security advisories via regular `dotnet restore --audit` scans
2. **Medium-term:** Plan upgrade of Microsoft.OpenApi to 3.9.0 during next maintenance window; test thoroughly before production deployment
3. **Long-term:** Implement automated dependency scanning in CI/CD pipeline to detect vulnerabilities early

### Confidence Level

**High** — All findings based on official .NET tooling outputs (`dotnet restore`, `dotnet list package`, `dotnet nuget why`) and NuGet package audit data.

---

**Report Generated:** 2026-08-11  
**Scan Tool:** dotnet NuGet Audit / dotnet CLI  
**Analysis Method:** Official Microsoft NuGet package scanning
