using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceApp
{
    internal class Trainee : Person
    {
        public string Department { get; set; } = "";
        public Trainee(int id) : base(id)
        {
        }

        public override string Print()
        {
            return $"{base.Print()}, {Department}";
        }
    }
}
