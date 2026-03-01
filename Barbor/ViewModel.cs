using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Xml.Linq;
using BarborShop.Common;
using BarborShop.Contract;
using BarborShop.Model;
using BarborShop.Presenter;
using PropertyChanged;

namespace BarborShop
{
    [AddINotifyPropertyChangedInterface]
    public class ViewModel : IBarborView
    {
        private IBarborPresenter barborPresenter;
        public Barbor Barbor { get; set; }
        public ObservableCollection<Customer> Chairs { get; set; } = new ObservableCollection<Customer>();

        public ObservableCollection<Log> Logs { get; set; } = new ObservableCollection<Log>();
        public List<Customer> CustomersList { get; set; } = new List<Customer>();
        public string InputName { get; set; } = string.Empty;

        public ICommand AddCustomerCommand {  get; set; }

        public string CustomerName {  get; set; }   
        

        public string _customerName = string.Empty;
        public Customer Customer { get; set; }

        private readonly int CHAIR_COUNT = 5;

        public ViewModel() 
        { 
            Barbor = new Barbor();
            AddCustomerCommand = new RelayCommand<string>(AddCustomer);
            this.barborPresenter = new BarborPresenter(this);

            Chairs = new ObservableCollection<Customer>()
            {
                new Customer(),
                new Customer(),
                new Customer(),
                new Customer(),
                new Customer(),
            };
            Task.Run(SyncChairs);
            Task.Run(ServiceCustomer);
        }

        private async Task SyncChairs()
        {
            while(true)
            {
                await Task.Delay(1000);
               
                var count = CHAIR_COUNT - CustomersList.Count;

                Chairs = new ObservableCollection<Customer>(CustomersList);
                for (int i = 0; i < count; i++)
                {
                    Chairs.Add(new Customer());
                }

                
            }
        }

        private void AddCustomer(string name)
        {
            this.barborPresenter.AddCustomer(name);
            //var customer = new Customer { Name = name };

            //Chairs[CustomerCount] = customer;
            //if(Barbor.State == BarborState.Sleeping)
            //{
            //    Barbor.State = BarborState.Waiting;
            //}
            //CustomerCount++;

            //CustomersList.Add(customer);
            //var count = CHAIR_COUNT - CustomersList.Count;

            //Chairs = new ObservableCollection<Customer>(CustomersList);
            //for (int i = 0; i < count; i++)
            //{
            //    Chairs.Add(new Customer());
            //}
        }

        private int CustomerCount = 0;
        private async void ServiceCustomer()
        {
            while (true)
            {
                var customer = barborPresenter.GetCustomer();
                if (customer != null)
                {
                    if (Barbor.State == BarborState.Sleeping)
                    {
                        Barbor.State = BarborState.Waiting;
                        Log("理髮師準備中");
                        await Task.Delay(3000);
                        Log("理髮師準備完成");
                    }
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        CustomerName = customer.Name;

                    });
                    barborPresenter.RemoveCustomer(customer);
                    Log($"理髮師開始理髮，顧客:{customer.Name}");
                    Barbor.State = BarborState.Serving;
                    await Task.Delay(10000);
                    Log($"理髮師完成理髮，顧客:{customer.Name}");
                    if (CustomersList.Count == 0)
                    {

                        Barbor.State = BarborState.Sleeping;
                        Log($"沒有顧客等待，理髮師開始睡覺");
                    }

                    CustomerName = string.Empty;
                }
                //if (CustomersList.Count > 0)
                //{
                //    //var count = CHAIR_COUNT - CustomersList.Count;

                //    //Chairs = new ObservableCollection<Customer>(CustomersList);
                //    //for (int i = 0; i < count; i++)
                //    //{
                //    //    Chairs.Add(new Customer());
                //    //}

                //    if(Barbor.State == BarborState.Sleeping)
                //    {
                //        Barbor.State = BarborState.Waiting;
                //        Log("理髮師準備中");
                //        await Task.Delay(3000);
                //        Log("理髮師準備完成");
                //    }
                //    var customer = CustomersList.First();
                //    CustomersList.Remove(customer);
                //    Application.Current.Dispatcher.Invoke(() =>
                //    {
                //        CustomerName = customer.Name;

                //    });
                //    Log($"理髮師開始理髮，顧客:{customer.Name}");
                //    Barbor.State = BarborState.Serving;
                //    await Task.Delay(10000);
                //    Log($"理髮師完成理髮，顧客:{customer.Name}");
                //    if (CustomersList.Count == 0)
                //    {

                //        Barbor.State = BarborState.Sleeping;
                //        Log($"沒有顧客等待，理髮師開始睡覺");
                //    }

                //    CustomerName = string.Empty;

                //    //HW:
                //    //客人上門如果發現理髮師在睡覺 就叫醒
                //    //理髮師睡醒後會先進入準備中(3秒鐘) => 狀態改為準備中
                //    //當狀態重新回到理髮中後，就可以叫客人來理髮椅理髮(移動到理髮椅需要2秒鐘)，如果有客人就繼續下一個反之睡覺
                //}
            }
        }

        private void Log(string message)
        {
            var log = new Log() { Message = message };
            Application.Current.Dispatcher.Invoke(() =>
            {
                Logs.Add(log);
            });
        }

        public void Show(IEnumerable<Customer> customers)
        {
            this.CustomersList = customers.ToList();
            var count = CHAIR_COUNT - customers.Count();

            Chairs = new ObservableCollection<Customer>(customers);
            for (int i = 0; i < count; i++)
            {
                Chairs.Add(new Customer());
            }
        }
    }
}
