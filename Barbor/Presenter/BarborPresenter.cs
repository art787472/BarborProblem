using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BarborShop.Contract;
using BarborShop.Model;

namespace BarborShop.Presenter
{
    public class BarborPresenter : IBarborPresenter
    {
        public IBarborView View { get; set; }
        public List<Customer> customers { get; set; } = new List<Customer>();
        public BarborPresenter(IBarborView view) 
        {
            View = view;
        }
        public void AddCustomer(string customerName)
        {
            
            var customer = new Customer { Name = customerName };
            
            customers.Add(customer);
            View.Show(customers);
        }

        public Customer GetCustomer()
        {
            if (customers == null)
            {
                return null;
            }
            var customer =  customers.FirstOrDefault();
            
            
            return customer;
        }

        public void RemoveCustomer(Customer customer)
        {
            this.customers.Remove(customer);
            View.Show(customers);
        }
    }
}
