namespace Static
{
    public class BankAccount
    {
        public string name;
        public double interest;
        public static int accountCount;

        public BankAccount(string name, double interest)
        {
            this.name = name;
            this.interest = interest;
            accountCount++;
        }

        public static int GetCount()
        {
            return accountCount;
        } 
    }
}
