using System;

class BankAccount
{
    private string accountNumber;
    private decimal balance;

    public decimal Balance => balance;
    public string AccountNumber => accountNumber;

    protected decimal CurrentBalance
    {
        get {  return balance; }
        set { balance = value; }
    }

    public void 
}