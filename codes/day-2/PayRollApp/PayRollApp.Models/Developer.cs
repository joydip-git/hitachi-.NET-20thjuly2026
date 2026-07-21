namespace PayRollApp.Models
{
    public class Developer : Employee
    {
        public Developer(int id) : base(id)
        {
        }

        public Developer(int id, string name, decimal basic, decimal da, decimal hra, decimal incentive) : base(id, name, basic, da, hra) => IncentivePay = incentive;

        public decimal IncentivePay { get; set; }

        public override void CalculateTotalSalary()
        {
            base.CalculateTotalSalary();
            TotalPay += IncentivePay;
        }
    }
}
