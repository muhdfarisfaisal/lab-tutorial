# AI-Assisted OWASP Security Review

## 1. Scope

Files reviewed:
- Program.cs
- OrderService.cs
- CustomerReportService.cs
- PerformanceService.cs
- SecurityDemoService.cs
- Lab02Api.csproj
- appsettings.json
- appsettings.Development.json

## 2. Review Method

This was an AI-assisted static source-code review of the repository files listed above. The review used the available source code and configuration files to identify OWASP-related security risks, then validated findings against actual code evidence. No application source code was modified during this process.

## 3. Findings Summary

| ID | Finding | File | OWASP Category | Severity | Confidence | Status |
|---|---|---|---|---|---|---|
| 1 | SQL injection risk from string-built query | SecurityDemoService.cs | A03 Injection | High | High | Confirmed |
| 2 | Hardcoded API key in source code | SecurityDemoService.cs | A02 Cryptographic Failures | Medium | High | Confirmed |
| 3 | Unsafe exception detail exposure | SecurityDemoService.cs | A05 Security Misconfiguration | Medium | High | Confirmed |
| 4 | Unauthenticated public API endpoints | Program.cs | A05 Security Misconfiguration | Medium | High | Confirmed |
| 5 | Missing input validation on `size` for performance test | Program.cs | A05 Security Misconfiguration | Medium | High | Confirmed |
| 6 | Missing validation for price/report parameters | Program.cs | A05 Security Misconfiguration | Medium | High | Confirmed |
| 7 | `AllowedHosts` set to `*` in config | appsettings.json | A05 Security Misconfiguration | Low | High | Confirmed |
| 8 | Application version disclosure in status endpoint | Program.cs | A05 Security Misconfiguration | Low | High | Confirmed |

## 4. Detailed Findings

### Finding 1: SQL injection risk from string-built query
- Evidence:
  ```csharp
  public string BuildCustomerQuery(
      string customerName)
  {
      return
          "SELECT * FROM Customers " +
          "WHERE Name = '" +
          customerName +
          "'";
  }
  ```
- Why it matters:
  - User-controlled input is concatenated directly into SQL text.
  - This is a classic injection pattern.
- Possible impact:
  - unauthorized data access
  - data modification or deletion
  - database compromise
- Recommended remediation:
  - use parameterized queries or prepared statements
  - avoid raw SQL string concatenation with untrusted input
  - validate or whitelist values where appropriate

### Finding 2: Hardcoded API key in source code
- Evidence:
  ```csharp
  private const string ApiKey =
      "DEMO-SECRET-12345";
  ```
- Why it matters:
  - secrets in source code are exposed through repository access and history.
  - they are difficult to rotate and revoke.
- Possible impact:
  - credential leakage
  - unauthorized use of the key if it is used in real systems
  - poor secret management practices
- Recommended remediation:
  - remove the hardcoded secret from code
  - load API keys from secure configuration or environment at runtime
  - use user secrets for development and a vault or secure store in production

### Finding 3: Unsafe exception detail exposure
- Evidence:
  ```csharp
  public string GetDetailedError(
      Exception exception)
  {
      return exception.ToString();
  }
  ```
- Why it matters:
  - `Exception.ToString()` can reveal stack traces, internal types, file paths, and debug details.
  - exposing this to external callers can aid attackers.
- Possible impact:
  - information disclosure
  - easier attacker reconnaissance
  - leak of internal implementation details
- Recommended remediation:
  - do not return raw exception text to external consumers
  - return generic error messages in API responses
  - preserve full details only in secure logs

### Finding 4: Unauthenticated public API endpoints
- Evidence:
  ```csharp
  app.MapGet("/price", (...)
  app.MapGet("/customer-report", (...)
  app.MapGet("/performance-test", (int size) =>
  ```
- Why it matters:
  - endpoints are mapped without authentication or authorization.
  - any caller can invoke them.
- Possible impact:
  - unauthorized access to application functionality
  - potential abuse of service endpoints
- Recommended remediation:
  - add authentication and authorization for endpoints that require it
  - restrict access according to business requirements

