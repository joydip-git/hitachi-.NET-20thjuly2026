namespace PayRollApp.Models
{
    public class Hr : Employee
    {
        public Hr(int id) : base(id)
        {
        }

        public Hr(int id, string name, decimal basic, decimal da, decimal hra, decimal incentive) : base(id, name, basic, da, hra) => GratuityPay = incentive;

        public decimal GratuityPay { get; set; }

        public override void CalculateTotalSalary()
        {
            base.CalculateTotalSalary();
            TotalPay += GratuityPay;
        }
    }
}
