using System;
using System.Data.SQLite;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Forms;

namespace UMFST.MIP.Varianta1
{
    public partial class MainWindow : Form
    {
        private string connectionString = "Data Source=database.db;Version=3;";

        public MainWindow()
        {
            InitializeComponent();
            InitializeGrids();
        }

        private async void MainWindow_Load(object sender, EventArgs e)
        {
            CreateTables();

            string url = "https://cdn.shopify.com/s/files/1/0883/3282/8936/files/data_bookstore_final.json?v=1762418524";
            try
            {
                HttpClient client = new HttpClient();
                string json = await client.GetStringAsync(url);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                Root data = JsonSerializer.Deserialize<Root>(json, options);

                InsertAuthorsAndBooks(data);
                InsertCustomersOrdersAndItems(data);

                MessageBox.Show("Data loaded successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            LoadBooks();
            LoadOrders();
        }

        private void InitializeGrids()
        {
            // Books Grid
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("isbn", "ISBN");
            dataGridView1.Columns.Add("title", "Title");
            dataGridView1.Columns.Add("author", "Author");
            dataGridView1.Columns.Add("price", "Price");
            dataGridView1.Columns.Add("stock", "Stock");

            // Orders Grid
            orderDataGridView2.Columns.Clear();
            orderDataGridView2.Columns.Add("orderId", "Order ID");
            orderDataGridView2.Columns.Add("customer", "Customer");
            orderDataGridView2.Columns.Add("date", "Date");
            orderDataGridView2.Columns.Add("status", "Status");
            orderDataGridView2.SelectionChanged += OrderDataGridView2_SelectionChanged;

            // Items Grid
            itemsDataGridView3.Columns.Clear();
            itemsDataGridView3.Columns.Add("book", "Book");
            itemsDataGridView3.Columns.Add("qty", "Quantity");
            itemsDataGridView3.Columns.Add("unitPrice", "Unit Price");
            itemsDataGridView3.Columns.Add("discount", "Discount");
            itemsDataGridView3.Columns.Add("total", "Total");
        }

        private void CreateTables()
        {
            SQLiteConnection conn = new SQLiteConnection(connectionString);
            conn.Open();

            string authors = @"CREATE TABLE IF NOT EXISTS Authors (id TEXT PRIMARY KEY, name TEXT, country TEXT);";
            string books = @"CREATE TABLE IF NOT EXISTS Books (isbn TEXT PRIMARY KEY, title TEXT, authorId TEXT, price REAL, stock INTEGER, FOREIGN KEY(authorId) REFERENCES Authors(id));";
            string customers = @"CREATE TABLE IF NOT EXISTS Customers (id TEXT PRIMARY KEY, name TEXT, email TEXT);";
            string orders = @"CREATE TABLE IF NOT EXISTS Orders (id TEXT PRIMARY KEY, customerId TEXT, date TEXT, status TEXT, FOREIGN KEY(customerId) REFERENCES Customers(id));";
            string orderItems = @"CREATE TABLE IF NOT EXISTS OrderItems (id TEXT PRIMARY KEY, orderId TEXT, bookId TEXT, quantity INTEGER, unitPrice REAL, discount REAL, FOREIGN KEY(orderId) REFERENCES Orders(id), FOREIGN KEY(bookId) REFERENCES Books(isbn));";

            SQLiteCommand cmd = new SQLiteCommand(authors, conn); cmd.ExecuteNonQuery();
            cmd = new SQLiteCommand(books, conn); cmd.ExecuteNonQuery();
            cmd = new SQLiteCommand(customers, conn); cmd.ExecuteNonQuery();
            cmd = new SQLiteCommand(orders, conn); cmd.ExecuteNonQuery();
            cmd = new SQLiteCommand(orderItems, conn); cmd.ExecuteNonQuery();

            conn.Close();
        }

        private void InsertAuthorsAndBooks(Root data)
        {
            SQLiteConnection conn = new SQLiteConnection(connectionString);
            conn.Open();

            foreach (var a in data.authors)
            {
                string sql = "INSERT OR IGNORE INTO Authors (id,name,country) VALUES (@id,@name,@country)";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", a.id);
                cmd.Parameters.AddWithValue("@name", a.name);
                cmd.Parameters.AddWithValue("@country", a.country);
                cmd.ExecuteNonQuery();
            }

            foreach (var b in data.books)
            {
                if (string.IsNullOrEmpty(b.isbn)) continue;
                string sql = "INSERT OR IGNORE INTO Books (isbn,title,authorId,price,stock) VALUES (@isbn,@title,@authorId,@price,@stock)";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@isbn", b.isbn);
                cmd.Parameters.AddWithValue("@title", b.title);
                cmd.Parameters.AddWithValue("@authorId", b.authorId);
                cmd.Parameters.AddWithValue("@price", b.price);
                cmd.Parameters.AddWithValue("@stock", Math.Max(0, b.stock));
                cmd.ExecuteNonQuery();
            }

            conn.Close();
        }

        private void InsertCustomersOrdersAndItems(Root data)
        {
            SQLiteConnection conn = new SQLiteConnection(connectionString);
            conn.Open();

            foreach (var o in data.orders)
            {
                // Customer
                string custSql = "INSERT OR IGNORE INTO Customers (id,name,email) VALUES (@id,@name,@email)";
                SQLiteCommand cmd = new SQLiteCommand(custSql, conn);
                cmd.Parameters.AddWithValue("@id", o.customer.id);
                cmd.Parameters.AddWithValue("@name", o.customer.name);
                cmd.Parameters.AddWithValue("@email", o.customer.email);
                cmd.ExecuteNonQuery();

                // Order
                DateTime dt;
                if (!DateTime.TryParse(o.date, out dt)) dt = DateTime.Now;
                string orderSql = "INSERT OR IGNORE INTO Orders (id,customerId,date,status) VALUES (@id,@custId,@date,@status)";
                cmd = new SQLiteCommand(orderSql, conn);
                cmd.Parameters.AddWithValue("@id", o.id);
                cmd.Parameters.AddWithValue("@custId", o.customer.id);
                cmd.Parameters.AddWithValue("@date", dt.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@status", o.status);
                cmd.ExecuteNonQuery();

                // Items
                foreach (var i in o.items)
                {
                    if (string.IsNullOrEmpty(i.isbn) || i.qty <= 0) continue;
                    string itemSql = "INSERT OR IGNORE INTO OrderItems (id,orderId,bookId,quantity,unitPrice,discount) VALUES (@id,@orderId,@bookId,@qty,@price,@discount)";
                    cmd = new SQLiteCommand(itemSql, conn);
                    cmd.Parameters.AddWithValue("@id", Guid.NewGuid().ToString());
                    cmd.Parameters.AddWithValue("@orderId", o.id);
                    cmd.Parameters.AddWithValue("@bookId", i.isbn);
                    cmd.Parameters.AddWithValue("@qty", i.qty);
                    cmd.Parameters.AddWithValue("@price", i.unitPrice);
                    cmd.Parameters.AddWithValue("@discount", i.discount ?? 0);
                    cmd.ExecuteNonQuery();
                }
            }

            conn.Close();
        }

        private void LoadBooks()
        {
            dataGridView1.Rows.Clear();

            SQLiteConnection conn = new SQLiteConnection(connectionString);
            conn.Open();

            string sql = "SELECT B.isbn,B.title,A.name AS author,B.price,B.stock FROM Books B LEFT JOIN Authors A ON B.authorId=A.id";
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            SQLiteDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader["isbn"], reader["title"], reader["author"], reader["price"], reader["stock"]);
            }

            conn.Close();
        }

        private void LoadOrders()
        {
            orderDataGridView2.Rows.Clear();

            SQLiteConnection conn = new SQLiteConnection(connectionString);
            conn.Open();

            string sql = "SELECT O.id,C.name AS customer,O.date,O.status FROM Orders O LEFT JOIN Customers C ON O.customerId=C.id";
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            SQLiteDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int row = orderDataGridView2.Rows.Add(reader["id"], reader["customer"], reader["date"], reader["status"]);
                if (reader["status"].ToString().ToLower() != "paid")
                    orderDataGridView2.Rows[row].DefaultCellStyle.BackColor = System.Drawing.Color.LightSalmon;
            }

            conn.Close();
        }

        private void OrderDataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            itemsDataGridView3.Rows.Clear();
            if (orderDataGridView2.SelectedRows.Count == 0) return;

            string orderId = orderDataGridView2.SelectedRows[0].Cells["orderId"].Value.ToString();

            SQLiteConnection conn = new SQLiteConnection(connectionString);
            conn.Open();

            string sql = "SELECT B.title AS book, OI.quantity, OI.unitPrice, OI.discount " +
                         "FROM OrderItems OI LEFT JOIN Books B ON OI.bookId=B.isbn WHERE OI.orderId=@orderId";
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@orderId", orderId);
            SQLiteDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                decimal total = Convert.ToDecimal(reader["quantity"]) * Convert.ToDecimal(reader["unitPrice"]) - Convert.ToDecimal(reader["discount"]);
                itemsDataGridView3.Rows.Add(reader["book"], reader["quantity"], reader["unitPrice"], reader["discount"], total);
            }

            conn.Close();
        }
    }
}
