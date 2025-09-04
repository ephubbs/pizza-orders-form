namespace Program16
{
    partial class AllOrdersForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            ordersManagerBindingSource = new BindingSource(components);
            dataGridView1 = new DataGridView();
            customerNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            pizzaTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            pizzaChoiceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            proteinGramsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            caloriesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)ordersManagerBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // ordersManagerBindingSource
            // 
            ordersManagerBindingSource.DataMember = "OrderList";
            ordersManagerBindingSource.DataSource = typeof(OrderManager);
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { customerNameDataGridViewTextBoxColumn, pizzaTypeDataGridViewTextBoxColumn, pizzaChoiceDataGridViewTextBoxColumn, proteinGramsDataGridViewTextBoxColumn, caloriesDataGridViewTextBoxColumn });
            dataGridView1.DataSource = ordersManagerBindingSource;
            dataGridView1.Location = new Point(5, 1);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(743, 353);
            dataGridView1.TabIndex = 0;
            // 
            // customerNameDataGridViewTextBoxColumn
            // 
            customerNameDataGridViewTextBoxColumn.DataPropertyName = "CustomerName";
            customerNameDataGridViewTextBoxColumn.HeaderText = "Customer Name";
            customerNameDataGridViewTextBoxColumn.Name = "customerNameDataGridViewTextBoxColumn";
            customerNameDataGridViewTextBoxColumn.ReadOnly = true;
            customerNameDataGridViewTextBoxColumn.Width = 150;
            // 
            // pizzaTypeDataGridViewTextBoxColumn
            // 
            pizzaTypeDataGridViewTextBoxColumn.DataPropertyName = "PizzaType";
            pizzaTypeDataGridViewTextBoxColumn.HeaderText = "Order Type";
            pizzaTypeDataGridViewTextBoxColumn.Name = "pizzaTypeDataGridViewTextBoxColumn";
            pizzaTypeDataGridViewTextBoxColumn.ReadOnly = true;
            pizzaTypeDataGridViewTextBoxColumn.Width = 150;
            // 
            // pizzaChoiceDataGridViewTextBoxColumn
            // 
            pizzaChoiceDataGridViewTextBoxColumn.DataPropertyName = "PizzaChoice";
            pizzaChoiceDataGridViewTextBoxColumn.HeaderText = "Pizza Choice";
            pizzaChoiceDataGridViewTextBoxColumn.Name = "pizzaChoiceDataGridViewTextBoxColumn";
            pizzaChoiceDataGridViewTextBoxColumn.ReadOnly = true;
            pizzaChoiceDataGridViewTextBoxColumn.Width = 150;
            // 
            // proteinGramsDataGridViewTextBoxColumn
            // 
            proteinGramsDataGridViewTextBoxColumn.DataPropertyName = "Quantity";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            proteinGramsDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            proteinGramsDataGridViewTextBoxColumn.HeaderText = "Quantity";
            proteinGramsDataGridViewTextBoxColumn.Name = "proteinGramsDataGridViewTextBoxColumn";
            proteinGramsDataGridViewTextBoxColumn.ReadOnly = true;
            proteinGramsDataGridViewTextBoxColumn.Width = 125;
            // 
            // caloriesDataGridViewTextBoxColumn
            // 
            caloriesDataGridViewTextBoxColumn.DataPropertyName = "OrderTotal";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "C2";
            dataGridViewCellStyle2.NullValue = null;
            caloriesDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            caloriesDataGridViewTextBoxColumn.HeaderText = "Order Total";
            caloriesDataGridViewTextBoxColumn.Name = "caloriesDataGridViewTextBoxColumn";
            caloriesDataGridViewTextBoxColumn.ReadOnly = true;
            caloriesDataGridViewTextBoxColumn.Width = 125;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(636, 370);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 23);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // AllOrdersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(749, 396);
            Controls.Add(btnClose);
            Controls.Add(dataGridView1);
            Name = "AllOrdersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "All Pizza Orders Items - Paul Hubbs";
            ((System.ComponentModel.ISupportInitialize)ordersManagerBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dataGridView1;
        private Button btnClose;
        internal BindingSource ordersManagerBindingSource;
        private DataGridViewTextBoxColumn customerNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn pizzaTypeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn pizzaChoiceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn proteinGramsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn caloriesDataGridViewTextBoxColumn;
    }
}