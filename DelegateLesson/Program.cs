namespace DelegateLesson
{
    public class Program
    {
        static void Main(string[] args)
        {
            CRM_Service crm = new CRM_Service();
            crm.AddCustomer(new Customer { Id = 1, Name = "Alice", Email = "example@example.com", TotalPurchases = 56.5m, IsActive = true });
            crm.AddCustomer(new Customer { Id = 2, Name = "Fariz", Email = "example@example.com", TotalPurchases = 36.60m, IsActive = true });
            crm.AddCustomer(new Customer { Id = 3, Name = "Fidan", Email = "example@example.com", TotalPurchases = 0m, IsActive = false });

            while (true)
            {
                Console.WriteLine("CRM Menu");
                Console.WriteLine("1. Show Customers");
                Console.WriteLine("2. Active Customers");
                Console.WriteLine("3. Show VIP");
                Console.WriteLine("4. Generate Report");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowCustomerInfo(crm);
                        break;
                    case "2":
                        ShowActiveCustomers(crm);
                        break;
                    case "3":
                        ShowVIPCustomers(crm);
                        break;
                    case "4":
                        GenerateReport(crm);
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
                
            }


        }

        public static void ShowCustomerInfo(CRM_Service crm)
        {
            Console.WriteLine("All Costumers");
            Action<Customer> action = x =>
            {
                Console.WriteLine($"{x.Id} - {x.Name} - {x.Email} - {x.TotalPurchases} - {x.IsActive}");
            };

            crm.ShowCustomers(action);
        }

        public static void ShowActiveCustomers(CRM_Service crm)
        {
            Console.WriteLine("Active Costumers");

            Predicate<Customer> predicate = x => x.IsActive;

            var result = crm.FilterCustomers(predicate);
            result.ForEach(x => Console.WriteLine($"{x.Name}"));
        }

        public static void ShowVIPCustomers(CRM_Service crm)
        {
            Predicate<Customer> predicate = x => x.TotalPurchases > 50m;

            var result = crm.FilterCustomers(predicate);
            result.ForEach(x => Console.WriteLine($"{x.Name} - {x.TotalPurchases}"));
        }

        public static void GenerateReport(CRM_Service crm)
        {
            Func<Customer,string> func = x => $"Customer: {x.Name}, Total Purchases: {x.TotalPurchases}";
            crm.GenerateReport(func);
        }

    }


}
