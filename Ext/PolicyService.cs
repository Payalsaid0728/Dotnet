namespace Policy;
public class PolicyService
{
  public List<Policy>policies= new List<Policy>();

  public void AddPolicy(Policy policy)
    {
        policies.Add(policy);
        Console.WriteLine("policy added sucessfully");
    }
   
   public void RemovePolicy(int policyid)
    {
        Policy policy= policies.Find(p=> p.PolicyId== policyid);
        {
            if(policy != null)
            {
                policies.Remove(policy);
                Console.WriteLine("Policy removed sucessfully");
            }
        }
    }
}