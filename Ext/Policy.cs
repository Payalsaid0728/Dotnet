namespace Policy;
public class Policy
{
    public int PolicyId { get; set; }
    public string? PolicyNumber { get; set; }
    public string? CustomerName { get; set; }
    public string? PolicyType { get; set; }
    public decimal PremiumAmount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Status { get; set; }



      public Policy(
        int policyId,
        string policyNumber,
        string customerName,
        string policyType,
        decimal premiumAmount,
        DateTime startDate,
        DateTime endDate,
        string status)
    {
        PolicyId = policyId;
        PolicyNumber = policyNumber;
        CustomerName = customerName;
        PolicyType = policyType;
        PremiumAmount = premiumAmount;
        StartDate = startDate;
        EndDate = endDate;
        Status = status;
    }

}