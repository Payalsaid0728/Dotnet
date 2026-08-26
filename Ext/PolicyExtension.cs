using System.Runtime.InteropServices;
using System.Runtime.Serialization;
namespace  Policy;
public static class PolicyExtension
{
    public static bool IsActive(this Policy policy)
    {
        return policy.Status == "Active";
    }

    public static bool IsExpired(this Policy policy)
    {
        return policy.Status =="Expired";
    }

    public static bool IsRenewable(this Policy policy)
    {
        return policy.Status=="Renewable";
    }

}