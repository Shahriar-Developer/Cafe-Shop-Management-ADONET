using MyProject.Forms;
using MyProject.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProject
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadProductSummary();
        }

        private void LoadProductSummary()
        {
            try
            {
                // Get Product Summary
                DataTable dt = DBHelper.ExecuteDataTable("SELECT COUNT(DISTINCT ProductCategoryId) as Categories, COUNT(*) as TotalProducts, SUM(AvailableQuantity) as TotalStock FROM Product;");

                // Get Low Stock Products (quantity < 10)
                DataTable lowStockDt = DBHelper.ExecuteDataTable("SELECT TOP 5 ProductName, AvailableQuantity, UnitPrice FROM Product WHERE AvailableQuantity < 10 ORDER BY AvailableQuantity ASC;");

                
                DataTable salesDt = DBHelper.ExecuteDataTable(@"
                    SELECT 
                        COUNT(DISTINCT OrderId) as TotalOrders,
                        COUNT(DISTINCT CustomerId) as UniqueCustomers,
                        ISNULL(SUM(TotalAmount), 0) as TotalRevenue,
                        ISNULL(AVG(TotalAmount), 0) as AvgOrderValue
                    FROM Orders;
                ");

                if (dt != null && dt.Rows.Count > 0)
                {
                    int categories = Convert.ToInt32(dt.Rows[0]["Categories"]);
                    int totalProducts = Convert.ToInt32(dt.Rows[0]["TotalProducts"]);
                    int totalStock = dt.Rows[0]["TotalStock"] == DBNull.Value ? 0 : Convert.ToInt32(dt.Rows[0]["TotalStock"]);

                    // Sales data
                    int totalOrders = 0;
                    int uniqueCustomers = 0;
                    decimal totalRevenue = 0;
                    decimal avgOrder = 0;

                    if (salesDt != null && salesDt.Rows.Count > 0)
                    {
                        totalOrders = Convert.ToInt32(salesDt.Rows[0]["TotalOrders"]);
                        uniqueCustomers = Convert.ToInt32(salesDt.Rows[0]["UniqueCustomers"]);
                        totalRevenue = salesDt.Rows[0]["TotalRevenue"] == DBNull.Value ? 0 : Convert.ToDecimal(salesDt.Rows[0]["TotalRevenue"]);
                        avgOrder = salesDt.Rows[0]["AvgOrderValue"] == DBNull.Value ? 0 : Convert.ToDecimal(salesDt.Rows[0]["AvgOrderValue"]);
                    }

                    // Populate Sales Panel
                    StringBuilder salesSummary = new StringBuilder();
                    salesSummary.AppendLine($"Total Orders:        {totalOrders,10}");
                    salesSummary.AppendLine($"Unique Customers:    {uniqueCustomers,10}");
                    salesSummary.AppendLine($"Total Revenue:       ৳{totalRevenue,9:F2}");
                    salesSummary.AppendLine($"Avg Order Value:     ৳{avgOrder,9:F2}");
                    lblSalesData.Text = salesSummary.ToString();

                    // Populate Inventory Panel
                    StringBuilder inventorySummary = new StringBuilder();
                    inventorySummary.AppendLine($"Total Categories:    {categories,10}");
                    inventorySummary.AppendLine($"Total Products:      {totalProducts,10}");
                    inventorySummary.AppendLine($"Total Stock Items:   {totalStock,10}");
                    lblInventoryData.Text = inventorySummary.ToString();

                    // Populate Low Stock Panel
                    if (lowStockDt != null && lowStockDt.Rows.Count > 0)
                    {
                        StringBuilder lowStockSummary = new StringBuilder();
                        foreach (DataRow row in lowStockDt.Rows)
                        {
                            string productName = row["ProductName"].ToString();
                            int qty = Convert.ToInt32(row["AvailableQuantity"]);
                            decimal price = Convert.ToDecimal(row["UnitPrice"]);
                            lowStockSummary.AppendLine($"  • {productName,-35} Qty: {qty,4}  |  Price: ৳{price,8:F2}");
                        }
                        lblLowStockData.Text = lowStockSummary.ToString();
                    }
                    else
                    {
                        lblLowStockData.Text = "  ✓ All products have sufficient stock!";
                    }
                }
            }
            catch (Exception ex)
            {
                lblSalesData.Text = "❌ Error loading sales data:\n" + ex.Message;
                lblInventoryData.Text = "❌ Error loading inventory data:\n" + ex.Message;
                lblLowStockData.Text = "❌ Error loading low stock data:\n" + ex.Message;
            }
        }

        private void productCategoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CategoryForm form = new CategoryForm();
            form.ShowDialog();
            LoadProductSummary();
        }

        private void dashboardViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DashboardForm form = new DashboardForm();
            form.ShowDialog();
        }

        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductForm form = new ProductForm();
            form.ShowDialog();
            LoadProductSummary();
        }

        private void orderManageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrderManagementForm form = new OrderManagementForm();
            form.ShowDialog();
            LoadProductSummary();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                // Show login form
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                
                // Hide main form instead of closing
                this.Hide();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Only exit if user explicitly closes the window
        }

        private void panelDashboard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void productListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductReport productReport = new ProductReport(); 
            productReport.Show();
            this.Hide();
        }

        private void categoryListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CategoryList categoryList = new CategoryList();
            categoryList.Show();
            this.Hide();
        }
    }
}
