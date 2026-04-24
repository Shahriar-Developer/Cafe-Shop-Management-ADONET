using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProject.Forms
{
    public partial class DashboardForm : Form
    {
        private int selectedCategoryId = 0;

        public DashboardForm()
        {
            InitializeComponent();
            SetupUI();
            LoadCategories();
        }

        private void SetupUI()
        {
            // Setup Categories Grid
            dgvCategories.AutoGenerateColumns = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.MultiSelect = false;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.BorderStyle = BorderStyle.Fixed3D;

            // Setup Products Grid
            dgvProducts.AutoGenerateColumns = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.Fixed3D;
        }

        private void LoadCategories()
        {
            try
            {
                string query = "SELECT ProductCategoryId, ProductCategoryName, ProductCategoryDescription FROM ProductCategory";
                DataTable dt = DBHelper.ExecuteDataTable(query);
                dgvCategories.DataSource = dt;
                
                // Auto-fit columns
                foreach (DataGridViewColumn col in dgvCategories.Columns)
                {
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductsByCategory(int categoryId)
        {
            try
            {
                string query = "SELECT ProductId, ProductName, Unit, UnitPrice, AvailableQuantity FROM Product WHERE ProductCategoryId = @CategoryId";
                SqlParameter[] parameters = {
                    new SqlParameter("@CategoryId", categoryId)
                };
                DataTable dt = DBHelper.ExecuteDataTable(query, parameters);
                dgvProducts.DataSource = dt;

                // Auto-fit columns
                foreach (DataGridViewColumn col in dgvProducts.Columns)
                {
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                lblCategoryTitle.Text = "Products in Selected Category";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                selectedCategoryId = Convert.ToInt32(row.Cells["ProductCategoryId"].Value);
                string categoryName = row.Cells["ProductCategoryName"].Value.ToString();
                
                lblCategoryTitle.Text = $"Products in '{categoryName}' Category";
                LoadProductsByCategory(selectedCategoryId);
            }
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            // Form load event
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
