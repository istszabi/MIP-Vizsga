namespace UMFST.MIP.Varianta1
{
    partial class MainWindow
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabBooks = new System.Windows.Forms.TabPage();
            this.restockButton = new System.Windows.Forms.Button();
            this.searchButton = new System.Windows.Forms.Button();
            this.searchTextBox1 = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tabOrders = new System.Windows.Forms.TabPage();
            this.itemsDataGridView3 = new System.Windows.Forms.DataGridView();
            this.orderDataGridView2 = new System.Windows.Forms.DataGridView();
            this.tabReports = new System.Windows.Forms.TabPage();
            this.bestSellingTextBox = new System.Windows.Forms.TextBox();
            this.lowStockListBox = new System.Windows.Forms.ListBox();
            this.totalSalesTextBox = new System.Windows.Forms.TextBox();
            this.exportReportButton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemsDataGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderDataGridView2)).BeginInit();
            this.tabReports.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabBooks);
            this.tabControl1.Controls.Add(this.tabOrders);
            this.tabControl1.Controls.Add(this.tabReports);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(660, 377);
            this.tabControl1.TabIndex = 0;
            // 
            // tabBooks
            // 
            this.tabBooks.Controls.Add(this.restockButton);
            this.tabBooks.Controls.Add(this.searchButton);
            this.tabBooks.Controls.Add(this.searchTextBox1);
            this.tabBooks.Controls.Add(this.dataGridView1);
            this.tabBooks.Location = new System.Drawing.Point(4, 25);
            this.tabBooks.Name = "tabBooks";
            this.tabBooks.Padding = new System.Windows.Forms.Padding(3);
            this.tabBooks.Size = new System.Drawing.Size(652, 348);
            this.tabBooks.TabIndex = 0;
            this.tabBooks.Text = "Books";
            this.tabBooks.UseVisualStyleBackColor = true;
            // 
            // restockButton
            // 
            this.restockButton.Location = new System.Drawing.Point(542, 319);
            this.restockButton.Name = "restockButton";
            this.restockButton.Size = new System.Drawing.Size(104, 23);
            this.restockButton.TabIndex = 3;
            this.restockButton.Text = "Restock +10";
            this.restockButton.UseVisualStyleBackColor = true;
            // 
            // searchButton
            // 
            this.searchButton.Location = new System.Drawing.Point(162, 318);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(75, 23);
            this.searchButton.TabIndex = 2;
            this.searchButton.Text = "Search";
            this.searchButton.UseVisualStyleBackColor = true;
            // 
            // searchTextBox1
            // 
            this.searchTextBox1.Location = new System.Drawing.Point(8, 319);
            this.searchTextBox1.Name = "searchTextBox1";
            this.searchTextBox1.Size = new System.Drawing.Size(100, 22);
            this.searchTextBox1.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(8, 7);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(638, 269);
            this.dataGridView1.TabIndex = 0;
            // 
            // tabOrders
            // 
            this.tabOrders.Controls.Add(this.itemsDataGridView3);
            this.tabOrders.Controls.Add(this.orderDataGridView2);
            this.tabOrders.Location = new System.Drawing.Point(4, 25);
            this.tabOrders.Name = "tabOrders";
            this.tabOrders.Padding = new System.Windows.Forms.Padding(3);
            this.tabOrders.Size = new System.Drawing.Size(652, 348);
            this.tabOrders.TabIndex = 1;
            this.tabOrders.Text = "Orders";
            this.tabOrders.UseVisualStyleBackColor = true;
            // 
            // itemsDataGridView3
            // 
            this.itemsDataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.itemsDataGridView3.Location = new System.Drawing.Point(8, 192);
            this.itemsDataGridView3.Name = "itemsDataGridView3";
            this.itemsDataGridView3.RowHeadersWidth = 51;
            this.itemsDataGridView3.RowTemplate.Height = 24;
            this.itemsDataGridView3.Size = new System.Drawing.Size(638, 150);
            this.itemsDataGridView3.TabIndex = 1;
            // 
            // orderDataGridView2
            // 
            this.orderDataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.orderDataGridView2.Location = new System.Drawing.Point(8, 8);
            this.orderDataGridView2.Name = "orderDataGridView2";
            this.orderDataGridView2.RowHeadersWidth = 51;
            this.orderDataGridView2.RowTemplate.Height = 24;
            this.orderDataGridView2.Size = new System.Drawing.Size(638, 150);
            this.orderDataGridView2.TabIndex = 0;
            // 
            // tabReports
            // 
            this.tabReports.Controls.Add(this.bestSellingTextBox);
            this.tabReports.Controls.Add(this.lowStockListBox);
            this.tabReports.Controls.Add(this.totalSalesTextBox);
            this.tabReports.Controls.Add(this.exportReportButton);
            this.tabReports.Controls.Add(this.label3);
            this.tabReports.Controls.Add(this.label2);
            this.tabReports.Controls.Add(this.label1);
            this.tabReports.Location = new System.Drawing.Point(4, 25);
            this.tabReports.Name = "tabReports";
            this.tabReports.Size = new System.Drawing.Size(652, 348);
            this.tabReports.TabIndex = 2;
            this.tabReports.Text = "Reports";
            this.tabReports.UseVisualStyleBackColor = true;
            // 
            // bestSellingTextBox
            // 
            this.bestSellingTextBox.Location = new System.Drawing.Point(201, 200);
            this.bestSellingTextBox.Name = "bestSellingTextBox";
            this.bestSellingTextBox.Size = new System.Drawing.Size(100, 22);
            this.bestSellingTextBox.TabIndex = 6;
            // 
            // lowStockListBox
            // 
            this.lowStockListBox.FormattingEnabled = true;
            this.lowStockListBox.ItemHeight = 16;
            this.lowStockListBox.Location = new System.Drawing.Point(201, 106);
            this.lowStockListBox.Name = "lowStockListBox";
            this.lowStockListBox.Size = new System.Drawing.Size(120, 84);
            this.lowStockListBox.TabIndex = 5;
            // 
            // totalSalesTextBox
            // 
            this.totalSalesTextBox.Location = new System.Drawing.Point(201, 31);
            this.totalSalesTextBox.Name = "totalSalesTextBox";
            this.totalSalesTextBox.Size = new System.Drawing.Size(100, 22);
            this.totalSalesTextBox.TabIndex = 4;
            // 
            // exportReportButton
            // 
            this.exportReportButton.Location = new System.Drawing.Point(48, 247);
            this.exportReportButton.Name = "exportReportButton";
            this.exportReportButton.Size = new System.Drawing.Size(113, 23);
            this.exportReportButton.TabIndex = 3;
            this.exportReportButton.Text = "Export report";
            this.exportReportButton.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(45, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Best Selling Book:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(45, 106);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Low Stock Books (<5):";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(45, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Total Sales:";
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "MainWindow";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainWindow_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabBooks.ResumeLayout(false);
            this.tabBooks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.itemsDataGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderDataGridView2)).EndInit();
            this.tabReports.ResumeLayout(false);
            this.tabReports.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabBooks;
        private System.Windows.Forms.TabPage tabOrders;
        private System.Windows.Forms.TabPage tabReports;
        private System.Windows.Forms.Button restockButton;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.TextBox searchTextBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView itemsDataGridView3;
        private System.Windows.Forms.DataGridView orderDataGridView2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox bestSellingTextBox;
        private System.Windows.Forms.ListBox lowStockListBox;
        private System.Windows.Forms.TextBox totalSalesTextBox;
        private System.Windows.Forms.Button exportReportButton;
    }
}

