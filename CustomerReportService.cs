public class CustomerReportService
{
    private const decimal HighValueThreshold = 10000m;
    private const string VipCustomerType = "VIP";

    public string GenerateReport(
        string customerName,
        string customerType,
        decimal amount,
        bool isActive)
    {
        if (string.IsNullOrEmpty(customerName))
        {
            return "ERROR: Customer name required";
        }

        if (!isActive)
        {
            return BuildInactiveCustomerReport(customerName);
        }

        string typeLabel = GetCustomerTypeLabel(customerType);
        string categoryLabel = GetCategoryLabel(amount);

        return BuildActiveCustomerReport(
            customerName,
            typeLabel,
            amount,
            categoryLabel);
    }

    private static string GetCustomerTypeLabel(string customerType)
    {
        return customerType == VipCustomerType
            ? "VIP"
            : "Regular";
    }

    private static string GetCategoryLabel(decimal amount)
    {
        return amount > HighValueThreshold
            ? "High Value"
            : "Normal";
    }

    private static string BuildInactiveCustomerReport(string customerName)
    {
        return
            "Customer: " + customerName +
            ", Status: Inactive";
    }

    private static string BuildActiveCustomerReport(
        string customerName,
        string typeLabel,
        decimal amount,
        string categoryLabel)
    {
        return
            "Customer: " + customerName +
            ", Type: " + typeLabel +
            ", Amount: RM" + amount +
            ", Status: Active" +
            ", Category: " + categoryLabel;
    }
}