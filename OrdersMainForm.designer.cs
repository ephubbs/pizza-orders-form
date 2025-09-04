namespace Program16
{
    partial class OrdersMainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grpOrdersInfo = new GroupBox();
            label7 = new Label();
            cboChoice = new ComboBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            addDToolStripMenuItem = new ToolStripMenuItem();
            removePizzaChoiceToolStripMenuItem1 = new ToolStripMenuItem();
            label6 = new Label();
            cboPizzaType = new ComboBox();
            label5 = new Label();
            btnCreate = new Button();
            txtCustomerName = new TextBox();
            label4 = new Label();
            nudQuantity = new NumericUpDown();
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            displayToolStripMenuItem = new ToolStripMenuItem();
            allOrdersToolStripMenuItem = new ToolStripMenuItem();
            numberOfOrdersItemsToolStripMenuItem = new ToolStripMenuItem();
            ordersSummaryToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            resetToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            addPizzaChoiceToolStripMenuItem = new ToolStripMenuItem();
            removePizzaChoiceToolStripMenuItem = new ToolStripMenuItem();
            grpOrdersInfo.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // grpOrdersInfo
            // 
            grpOrdersInfo.Controls.Add(label7);
            grpOrdersInfo.Controls.Add(cboChoice);
            grpOrdersInfo.Controls.Add(label6);
            grpOrdersInfo.Controls.Add(cboPizzaType);
            grpOrdersInfo.Controls.Add(label5);
            grpOrdersInfo.Controls.Add(btnCreate);
            grpOrdersInfo.Controls.Add(txtCustomerName);
            grpOrdersInfo.Controls.Add(label4);
            grpOrdersInfo.Controls.Add(nudQuantity);
            grpOrdersInfo.Controls.Add(label1);
            grpOrdersInfo.FlatStyle = FlatStyle.Popup;
            grpOrdersInfo.Location = new Point(10, 39);
            grpOrdersInfo.Margin = new Padding(2);
            grpOrdersInfo.Name = "grpOrdersInfo";
            grpOrdersInfo.Padding = new Padding(2);
            grpOrdersInfo.Size = new Size(361, 322);
            grpOrdersInfo.TabIndex = 7;
            grpOrdersInfo.TabStop = false;
            grpOrdersInfo.Text = "Orders Info:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 287);
            label7.Name = "label7";
            label7.Size = new Size(168, 17);
            label7.TabIndex = 17;
            label7.Text = "Designed by: Paul Hubbs";
            // 
            // cboChoice
            // 
            cboChoice.ContextMenuStrip = contextMenuStrip1;
            cboChoice.FormattingEnabled = true;
            cboChoice.Items.AddRange(new object[] { "Philly Cheese Steak", "Pacific Veggie", "Honolulu Hawaiian", "Cali Chicken Ranch", "Ultimate Pepperoni", "Wisconsin 6 Cheese", "Spinach and Feta" });
            cboChoice.Location = new Point(140, 105);
            cboChoice.Margin = new Padding(2);
            cboChoice.Name = "cboChoice";
            cboChoice.Size = new Size(195, 24);
            cboChoice.TabIndex = 16;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { addDToolStripMenuItem, removePizzaChoiceToolStripMenuItem1 });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(187, 48);
            // 
            // addDToolStripMenuItem
            // 
            addDToolStripMenuItem.Name = "addDToolStripMenuItem";
            addDToolStripMenuItem.Size = new Size(186, 22);
            addDToolStripMenuItem.Text = "Add Pizza Choice";
            addDToolStripMenuItem.Click += addPizzaChoiceToolStripMenuItem_Click;
            // 
            // removePizzaChoiceToolStripMenuItem1
            // 
            removePizzaChoiceToolStripMenuItem1.Name = "removePizzaChoiceToolStripMenuItem1";
            removePizzaChoiceToolStripMenuItem1.Size = new Size(186, 22);
            removePizzaChoiceToolStripMenuItem1.Text = "Remove Pizza Choice";
            removePizzaChoiceToolStripMenuItem1.Click += removePizzaChoiceToolStripMenuItem_Click;
            // 
            // label6
            // 
            label6.Location = new Point(6, 109);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(122, 24);
            label6.TabIndex = 15;
            label6.Text = "Pizza Choice:";
            // 
            // cboPizzaType
            // 
            cboPizzaType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPizzaType.FormattingEnabled = true;
            cboPizzaType.Location = new Point(140, 67);
            cboPizzaType.Margin = new Padding(2);
            cboPizzaType.Name = "cboPizzaType";
            cboPizzaType.Size = new Size(195, 24);
            cboPizzaType.TabIndex = 14;
            // 
            // label5
            // 
            label5.Location = new Point(6, 71);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(101, 24);
            label5.TabIndex = 13;
            label5.Text = "Pizza Type:";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(119, 197);
            btnCreate.Margin = new Padding(2);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(150, 35);
            btnCreate.TabIndex = 0;
            btnCreate.Text = "&Add Order";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(140, 28);
            txtCustomerName.Margin = new Padding(2);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(198, 23);
            txtCustomerName.TabIndex = 0;
            // 
            // label4
            // 
            label4.Location = new Point(6, 28);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(66, 24);
            label4.TabIndex = 9;
            label4.Text = "Name:";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(140, 142);
            nudQuantity.Margin = new Padding(2);
            nudQuantity.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(95, 23);
            nudQuantity.TabIndex = 6;
            nudQuantity.TextAlign = HorizontalAlignment.Right;
            // 
            // label1
            // 
            label1.Location = new Point(6, 144);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(77, 24);
            label1.TabIndex = 0;
            label1.Text = "Quantity:";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { displayToolStripMenuItem, editToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(388, 24);
            menuStrip1.TabIndex = 8;
            menuStrip1.Text = "menuStrip1";
            // 
            // displayToolStripMenuItem
            // 
            displayToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { allOrdersToolStripMenuItem, numberOfOrdersItemsToolStripMenuItem, ordersSummaryToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
            displayToolStripMenuItem.Name = "displayToolStripMenuItem";
            displayToolStripMenuItem.Size = new Size(57, 20);
            displayToolStripMenuItem.Text = "Display";
            // 
            // allOrdersToolStripMenuItem
            // 
            allOrdersToolStripMenuItem.Enabled = false;
            allOrdersToolStripMenuItem.Name = "allOrdersToolStripMenuItem";
            allOrdersToolStripMenuItem.Size = new Size(257, 22);
            allOrdersToolStripMenuItem.Text = "All Orders";
            allOrdersToolStripMenuItem.Click += allOrdersToolStripMenuItem_Click;
            // 
            // numberOfOrdersItemsToolStripMenuItem
            // 
            numberOfOrdersItemsToolStripMenuItem.Enabled = false;
            numberOfOrdersItemsToolStripMenuItem.Name = "numberOfOrdersItemsToolStripMenuItem";
            numberOfOrdersItemsToolStripMenuItem.Size = new Size(257, 22);
            numberOfOrdersItemsToolStripMenuItem.Text = "Number of Orders for Pizza Choice";
            numberOfOrdersItemsToolStripMenuItem.Click += numberOfOrdersItemsToolStripMenuItem_Click;
            // 
            // ordersSummaryToolStripMenuItem
            // 
            ordersSummaryToolStripMenuItem.Enabled = false;
            ordersSummaryToolStripMenuItem.Name = "ordersSummaryToolStripMenuItem";
            ordersSummaryToolStripMenuItem.Size = new Size(257, 22);
            ordersSummaryToolStripMenuItem.Text = "Orders Summary";
            ordersSummaryToolStripMenuItem.Click += ordersSummaryToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(254, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(257, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { resetToolStripMenuItem, toolStripSeparator2, addPizzaChoiceToolStripMenuItem, removePizzaChoiceToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 20);
            editToolStripMenuItem.Text = "Edit";
            // 
            // resetToolStripMenuItem
            // 
            resetToolStripMenuItem.Name = "resetToolStripMenuItem";
            resetToolStripMenuItem.Size = new Size(186, 22);
            resetToolStripMenuItem.Text = "Reset for Next Order";
            resetToolStripMenuItem.Click += resetToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(183, 6);
            // 
            // addPizzaChoiceToolStripMenuItem
            // 
            addPizzaChoiceToolStripMenuItem.Name = "addPizzaChoiceToolStripMenuItem";
            addPizzaChoiceToolStripMenuItem.Size = new Size(186, 22);
            addPizzaChoiceToolStripMenuItem.Text = "Add Pizza Choice";
            addPizzaChoiceToolStripMenuItem.Click += addPizzaChoiceToolStripMenuItem_Click;
            // 
            // removePizzaChoiceToolStripMenuItem
            // 
            removePizzaChoiceToolStripMenuItem.Name = "removePizzaChoiceToolStripMenuItem";
            removePizzaChoiceToolStripMenuItem.Size = new Size(186, 22);
            removePizzaChoiceToolStripMenuItem.Text = "Remove Pizza Choice";
            removePizzaChoiceToolStripMenuItem.Click += removePizzaChoiceToolStripMenuItem_Click;
            // 
            // OrdersMainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(388, 372);
            Controls.Add(grpOrdersInfo);
            Controls.Add(menuStrip1);
            Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(6, 5, 6, 5);
            Name = "OrdersMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pizza Order Form";
            Load += OrdersMainForm_Load;
            grpOrdersInfo.ResumeLayout(false);
            grpOrdersInfo.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox grpOrdersInfo;
        private ComboBox cboPizzaType;
        private Label label5;
        private Button btnCreate;
        private TextBox txtCustomerName;
        private Label label4;
        private NumericUpDown nudQuantity;
        private Label label1;
        private ComboBox cboChoice;
        private Label label6;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem displayToolStripMenuItem;
        private ToolStripMenuItem allOrdersToolStripMenuItem;
        private ToolStripMenuItem numberOfOrdersItemsToolStripMenuItem;
        private ToolStripMenuItem ordersSummaryToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem resetToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem addPizzaChoiceToolStripMenuItem;
        private ToolStripMenuItem removePizzaChoiceToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem addDToolStripMenuItem;
        private ToolStripMenuItem removePizzaChoiceToolStripMenuItem1;
        private Label label7;
    }
}

