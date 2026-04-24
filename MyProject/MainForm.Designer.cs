namespace MyProject
{
    partial class MainForm
    {
    
        private System.ComponentModel.IContainer components = null;

       
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

 
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.StripMenuItem = new System.Windows.Forms.MenuStrip();
            this.CategoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productCategoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.product_toolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dashboardViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.categoryListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.orderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.orderManageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblHeading = new System.Windows.Forms.Label();
            this.panelDashboard = new System.Windows.Forms.Panel();
            this.panelLowStock = new System.Windows.Forms.Panel();
            this.lblLowStockTitle = new System.Windows.Forms.Label();
            this.lblLowStockData = new System.Windows.Forms.Label();
            this.panelInventory = new System.Windows.Forms.Panel();
            this.lblInventoryTitle = new System.Windows.Forms.Label();
            this.lblInventoryData = new System.Windows.Forms.Label();
            this.panelSales = new System.Windows.Forms.Panel();
            this.lblSalesTitle = new System.Windows.Forms.Label();
            this.lblSalesData = new System.Windows.Forms.Label();
            this.StripMenuItem.SuspendLayout();
            this.panelDashboard.SuspendLayout();
            this.panelLowStock.SuspendLayout();
            this.panelInventory.SuspendLayout();
            this.panelSales.SuspendLayout();
            this.SuspendLayout();
            // 
            // StripMenuItem
            // 
            this.StripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.StripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StripMenuItem.ForeColor = System.Drawing.Color.White;
            this.StripMenuItem.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.CategoryToolStripMenuItem,
            this.product_toolStripMenuItem,
            this.reportToolStripMenuItem,
            this.orderToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.StripMenuItem.Location = new System.Drawing.Point(0, 0);
            this.StripMenuItem.Name = "StripMenuItem";
            this.StripMenuItem.Size = new System.Drawing.Size(1184, 29);
            this.StripMenuItem.TabIndex = 2;
            this.StripMenuItem.Text = "Category";
            // 
            // CategoryToolStripMenuItem
            // 
            this.CategoryToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.productCategoryToolStripMenuItem});
            this.CategoryToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.CategoryToolStripMenuItem.Name = "CategoryToolStripMenuItem";
            this.CategoryToolStripMenuItem.Size = new System.Drawing.Size(119, 25);
            this.CategoryToolStripMenuItem.Text = "📂 Category";
            // 
            // productCategoryToolStripMenuItem
            // 
            this.productCategoryToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.productCategoryToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.productCategoryToolStripMenuItem.Name = "productCategoryToolStripMenuItem";
            this.productCategoryToolStripMenuItem.Size = new System.Drawing.Size(212, 26);
            this.productCategoryToolStripMenuItem.Text = "➕ Category Add";
            this.productCategoryToolStripMenuItem.Click += new System.EventHandler(this.productCategoryToolStripMenuItem_Click);
            // 
            // product_toolStripMenuItem
            // 
            this.product_toolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.productToolStripMenuItem});
            this.product_toolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.product_toolStripMenuItem.Name = "product_toolStripMenuItem";
            this.product_toolStripMenuItem.Size = new System.Drawing.Size(109, 25);
            this.product_toolStripMenuItem.Text = "🛒 Product";
            // 
            // productToolStripMenuItem
            // 
            this.productToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.productToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.productToolStripMenuItem.Name = "productToolStripMenuItem";
            this.productToolStripMenuItem.Size = new System.Drawing.Size(202, 26);
            this.productToolStripMenuItem.Text = "➕ Product Add";
            this.productToolStripMenuItem.Click += new System.EventHandler(this.productToolStripMenuItem_Click);
            // 
            // reportToolStripMenuItem
            // 
            this.reportToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dashboardViewToolStripMenuItem,
            this.categoryListToolStripMenuItem,
            this.productListToolStripMenuItem});
            this.reportToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            this.reportToolStripMenuItem.Size = new System.Drawing.Size(106, 25);
            this.reportToolStripMenuItem.Text = "📊 Reports";
            // 
            // dashboardViewToolStripMenuItem
            // 
            this.dashboardViewToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.dashboardViewToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.dashboardViewToolStripMenuItem.Name = "dashboardViewToolStripMenuItem";
            this.dashboardViewToolStripMenuItem.Size = new System.Drawing.Size(251, 26);
            this.dashboardViewToolStripMenuItem.Text = "📊 Category & Products";
            this.dashboardViewToolStripMenuItem.Click += new System.EventHandler(this.dashboardViewToolStripMenuItem_Click);
            // 
            // categoryListToolStripMenuItem
            // 
            this.categoryListToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.categoryListToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.categoryListToolStripMenuItem.Name = "categoryListToolStripMenuItem";
            this.categoryListToolStripMenuItem.Size = new System.Drawing.Size(251, 26);
            this.categoryListToolStripMenuItem.Text = "📋 Category List";
            this.categoryListToolStripMenuItem.Click += new System.EventHandler(this.categoryListToolStripMenuItem_Click);
            // 
            // productListToolStripMenuItem
            // 
            this.productListToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.productListToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.productListToolStripMenuItem.Name = "productListToolStripMenuItem";
            this.productListToolStripMenuItem.Size = new System.Drawing.Size(251, 26);
            this.productListToolStripMenuItem.Text = "📦 Product List";
            this.productListToolStripMenuItem.Click += new System.EventHandler(this.productListToolStripMenuItem_Click);
            // 
            // orderToolStripMenuItem
            // 
            this.orderToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.orderManageToolStripMenuItem});
            this.orderToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.orderToolStripMenuItem.Name = "orderToolStripMenuItem";
            this.orderToolStripMenuItem.Size = new System.Drawing.Size(92, 25);
            this.orderToolStripMenuItem.Text = "📦 Order";
            // 
            // orderManageToolStripMenuItem
            // 
            this.orderManageToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.orderManageToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.orderManageToolStripMenuItem.Name = "orderManageToolStripMenuItem";
            this.orderManageToolStripMenuItem.Size = new System.Drawing.Size(253, 26);
            this.orderManageToolStripMenuItem.Text = "📋 Order Management";
            this.orderManageToolStripMenuItem.Click += new System.EventHandler(this.orderManageToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.logoutToolStripMenuItem});
            this.exitToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(95, 25);
            this.exitToolStripMenuItem.Text = "🚪 Admin";
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.logoutToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(223, 26);
            this.logoutToolStripMenuItem.Text = "🚪 Logout to Login";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // lblHeading
            // 
            this.lblHeading.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblHeading.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblHeading.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.White;
            this.lblHeading.Image = ((System.Drawing.Image)(resources.GetObject("lblHeading.Image")));
            this.lblHeading.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeading.Location = new System.Drawing.Point(0, 29);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(1184, 106);
            this.lblHeading.TabIndex = 3;
            this.lblHeading.Text = "☕ Welcome to Shahriar\'s Cafe Shop  ";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelDashboard
            // 
            this.panelDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
            this.panelDashboard.BackgroundImage = global::MyProject.Properties.Resources.Cafe_Cover;
            this.panelDashboard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelDashboard.Controls.Add(this.panelLowStock);
            this.panelDashboard.Controls.Add(this.panelInventory);
            this.panelDashboard.Controls.Add(this.panelSales);
            this.panelDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDashboard.Location = new System.Drawing.Point(0, 135);
            this.panelDashboard.Name = "panelDashboard";
            this.panelDashboard.Padding = new System.Windows.Forms.Padding(15);
            this.panelDashboard.Size = new System.Drawing.Size(1184, 526);
            this.panelDashboard.TabIndex = 4;
            this.panelDashboard.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDashboard_Paint);
            // 
            // panelLowStock
            // 
            this.panelLowStock.BackColor = System.Drawing.Color.White;
            this.panelLowStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLowStock.Controls.Add(this.lblLowStockTitle);
            this.panelLowStock.Controls.Add(this.lblLowStockData);
            this.panelLowStock.Location = new System.Drawing.Point(30, 281);
            this.panelLowStock.Name = "panelLowStock";
            this.panelLowStock.Size = new System.Drawing.Size(1154, 207);
            this.panelLowStock.TabIndex = 2;
            // 
            // lblLowStockTitle
            // 
            this.lblLowStockTitle.AutoSize = true;
            this.lblLowStockTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblLowStockTitle.Location = new System.Drawing.Point(15, 15);
            this.lblLowStockTitle.Name = "lblLowStockTitle";
            this.lblLowStockTitle.Size = new System.Drawing.Size(237, 24);
            this.lblLowStockTitle.TabIndex = 1;
            this.lblLowStockTitle.Text = "⚠️  LOW STOCK ALERT";
            // 
            // lblLowStockData
            // 
            this.lblLowStockData.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLowStockData.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblLowStockData.Location = new System.Drawing.Point(15, 45);
            this.lblLowStockData.Name = "lblLowStockData";
            this.lblLowStockData.Size = new System.Drawing.Size(1124, 155);
            this.lblLowStockData.TabIndex = 0;
            this.lblLowStockData.Text = "Loading...";
            // 
            // panelInventory
            // 
            this.panelInventory.BackColor = System.Drawing.Color.White;
            this.panelInventory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelInventory.Controls.Add(this.lblInventoryTitle);
            this.panelInventory.Controls.Add(this.lblInventoryData);
            this.panelInventory.Location = new System.Drawing.Point(615, 109);
            this.panelInventory.Name = "panelInventory";
            this.panelInventory.Size = new System.Drawing.Size(569, 155);
            this.panelInventory.TabIndex = 1;
            // 
            // lblInventoryTitle
            // 
            this.lblInventoryTitle.AutoSize = true;
            this.lblInventoryTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInventoryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblInventoryTitle.Location = new System.Drawing.Point(15, 15);
            this.lblInventoryTitle.Name = "lblInventoryTitle";
            this.lblInventoryTitle.Size = new System.Drawing.Size(265, 24);
            this.lblInventoryTitle.TabIndex = 1;
            this.lblInventoryTitle.Text = "📦 INVENTORY SUMMARY";
            // 
            // lblInventoryData
            // 
            this.lblInventoryData.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInventoryData.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblInventoryData.Location = new System.Drawing.Point(15, 45);
            this.lblInventoryData.Name = "lblInventoryData";
            this.lblInventoryData.Size = new System.Drawing.Size(539, 105);
            this.lblInventoryData.TabIndex = 0;
            this.lblInventoryData.Text = "Loading...";
            // 
            // panelSales
            // 
            this.panelSales.BackColor = System.Drawing.Color.White;
            this.panelSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSales.Controls.Add(this.lblSalesTitle);
            this.panelSales.Controls.Add(this.lblSalesData);
            this.panelSales.Location = new System.Drawing.Point(35, 109);
            this.panelSales.Name = "panelSales";
            this.panelSales.Size = new System.Drawing.Size(569, 155);
            this.panelSales.TabIndex = 0;
            // 
            // lblSalesTitle
            // 
            this.lblSalesTitle.AutoSize = true;
            this.lblSalesTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblSalesTitle.Location = new System.Drawing.Point(15, 15);
            this.lblSalesTitle.Name = "lblSalesTitle";
            this.lblSalesTitle.Size = new System.Drawing.Size(210, 24);
            this.lblSalesTitle.TabIndex = 1;
            this.lblSalesTitle.Text = "📈 SALES SUMMARY";
            // 
            // lblSalesData
            // 
            this.lblSalesData.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesData.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblSalesData.Location = new System.Drawing.Point(15, 45);
            this.lblSalesData.Name = "lblSalesData";
            this.lblSalesData.Size = new System.Drawing.Size(539, 105);
            this.lblSalesData.TabIndex = 0;
            this.lblSalesData.Text = "Loading...";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.panelDashboard);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.StripMenuItem);
            this.MainMenuStrip = this.StripMenuItem;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Cafe Shop  Management System";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.StripMenuItem.ResumeLayout(false);
            this.StripMenuItem.PerformLayout();
            this.panelDashboard.ResumeLayout(false);
            this.panelLowStock.ResumeLayout(false);
            this.panelLowStock.PerformLayout();
            this.panelInventory.ResumeLayout(false);
            this.panelInventory.PerformLayout();
            this.panelSales.ResumeLayout(false);
            this.panelSales.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip StripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CategoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productCategoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem product_toolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem categoryListToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productListToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dashboardViewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem orderToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem orderManageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Panel panelDashboard;
        private System.Windows.Forms.Panel panelSales;
        private System.Windows.Forms.Label lblSalesTitle;
        private System.Windows.Forms.Label lblSalesData;
        private System.Windows.Forms.Panel panelInventory;
        private System.Windows.Forms.Label lblInventoryTitle;
        private System.Windows.Forms.Label lblInventoryData;
        private System.Windows.Forms.Panel panelLowStock;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.Label lblLowStockData;
    }
}