### Finding 5: Missing input validation on `size` for performance test
- Evidence:
  ```csharp
  app.MapGet("/performance-test", (int size) =>
  {
      var source = Enumerable.Range(1, size).ToList();
      var lookup = Enumerable.Range(size / 2, size).ToList();
  ```
- Why it matters:
  - `size` is accepted without bounds checking.
  - very large values can cause high CPU and memory use.
- Possible impact:
  - denial of service via resource exhaustion
  - application slowdown or crash
- Recommended remediation:
  - validate `size` as non-negative and apply a strict upper bound
  - reject excessively large inputs with a bad request response

### Finding 6: Missing validation for price/report parameters
- Evidence:
  - `/price` accepts `subtotal`, `customerType`, and `hasCoupon` without additional validation.
  - `/customer-report` accepts `customerName`, `customerType`, `amount`, and `isActive` without validation.
- Why it matters:
  - invalid or malicious input can lead to business logic errors and unexpected behavior.
  - string values should be constrained to expected values and lengths.
- Possible impact:
  - incorrect pricing or reporting results
  - inconsistent application behavior
  - potential injection/formatting issues if values are used elsewhere
- Recommended remediation:
  - add validation for numeric ranges and allowed string values
  - enforce non-empty and reasonable lengths for string inputs

### Finding 7: `AllowedHosts` set to `*`
- Evidence:
  ```json
  "AllowedHosts": "*"
  ```
- Why it matters:
  - host filtering is effectively disabled.
  - this may permit host header abuse or broaden exposure if other protections are absent.
- Possible impact:
  - misconfiguration-related risk
  - potential host header attack surface
- Recommended remediation:
  - restrict `AllowedHosts` to known valid hostnames for deployed environments

### Finding 8: Application version disclosure in status endpoint
- Evidence:
  ```csharp
  app.MapGet("/status", () => new
  {
      status = "Healthy",
      currentUtcTimestamp = DateTime.UtcNow,
      applicationVersion = "1.0.0"
  });
  ```
- Why it matters:
  - exposing application version aids fingerprinting.
  - attackers can use version information to identify known vulnerabilities.
- Possible impact:
  - targeted attack planning
  - information disclosure
- Recommended remediation:
  - omit version details from publicly accessible health/status responses

## 5. Dependency Security

From the Lab 6 dependency report:
- Direct dependencies in `Lab02Api.csproj`:
  - `Microsoft.AspNetCore.OpenApi` `10.0.10`
  - `Microsoft.OpenApi` `2.7.5`
- No transitive dependencies were listed.
- No known vulnerable packages were reported in the available repository data.
- One package is noted as outdated: `Microsoft.OpenApi` `2.7.5`.

Recommended actions:
1. review and test upgrading `Microsoft.OpenApi` to a current supported version such as `3.9.0`.
2. monitor updates for `Microsoft.AspNetCore.OpenApi`.
3. continue periodic dependency scans.

## 6. Prioritized Remediation Plan

### Critical
- Fix SQL injection risk in `SecurityDemoService.cs` by removing raw SQL concatenation and using parameterized queries.

### High
- Remove hardcoded API key from `SecurityDemoService.cs` and load it from secure configuration.
- Add authentication/authorization controls for public endpoints if required by business rules.

### Medium
- Prevent unsafe exception detail exposure from `SecurityDemoService.cs` by returning generic error messages externally.
- Add input validation for `/performance-test`, `/price`, and `/customer-report` parameters.
- Restrict `AllowedHosts` in `appsettings.json` to known deployment hosts.

### Low
- Remove application version disclosure from the public `/status` endpoint.
- Monitor and update outdated dependency `Microsoft.OpenApi`.

## 7. Limitations

This review is based on static source-code and configuration analysis only. It cannot prove:
- how application runtime behavior responds to malformed input in production
- whether `SecurityDemoService` methods are actually exposed to external callers
- whether secrets are in environment variables or external stores outside source control
- actual authentication, authorization, or network deployment controls outside the repo
- whether build-time or runtime dependency resolution introduces additional vulnerabilities

## 8. Conclusion

The code review identified confirmed OWASP-related risks in `SecurityDemoService.cs`, along with configuration and validation concerns in `Program.cs` and `appsettings.json`. Dependency risk is low based on the available package data, with only one outdated package reported. No application source code was modified during this review.
