#nullable disable
/*
 * Project:         Pizza Orders Form
 * Date:            December 5th, 2023
 * Developed By:    E. P. Hubbs
 * Class Name:      OrdersMainForm - Presentation Layer
 * Uses:            Order and OrderManager class
 * Last Edited:     9/9/25
*/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Globalization;

namespace Program16
{
    public partial class OrdersMainForm : Form
    {
        public OrdersMainForm()
        {
            InitializeComponent();
        }

        private void OrdersMainForm_Load(object sender, EventArgs e)
        {
            //Attach the enum values to the dropdown
            
            cboPizzaType.DataSource = Enum.GetValues(typeof(CrustAndSize)); 
            

        }

        // declare a class/module level variable of type OrdersManager

        private OrderManager aPizzaManager;

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // declare local (i.e., method-level) variables

            string customerName, pizzaChoice;
            CrustAndSize pizzaType;
            int quantity;

            //validate data to make sure necessary data is being gathered

            if (txtCustomerName.Text == string.Empty)
            {
                MessageBox.Show("Customer Name is required", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCustomerName.Focus();
                return;
            }

            if (cboPizzaType.SelectedIndex == -1)
            {
                MessageBox.Show("Pizza Type is required", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboPizzaType.Focus();
                return;
            }

            if (cboChoice.SelectedIndex == -1)
            {
                MessageBox.Show("Pizza Choice is required", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboChoice.Focus();
                return;
            }

            // assign input data to variables

            customerName = txtCustomerName.Text;

            pizzaType = (CrustAndSize)cboPizzaType.SelectedValue;

            pizzaChoice = cboChoice.Text;

            quantity = Convert.ToInt32(nudQuantity.Value);



            // if it is not already instantiated, instantiate aPizzaManager 

            if (aPizzaManager is null)
            {
                aPizzaManager = new OrderManager();
            }

            // instantiate orders object and add it to the OrderList collection

            aPizzaManager.AddOrder(customerName, pizzaType, pizzaChoice, quantity);

            // display confirmation

            MessageBox.Show("Orders added", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // disable Create button

            btnCreate.Enabled = false;

            // enable the display menu items

            allOrdersToolStripMenuItem.Enabled = true;
            ordersSummaryToolStripMenuItem.Enabled = true;
            numberOfOrdersItemsToolStripMenuItem.Enabled = true;
        }

        private void allOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //creates a new object and instantiates it
            //create  a new instance of the form

            AllOrdersForm aForm = new AllOrdersForm();

            //set the ordersManager binding source data source property
            //tying it to a specific object of aPizzaManager class

            aForm.ordersManagerBindingSource.DataSource = aPizzaManager;

            //display the form to the user

            aForm.ShowDialog();

        }

        private void numberOfOrdersItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if the user hasn't made a selection from the combo box

            string aChoice = cboChoice.Text;

            //validate the selection

            if (string.IsNullOrEmpty(aChoice))
            {
                MessageBox.Show("Select Pizza Choice type", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //output the message informing the user of how many total order counts include that pizza choice

            string message = $"There is/are {aPizzaManager.GetOrdersCount(aChoice)} order(s) that include {aChoice}";

            MessageBox.Show(message, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }

        //resets all form inputs and reenables the create button so a new order can be added

        private void resetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtCustomerName.Clear();
            cboPizzaType.Text = string.Empty;
            cboPizzaType.SelectedIndex = -1;
            cboChoice.Text = string.Empty;
            cboChoice.SelectedIndex = -1;
            nudQuantity.Value = 0;


            txtCustomerName.Focus();
            btnCreate.Enabled = true;
        }

        //exit button to close the form window

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //whcn the summary is clicked, a new form window opens and displays the results of rthe total order, highest order, and average order methods

        private void ordersSummaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrdersSummaryForm aForm = new OrdersSummaryForm();

            aForm.lblHighest.Text = aPizzaManager.FindHighestOrderTotal().ToString("C2");
            aForm.lblTotal.Text = aPizzaManager.GetGrandOrderTotal().ToString("C2");
            aForm.lblAverage.Text = aPizzaManager.GetAverageOrderTotal().ToString("C2");

            //displays the form

            aForm.ShowDialog();

        }

        //method to allow the user to add a new pizza choice to the list of choices

        private void addPizzaChoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (cboChoice.Text == string.Empty)
            {
                MessageBox.Show("Enter a Pizza Choice", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newPizzaChoice = cboChoice.Text;  //assign the new category to be added to a variable
            bool duplicate = false;  // duplication indicator 

            //a foreach loop to iterate through the items in the list and check for possible duplication

            foreach (string aItem in cboChoice.Items) //for each item in the combo box
            {
                if (string.Equals(newPizzaChoice, aItem, StringComparison.OrdinalIgnoreCase)) //ignoring case, compare each member in the list to the member to be added
                {
                    duplicate = true; //if the category already exists in the list, set duplication indicator to true
                    break; //break out of the loop
                }
            }

            if (duplicate)  //if duplicate is true, new member is not added
            {
                MessageBox.Show("Pizza Choice not added", "Duplicate member", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboChoice.Text = string.Empty;
            }
            else  //otherwise, new member is added
            {
                TextInfo aTextInfo = new CultureInfo("en-US", false).TextInfo; //create a CultureInfo object and get its TextInfo property

                newPizzaChoice = aTextInfo.ToTitleCase(newPizzaChoice); //change the name of the new member to be added to proper case

                cboChoice.Items.Add(newPizzaChoice); //add the new member to the list
                MessageBox.Show("New Pizza Choice added", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboChoice.Text = string.Empty;
                cboChoice.SelectedIndex = -1;
            }
        }

        //method to allow the user to remove a pizza choice from the list of choices

        private void removePizzaChoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (cboChoice.SelectedIndex == -1)
            {
                MessageBox.Show("Enter a Pizza Choice to remove", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboChoice.Focus();
                return;
            }
            else
            {
                cboChoice.Items.RemoveAt(cboChoice.SelectedIndex);
                MessageBox.Show("Pizza Choice Removed", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboChoice.SelectedIndex = -1;
            }


        }



    }
}
