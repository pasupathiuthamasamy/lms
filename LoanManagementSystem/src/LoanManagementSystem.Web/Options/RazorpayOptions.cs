namespace LoanManagementSystem.Web.Options;

public class RazorpayOptions
{
    public string Key { get; set; } = string.Empty;
    public int Amount { get; set; }
    public string Currency { get; set; } = "INR";
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string OrderId { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string PrefillName { get; set; } = string.Empty;
    public string PrefillEmail { get; set; } = string.Empty;
    public string PrefillContact { get; set; } = string.Empty;
    public string ThemeColor { get; set; } = string.Empty;
}
