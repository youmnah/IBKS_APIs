namespace APIs_BAL
{
    public interface ICustomer
    {
        Customer AuthCustomer(string authHeader);
    }
}