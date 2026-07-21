namespace PayRollApp.Models
{
    public class Employee
    {
        public Employee(int id) => this.Id = id;
        public Employee(int id, string name, decimal basic, decimal da, decimal hra)
        {
            Id = id;
            Name = name;
            BasicPay = basic;
            DaPay = da;
            HraPay = hra;
        }
        public int Id { get; }
        public required string Name { get; set; }
        public decimal BasicPay { get; set; }
        public decimal DaPay { get; set; }
        public decimal HraPay { get; set; }
        public decimal TotalPay { get; protected set; }

        public virtual void CalculateTotalSalary() => TotalPay = BasicPay + DaPay + HraPay;
    }
}
