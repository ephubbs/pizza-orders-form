#nullable disable
/*
 * Project:         Program16
 * Date:            December 5th, 2023
 * Developed By:    E. P. Hubbs
 * Class Name:      Orders
 * Purpose:         A class whose objects will be managed by another class - OrdersManager
 * Last Edited:     9/9/25
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Program16
{
    #region "Enumeration"

    public enum CrustAndSize //enumeration for pizza type
    {
        HandTossed10 = 1,
        GlutenFree10 = 2,
        DeepDish12 = 3,
        HandmadePan12 = 4,
        CrunchyThin14 = 5,
        BrooklynStyle14 = 6,
        NYStyle16 = 7
    }
    #endregion

    internal class Order
    {
       #region "Auto-implemented Properties"

        public string CustomerName { get; private set; }
        public CrustAndSize PizzaType { get; private set; }
        public string PizzaChoice { get; private set; } //used to add/remove from the dropdown
       
        public int Quantity { get; private set; }
        public decimal OrderTotal { get; private set; }

        #endregion

        #region "Constructor"

        public Order(string customerName, CrustAndSize pizzaType, string pizzaChoice, int quantity)
        {
            CustomerName = customerName;
            PizzaType = pizzaType;
            PizzaChoice = pizzaChoice;
            Quantity = quantity;
            OrderTotal = CalculateOrderTotal();
        }

        #endregion

        #region "Method"

        // a private method to calculate and return total pizza cost for the orders object

        private decimal CalculateOrderTotal() 
        {
            // constants and Variables

            const decimal handTossedPrice = 13.99M;
            const decimal glutenFreePrice = 15.99M;
            const decimal deepDishPrice = 16.99M;
            const decimal handmadePrice = 17.99M;
            const decimal crunchyPrice = 18.99M;
            const decimal brooklynPrice = 19.99M;
            const decimal NYCPrice = 20.99M;
            
            decimal pizzaPrice = 0;
            decimal totalPrice;
           

            switch (PizzaType)
            {
                case CrustAndSize.HandTossed10:
                    pizzaPrice = handTossedPrice;
                    break;
                    
                case CrustAndSize.GlutenFree10:
                    pizzaPrice = glutenFreePrice;
                    break;

                case CrustAndSize.DeepDish12:
                    pizzaPrice = deepDishPrice;
                    break;

                case CrustAndSize.HandmadePan12:
                    pizzaPrice = handmadePrice;
                    break;

                case CrustAndSize.CrunchyThin14:
                    pizzaPrice = crunchyPrice;
                    break;

                case CrustAndSize.BrooklynStyle14:
                    pizzaPrice = brooklynPrice;
                    break;

                case CrustAndSize.NYStyle16:
                    pizzaPrice = NYCPrice;
                    break;

            }
            

            totalPrice = pizzaPrice * Quantity;    

            return totalPrice;
        }

        
        #endregion
    }
}
