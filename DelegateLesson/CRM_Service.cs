using System;
using System.Collections.Generic;
using System.Text;

namespace DelegateLesson
{
    public class CRM_Service
    {
        private List<Customer> customers = new List<Customer>();

        public void AddCustomer(Customer customer)
        {
            customers.Add(customer);
        }
        public void ShowCustomers(Action<Customer> action)
        {
            foreach (var customer in customers)
            {
                action(customer);
                //Console.WriteLine($"ID: {customer.Id}, Name: {customer.Name}, Email: {customer.Email}, Total Purchases: {customer.TotalPurchases}, Active: {customer.IsActive}");
            }
        }

        public List<Customer> FilterCustomers(Predicate<Customer> predicate)
        {
            return customers.FindAll(predicate);

        }

        public void GenerateReport(Func<Customer, string> reportFunction)
        {
            foreach (var customer in customers)
            {
                Console.WriteLine(reportFunction(customer));
            }

        }
    }
}
