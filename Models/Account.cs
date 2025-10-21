namespace Demo.Models;

public abstract class Account
{
    public Guid Id { get; set; }
    
    public AccountDiscriminator Discriminator { get; set; }
}

public class BankAccount : Account
{
    public string IBAN { get; set; }
}

public class CashAccount : Account
{
    
}