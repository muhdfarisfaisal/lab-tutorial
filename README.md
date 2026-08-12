# Lab02Api

## /status endpoint

### Purpose

Returns basic health information about the API, including status, current UTC timestamp, and application version.

### HTTP method

GET

### URL

`/status`

### Example request

`GET https://localhost:5001/status`

### Example JSON response

```json
{
  "status": "Healthy",
  "timestampUtc": "2026-08-10T12:34:56.789Z",
  "version": "1.0.0"
}
```

### How to run the API locally

1. Open a terminal in the project folder.
2. Run:
   ```bash
   dotnet run
   ```
3. Wait for the app to start and note the local HTTPS URL in the console.

### How to test the endpoint

- Open a browser and go to `https://localhost:5001/status`.
- Or use a tool like `curl`:
  ```bash
  curl https://localhost:5001/status
  ```
- You should see the JSON response shown above.
