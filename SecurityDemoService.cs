public class SecurityDemoService
{
    private const string ApiKey =
        "DEMO-SECRET-12345";

    public string BuildCustomerQuery(
        string customerName)
    {
        return
            "SELECT * FROM Customers " +
            "WHERE Name = '" +
            customerName +
            "'";
    }

    public string GetApiKey()
    {
        return ApiKey;
    }

    public string GetDetailedError(
        Exception exception)
    {
        return exception.ToString();
    }
}