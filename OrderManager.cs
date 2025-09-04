/*
 * Project:         Program16
 * Date:            December 5th, 2023
 * Developed By:    E. P. Hubbs
 * Class Name:      OrderManager
 * Purpose:         A class that manages a collection of Order objects
 * Last Edited:     9/9/25
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program16
{
    internal class OrderManager
    {
        #region "Property"

        // List<Order> is a strongly typed collection for storing each pizza order
        //container that holds all the Order objects

        public List<Order> OrderList { get; private set; } 

        #endregion

        #region "Constructor"

        // instantiates a OrderManager object and the OrderList collection

        public OrderManager()
        {
            OrderList = new List<Order>();
        }

        #endregion

        #region "Methods"

        // add an Order object to the OrderList collection

        public void AddOrder(Order aPizza)
        {
            OrderList.Add(aPizza);
        }

        // instantiate an Order object and add it to the OrderList collection
        // overload the AddOrder method (above)
        

        public void AddOrder(string customerName, CrustAndSize pizzaType, string pizzaChoice, int quantity)
        {
            Order aPizza = new Order(customerName, pizzaType, pizzaChoice, quantity);

            OrderList.Add(aPizza);
        }

        // return the list of Order objects

        public List<Order> GetAllOrders()
        {
            return OrderList;
        }

        // return the number of Order objects in the list

        public int GetOrdersCount()
        {
            return OrderList.Count;
        }

        //method to get orders of a specific pizza choice

        public int GetOrdersCount(string pizzaChoice) 
        {
            int count = 0;

            foreach (Order aPizza in OrderList)
            {
                if (aPizza.PizzaChoice == pizzaChoice)
                {
                    ++count;
                }
            }

            return count;
        }

        // remove order from the orderlist

        public void RemoveOrders(Order aPizza)
        {
            OrderList.Remove(aPizza);
        }

        // remove all Orders objects from list

        public void RemoveAllOrders()
        {
            OrderList.Clear();
        }

        // calculate and return the total dollar amount of all Order objects in the list

        public decimal GetGrandOrderTotal() //used for grand total of orders $
        {
            decimal total = 0;

            foreach (Order aPizza in OrderList)
            {
                total += aPizza.OrderTotal;
            }

            return total;
        }

        //calc and return the average order amount of pizzas

        public decimal GetAverageOrderTotal() 
        {
            return GetGrandOrderTotal() / (decimal)OrderList.Count;
        }

        //calc and return the highest order total of all orders

        public decimal FindHighestOrderTotal() 
        {
            decimal currentHighest = OrderList[0].OrderTotal;

            foreach (Order aPizza in OrderList)
            {
                if (aPizza.OrderTotal > currentHighest)
                {
                    currentHighest = aPizza.OrderTotal;
                }

            }

            return currentHighest;
        }

        #endregion
    }
}
