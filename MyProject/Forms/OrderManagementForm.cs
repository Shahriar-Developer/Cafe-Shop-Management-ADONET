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
    public partial class OrderManagementForm : Form
    {
        // Variables for managing state
        private int selectedOrderId = 0;
        private int editingOrderDetailIndex = -1;
        private DataTable orderItemsTable;

        public OrderManagementForm()
        {
            InitializeComponent();
            InitializeOrderItemsTable();
            LoadCategories();
            LoadAllOrders();
            SetupDataGridViews();
        }

        #region Initialization Methods

        private void InitializeOrderItemsTable()
        {
            orderItemsTable = new DataTable();
            orderItemsTable.Columns.Add("ProductId", typeof(int));
            orderItemsTable.Columns.Add("ProductName", typeof(string));
            orderItemsTable.Columns.Add("OrderQuantity", typeof(int));
            orderItemsTable.Columns.Add("Unit", typeof(string));
            orderItemsTable.Columns.Add("UnitPrice", typeof(decimal));
            orderItemsTable.Columns.Add("Amount", typeof(decimal));
            orderItemsTable.Columns.Add("AvailableQuantity", typeof(int));

            dgvOrderItems.DataSource = orderItemsTable;
        }

        private void SetupDataGridViews()
        {
            // Setup Order Items Grid
            dgvOrderItems.AutoGenerateColumns = true;
            dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderItems.MultiSelect = false;
            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.ReadOnly = true;

            // Setup All Orders Grid
            dgvAllOrders.AutoGenerateColumns = true;
            dgvAllOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAllOrders.MultiSelect = false;
            dgvAllOrders.AllowUserToAddRows = false;
            dgvAllOrders.ReadOnly = true;
        }

        #endregion

        #region Load Data Methods

        private void LoadCategories()
        {
            try
            {
                string query = "SELECT ProductCategoryId, ProductCategoryName FROM ProductCategory";
                DataTable dt = DBHelper.ExecuteDataTable(query);

                cmbCategory.DataSource = dt;
                cmbCategory.DisplayMember = "ProductCategoryName";
                cmbCategory.ValueMember = "ProductCategoryId";
                cmbCategory.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedIndex != -1)
            {
                LoadProducts(Convert.ToInt32(cmbCategory.SelectedValue));
            }
            else
            {
                cmbProduct.DataSource = null;
            }
        }

        private void LoadProducts(int categoryId)
        {
            try
            {
                string query = @"SELECT ProductId, ProductName, Unit, UnitPrice, AvailableQuantity 
                                FROM Product 
                                WHERE ProductCategoryId = @CategoryId AND AvailableQuantity > 0";

                SqlParameter[] parameters = {
                    new SqlParameter("@CategoryId", categoryId)
                };

                DataTable dt = DBHelper.ExecuteDataTable(query, parameters);

                cmbProduct.DataSource = dt;
                cmbProduct.DisplayMember = "ProductName";
                cmbProduct.ValueMember = "ProductId";
                cmbProduct.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex != -1)
            {
                DataRowView row = (DataRowView)cmbProduct.SelectedItem;
                txtUnit.Text = row["Unit"].ToString();
                txtUnitPrice.Text = row["UnitPrice"].ToString();
                lblAvailableQty.Text = "Available: " + row["AvailableQuantity"].ToString();

                // Auto calculate amount when quantity is entered
                CalculateAmount();
            }
            else
            {
                txtUnit.Text = "";
                txtUnitPrice.Text = "";
                lblAvailableQty.Text = "Available: 0";
            }
        }

        private void LoadAllOrders()
        {
            try
            {
                // IMPROVED: Explicit OrderDate to track when orders were created
                string query = @"SELECT o.OrderId, c.CustomerName, c.ContactNumber, 
                                o.OrderDate, o.TotalAmount, c.CustomerId
                                FROM Orders o
                                INNER JOIN Customer c ON o.CustomerId = c.CustomerId
                                ORDER BY o.OrderDate DESC";

                DataTable dt = DBHelper.ExecuteDataTable(query);

                // IMPROVED: Validate result before binding
                if (dt == null || dt.Rows.Count == 0)
                {
                    // Clear grid but don't show error - it's OK to have no orders
                    dgvAllOrders.DataSource = null;
                    return;
                }

                // IMPROVED: Validate column structure
                ValidateOrderListColumns(dt);

                dgvAllOrders.DataSource = dt;

                // IMPROVED: Format columns for better display
                if (dgvAllOrders.Columns["OrderDate"] != null)
                {
                    dgvAllOrders.Columns["OrderDate"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                }

                if (dgvAllOrders.Columns["TotalAmount"] != null)
                {
                    dgvAllOrders.Columns["TotalAmount"].DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadAllOrders Error: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show("Error loading orders: " + ex.Message + "\nCheck system logs for details.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// IMPROVED: Validate that Orders result set has expected columns
        /// </summary>
        private void ValidateOrderListColumns(DataTable dt)
        {
            string[] requiredColumns = { "OrderId", "CustomerName", "ContactNumber", "OrderDate", "TotalAmount", "CustomerId" };

            foreach (string columnName in requiredColumns)
            {
                if (!dt.Columns.Contains(columnName))
                {
                    throw new InvalidOperationException($"LoadAllOrders: Missing required column: {columnName}");
                }
            }
        }

        #endregion

        #region Product Management Methods

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            CalculateAmount();
        }

        private void CalculateAmount()
        {
            if (decimal.TryParse(txtUnitPrice.Text, out decimal price) &&
                int.TryParse(txtQuantity.Text, out int quantity))
            {
                decimal amount = price * quantity;
                txtAmount.Text = amount.ToString("F2");
            }
            else
            {
                txtAmount.Text = "0.00";
            }
        }

        private void btnAddToOrder_Click(object sender, EventArgs e)
        {
            if (!ValidateProductInput())
                return;

            try
            {
                DataRowView selectedProduct = (DataRowView)cmbProduct.SelectedItem;
                int productId = Convert.ToInt32(selectedProduct["ProductId"]);
                string productName = selectedProduct["ProductName"].ToString();
                int availableQty = Convert.ToInt32(selectedProduct["AvailableQuantity"]);
                int orderQty = int.Parse(txtQuantity.Text);
                decimal unitPrice = decimal.Parse(txtUnitPrice.Text);
                decimal amount = decimal.Parse(txtAmount.Text);

                // Check if product already exists in order
                DataRow[] existingRows = orderItemsTable.Select($"ProductId = {productId}");

                if (existingRows.Length > 0)
                {
                    // Update existing item
                    int currentQty = Convert.ToInt32(existingRows[0]["OrderQuantity"]);
                    int newQty = currentQty + orderQty;

                    if (newQty > availableQty)
                    {
                        MessageBox.Show($"Total quantity ({newQty}) exceeds available quantity ({availableQty})!",
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    existingRows[0]["OrderQuantity"] = newQty;
                    existingRows[0]["Amount"] = newQty * unitPrice;
                }
                else
                {
                    // Add new item
                    DataRow row = orderItemsTable.NewRow();
                    row["ProductId"] = productId;
                    row["ProductName"] = productName;
                    row["OrderQuantity"] = orderQty;
                    row["Unit"] = txtUnit.Text;
                    row["UnitPrice"] = unitPrice;
                    row["Amount"] = amount;
                    row["AvailableQuantity"] = availableQty;
                    orderItemsTable.Rows.Add(row);
                }

                UpdateTotalAmount();
                ClearProductFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvOrderItems.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Remove this item from order?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    dgvOrderItems.Rows.RemoveAt(dgvOrderItems.SelectedRows[0].Index);
                    UpdateTotalAmount();
                }
            }
            else
            {
                MessageBox.Show("Please select an item to remove", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvOrderItems_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Load item for editing
                DataGridViewRow row = dgvOrderItems.Rows[e.RowIndex];

                int productId = Convert.ToInt32(row.Cells["ProductId"].Value);

                // Find and select the category first
                // Then select the product
                // Load quantity and other details

                txtQuantity.Text = row.Cells["OrderQuantity"].Value.ToString();
                txtUnit.Text = row.Cells["Unit"].Value.ToString();
                txtUnitPrice.Text = row.Cells["UnitPrice"].Value.ToString();
                txtAmount.Text = row.Cells["Amount"].Value.ToString();

                editingOrderDetailIndex = e.RowIndex;
                btnAddToOrder.Text = "Update Item";
            }
        }

        #endregion

        #region Order Management Methods

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (!ValidateOrder())
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(DBHelper.GetConnectionString()))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Step 1: Insert or Update Customer
                        int customerId = SaveCustomer(conn, transaction);

                        if (selectedOrderId == 0)
                        {
                            // New Order
                            // Step 2: Insert Order
                            int orderId = InsertOrder(customerId, conn, transaction);

                            // Step 3: Insert Order Details
                            InsertOrderDetails(orderId, conn, transaction);

                            // Step 4: Update Product Quantities
                            UpdateProductQuantities(conn, transaction);

                            transaction.Commit();
                            MessageBox.Show("Order placed successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // Update Existing Order
                            // Step 1: Restore old quantities
                            RestoreProductQuantities(selectedOrderId, conn, transaction);

                            // Step 2: Delete old order details
                            DeleteOrderDetails(selectedOrderId, conn, transaction);

                            // Step 3: Update order
                            UpdateOrder(selectedOrderId, customerId, conn, transaction);

                            // Step 4: Insert new order details
                            InsertOrderDetails(selectedOrderId, conn, transaction);

                            // Step 5: Update product quantities with new values
                            UpdateProductQuantities(conn, transaction);

                            transaction.Commit();
                            MessageBox.Show("Order updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        ClearAll();
                        LoadAllOrders();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Transaction failed: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing order: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int SaveCustomer(SqlConnection conn, SqlTransaction transaction)
        {
            int customerId = 0;

            // Check if customer exists
            string checkQuery = @"SELECT CustomerId FROM Customer 
                                 WHERE ContactNumber = @ContactNumber";

            SqlParameter[] checkParams = {
                new SqlParameter("@ContactNumber", txtContactNumber.Text.Trim())
            };

            using (SqlCommand cmd = new SqlCommand(checkQuery, conn, transaction))
            {
                cmd.Parameters.AddRange(checkParams);
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    customerId = Convert.ToInt32(result);

                    // Update customer info
                    string updateQuery = @"UPDATE Customer 
                                          SET CustomerName = @Name, ContactAddress = @Address 
                                          WHERE CustomerId = @Id";

                    SqlParameter[] updateParams = {
                        new SqlParameter("@Name", txtCustomerName.Text.Trim()),
                        new SqlParameter("@Address", txtAddress.Text.Trim()),
                        new SqlParameter("@Id", customerId)
                    };

                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn, transaction))
                    {
                        updateCmd.Parameters.AddRange(updateParams);
                        updateCmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    // Insert new customer
                    string insertQuery = @"INSERT INTO Customer (CustomerName, ContactNumber, ContactAddress) 
                                          VALUES (@Name, @Contact, @Address); 
                                          SELECT SCOPE_IDENTITY();";

                    SqlParameter[] insertParams = {
                        new SqlParameter("@Name", txtCustomerName.Text.Trim()),
                        new SqlParameter("@Contact", txtContactNumber.Text.Trim()),
                        new SqlParameter("@Address", txtAddress.Text.Trim())
                    };

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction))
                    {
                        insertCmd.Parameters.AddRange(insertParams);
                        customerId = Convert.ToInt32(insertCmd.ExecuteScalar());
                    }
                }
            }

            return customerId;
        }

        private int InsertOrder(int customerId, SqlConnection conn, SqlTransaction transaction)
        {
            string query = @"INSERT INTO Orders (CustomerId, TotalAmount) 
                            VALUES (@CustomerId, @TotalAmount); 
                            SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = {
                new SqlParameter("@CustomerId", customerId),
                new SqlParameter("@TotalAmount", decimal.Parse(txtTotalAmount.Text))
            };

            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddRange(parameters);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void UpdateOrder(int orderId, int customerId, SqlConnection conn, SqlTransaction transaction)
        {
            string query = @"UPDATE Orders 
                            SET CustomerId = @CustomerId, TotalAmount = @TotalAmount 
                            WHERE OrderId = @OrderId";

            SqlParameter[] parameters = {
                new SqlParameter("@CustomerId", customerId),
                new SqlParameter("@TotalAmount", decimal.Parse(txtTotalAmount.Text)),
                new SqlParameter("@OrderId", orderId)
            };

            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddRange(parameters);
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertOrderDetails(int orderId, SqlConnection conn, SqlTransaction transaction)
        {
            string query = @"INSERT INTO OrderDetails (OrderId, ProductId, OrderQuantity, UnitPrice, Amount) 
                            VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @Amount)";

            foreach (DataRow row in orderItemsTable.Rows)
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@OrderId", orderId),
                    new SqlParameter("@ProductId", row["ProductId"]),
                    new SqlParameter("@Quantity", row["OrderQuantity"]),
                    new SqlParameter("@UnitPrice", row["UnitPrice"]),
                    new SqlParameter("@Amount", row["Amount"])
                };

                using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                {
                    cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void DeleteOrderDetails(int orderId, SqlConnection conn, SqlTransaction transaction)
        {
            string query = "DELETE FROM OrderDetails WHERE OrderId = @OrderId";

            SqlParameter[] parameters = {
                new SqlParameter("@OrderId", orderId)
            };

            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddRange(parameters);
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateProductQuantities(SqlConnection conn, SqlTransaction transaction)
        {
            string query = @"UPDATE Product 
                            SET AvailableQuantity = AvailableQuantity - @Quantity 
                            WHERE ProductId = @ProductId";

            foreach (DataRow row in orderItemsTable.Rows)
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@Quantity", row["OrderQuantity"]),
                    new SqlParameter("@ProductId", row["ProductId"])
                };

                using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                {
                    cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void RestoreProductQuantities(int orderId, SqlConnection conn, SqlTransaction transaction)
        {
            string query = @"UPDATE Product 
                            SET AvailableQuantity = AvailableQuantity + od.OrderQuantity
                            FROM Product p
                            INNER JOIN OrderDetails od ON p.ProductId = od.ProductId
                            WHERE od.OrderId = @OrderId";

            SqlParameter[] parameters = {
                new SqlParameter("@OrderId", orderId)
            };

            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddRange(parameters);
                cmd.ExecuteNonQuery();
            }
        }

        #endregion

        #region Load Order for Edit/Delete

        private void dgvAllOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAllOrders.Rows[e.RowIndex];
                selectedOrderId = Convert.ToInt32(row.Cells["OrderId"].Value);

                LoadOrderForEdit(selectedOrderId);
            }
        }

        private void LoadOrderForEdit(int orderId)
        {
            try
            {
                // IMPROVED: Use combined query with multiple result sets
                // This reduces database round trips from 2 to 1, improving reliability
                string combinedQuery = @"
                    -- Result Set 1: Customer Information
                    SELECT c.CustomerId, c.CustomerName, c.ContactNumber, c.ContactAddress
                    FROM Orders o
                    INNER JOIN Customer c ON o.CustomerId = c.CustomerId
                    WHERE o.OrderId = @OrderId;
                    
                    -- Result Set 2: Order Details with Product Information
                    SELECT od.ProductId, p.ProductName, od.OrderQuantity, 
                           p.Unit, od.UnitPrice, od.Amount, 
                           (p.AvailableQuantity + od.OrderQuantity) as AvailableQuantity
                    FROM OrderDetails od
                    INNER JOIN Product p ON od.ProductId = p.ProductId
                    WHERE od.OrderId = @OrderId
                    ORDER BY od.OrderDetailId;";

                SqlParameter[] parameters = {
                    new SqlParameter("@OrderId", orderId)
                };

                // IMPROVED: Retrieve both result sets in single database call
                DataSet ds = DBHelper.ExecuteMultipleResultSets(combinedQuery, parameters);

                // IMPROVED: Validate first result set (Customer data)
                if (ds.Tables.Count < 1 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show(
                        $"Order {orderId} not found or associated customer has been deleted. " +
                        "Please check data integrity.",
                        "Data Integrity Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    ClearAll();
                    return;
                }

                // Load Customer Information with null validation
                DataRow customerRow = ds.Tables[0].Rows[0];
                txtCustomerName.Text = GetSafeStringValue(customerRow, "CustomerName");
                txtContactNumber.Text = GetSafeStringValue(customerRow, "ContactNumber");
                txtAddress.Text = GetSafeStringValue(customerRow, "ContactAddress");

                // IMPROVED: Validate and load Order Details
                orderItemsTable.Clear();

                if (ds.Tables.Count >= 2 && ds.Tables[1].Rows.Count > 0)
                {
                    DataTable detailsDt = ds.Tables[1];

                    // Validate column structure before importing
                    ValidateColumnStructure(detailsDt);

                    foreach (DataRow row in detailsDt.Rows)
                    {
                        // IMPROVED: Validate each row before import
                        ValidateDetailRow(row);
                        orderItemsTable.ImportRow(row);
                    }
                }
                else
                {
                    // Order exists but has no details
                    MessageBox.Show(
                        $"Order {orderId} loaded successfully, but contains no line items.",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                UpdateTotalAmount();
                btnPlaceOrder.Text = "Update Order";
            }
            catch (Exception ex)
            {
                // IMPROVED: Provide detailed error context
                string errorDetails = $@"
                    Error loading order: {selectedOrderId}
                    Error Message: {ex.Message}
                    
                    Possible causes:
                    1. Database connection failure
                    2. Customer record was deleted (orphaned order)
                    3. Order details contain invalid product references
                    
                    StackTrace: {ex.StackTrace}";

                System.Diagnostics.Debug.WriteLine(errorDetails);
                MessageBox.Show(
                    $"Error loading order: {ex.Message}\n\nPlease check the application logs or contact support.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// IMPROVED: Helper method to safely retrieve string values from DataRow
        /// Handles NULL values and missing columns gracefully
        /// </summary>
        private string GetSafeStringValue(DataRow row, string columnName)
        {
            try
            {
                if (row == null || !row.Table.Columns.Contains(columnName))
                    return "";

                object value = row[columnName];
                return value == null || value == DBNull.Value ? "" : value.ToString();
            }
            catch
            {
                return "";
            }
        }

        
        private void ValidateColumnStructure(DataTable dt)
        {
            string[] requiredColumns = { "ProductId", "ProductName", "OrderQuantity", "Unit", "UnitPrice", "Amount", "AvailableQuantity" };

            foreach (string columnName in requiredColumns)
            {
                if (!dt.Columns.Contains(columnName))
                {
                    throw new InvalidOperationException($"Missing required column: {columnName}");
                }
            }
        }

        private void ValidateDetailRow(DataRow row)
        {
            // Validate critical columns are not null
            if (row["ProductId"] == null || row["ProductId"] == DBNull.Value)
                throw new InvalidOperationException("ProductId cannot be null");

            if (row["ProductName"] == null || row["ProductName"] == DBNull.Value)
                throw new InvalidOperationException("ProductName cannot be null");

            if (row["OrderQuantity"] == null || row["OrderQuantity"] == DBNull.Value)
                throw new InvalidOperationException("OrderQuantity cannot be null");

            if (row["UnitPrice"] == null || row["UnitPrice"] == DBNull.Value)
                throw new InvalidOperationException("UnitPrice cannot be null");

            // Validate data types
            if (!(row["ProductId"] is int))
                throw new InvalidOperationException($"ProductId must be int, got {row["ProductId"].GetType().Name}");

            if (!(row["OrderQuantity"] is int))
                throw new InvalidOperationException($"OrderQuantity must be int, got {row["OrderQuantity"].GetType().Name}");
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == 0)
            {
                MessageBox.Show("Please select an order to delete", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this order? Product quantities will be restored.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(DBHelper.GetConnectionString()))
                    {
                        conn.Open();
                        SqlTransaction transaction = conn.BeginTransaction();

                        try
                        {
                            // Restore product quantities
                            RestoreProductQuantities(selectedOrderId, conn, transaction);

                            // Delete order (OrderDetails will be deleted automatically due to CASCADE)
                            string query = "DELETE FROM Orders WHERE OrderId = @OrderId";

                            SqlParameter[] parameters = {
                                new SqlParameter("@OrderId", selectedOrderId)
                            };

                            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                            {
                                cmd.Parameters.AddRange(parameters);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show("Order deleted successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ClearAll();
                            LoadAllOrders();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw new Exception("Transaction failed: " + ex.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting order: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Validation Methods

        private bool ValidateOrder()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please enter customer name", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Please enter contact number", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (orderItemsTable.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one product to the order", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool ValidateProductInput()
        {
            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a category", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter valid quantity", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Check available quantity
            DataRowView selectedProduct = (DataRowView)cmbProduct.SelectedItem;
            int availableQty = Convert.ToInt32(selectedProduct["AvailableQuantity"]);

            if (quantity > availableQty)
            {
                MessageBox.Show($"Order quantity ({quantity}) exceeds available quantity ({availableQty})!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        #endregion

        #region Helper Methods

        private void UpdateTotalAmount()
        {
            decimal total = 0;
            foreach (DataRow row in orderItemsTable.Rows)
            {
                total += Convert.ToDecimal(row["Amount"]);
            }
            txtTotalAmount.Text = total.ToString("F2");
        }

        private void ClearProductFields()
        {
            cmbCategory.SelectedIndex = -1;
            cmbProduct.SelectedIndex = -1;
            txtQuantity.Clear();
            txtUnit.Clear();
            txtUnitPrice.Clear();
            txtAmount.Clear();
            lblAvailableQty.Text = "Available: 0";
            editingOrderDetailIndex = -1;
            btnAddToOrder.Text = "Add to Order";
        }

        private void ClearCustomerFields()
        {
            txtCustomerName.Clear();
            txtContactNumber.Clear();
            txtAddress.Clear();
        }

        private void ClearAll()
        {
            ClearCustomerFields();
            ClearProductFields();
            orderItemsTable.Clear();
            txtTotalAmount.Text = "0.00";
            selectedOrderId = 0;
            btnPlaceOrder.Text = "Place Order";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        private void grpOrderItems_Enter(object sender, EventArgs e)
        {

        }

        private void dgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
