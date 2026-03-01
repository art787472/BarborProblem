using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BarborShop.Model;

namespace BarborShop.Contract
{
    public interface IBarborPresenter
    {
        void AddCustomer(string customerName);
        Customer GetCustomer();
        void RemoveCustomer(Customer customer);
        

    }

    public interface IBarborView
    {
        void Show(IEnumerable<Customer> customers);
    }
}
