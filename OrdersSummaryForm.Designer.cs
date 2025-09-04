namespace Program16
{
    partial class OrdersSummaryForm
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
            groupBox1 = new GroupBox();
            lblAverage = new Label();
            lblTotal = new Label();
            lblHighest = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnClose1 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblAverage);
            groupBox1.Controls.Add(lblTotal);
            groupBox1.Controls.Add(lblHighest);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(59, 40);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(298, 197);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Orders Summary";
            // 
            // lblAverage
            // 
            lblAverage.BorderStyle = BorderStyle.Fixed3D;
            lblAverage.Location = new Point(143, 89);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(100, 23);
            lblAverage.TabIndex = 5;
            // 
            // lblTotal
            // 
            lblTotal.BorderStyle = BorderStyle.Fixed3D;
            lblTotal.Location = new Point(143, 59);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(100, 23);
            lblTotal.TabIndex = 4;
            // 
            // lblHighest
            // 
            lblHighest.BorderStyle = BorderStyle.Fixed3D;
            lblHighest.Location = new Point(143, 28);
            lblHighest.Name = "lblHighest";
            lblHighest.Size = new Size(100, 23);
            lblHighest.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 90);
            label3.Name = "label3";
            label3.Size = new Size(114, 15);
            label3.TabIndex = 2;
            label3.Text = "Total Order Average:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 60);
            label2.Name = "label2";
            label2.Size = new Size(95, 15);
            label2.TabIndex = 1;
            label2.Text = "Total Order Sum:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 29);
            label1.Name = "label1";
            label1.Size = new Size(112, 15);
            label1.TabIndex = 0;
            label1.Text = "Highest Order Total:";
            // 
            // btnClose1
            // 
            btnClose1.Location = new Point(314, 260);
            btnClose1.Name = "btnClose1";
            btnClose1.Size = new Size(75, 23);
            btnClose1.TabIndex = 1;
            btnClose1.Text = "Close";
            btnClose1.UseVisualStyleBackColor = true;
            btnClose1.Click += btnClose1_Click;
            // 
            // OrdersSummaryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(421, 291);
            Controls.Add(btnClose1);
            Controls.Add(groupBox1);
            Name = "OrdersSummaryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pizza Orders Summary Form - Paul Hubbs";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        internal Label lblAverage;
        internal Label lblTotal;
        internal Label lblHighest;
        private Button btnClose1;
    }
}