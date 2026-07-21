using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceApp
{
    sealed internal class DotNetTrainer : Trainer
    {
        public DotNetTrainer(int id) : base(id) { }

        //public override string Print()
        //{
        //    return base.Print();
        //}
    }
}
