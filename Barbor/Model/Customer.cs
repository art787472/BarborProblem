using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PropertyChanged;

namespace BarborShop.Model
{
    [AddINotifyPropertyChangedInterface]
    public class Customer
    {
        public CustomerState State { get; set; } = CustomerState.Waiting;
        public string Name { get; set; }

        public Customer(string name="空位")
        {
            Name = name;
        }

        public void AwakeBarbor(Barbor barbor)
        {
            barbor.State = BarborState.Serving;
        }
    }

    public enum CustomerState
    {
        
        Waiting,
        BeingServed,
        Leaving
    }
}
