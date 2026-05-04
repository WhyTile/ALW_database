using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace OBD7
{
    public partial class MainForm : Form
    {
        private string _connString;
        private string _role;

        public MainForm(string role, string connString)
        {
            InitializeComponent();
            _role = role;
            _connString = connString;
        }

        private void MainFormLoad(object sender, EventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            string? roleLower = _role?.Trim().ToLower();
            bool isAdmin = (roleLower == "admin");

            btnBorrowBook.Visible = !isAdmin;
            btnDeleteBook.Visible = isAdmin;
            btnAddBook.Visible = isAdmin;
            btnBookStats.Visible = true;
            txtNewTitle.Visible = isAdmin;
            txtNewYear.Visible = isAdmin;
            txtNewISBN.Visible = isAdmin;
            label1.Visible = isAdmin;
            label2.Visible = isAdmin;
            label3.Visible = isAdmin;
            label4.Visible = isAdmin;

            LoadAllData();
        }

        private void LoadAllData()
        {
            if (string.IsNullOrEmpty(_connString)) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT k.КнигаID, k.Назва, k.[Рік Видання], k.ISBN,
                        ISNULL((SELECT TOP 1 CASE WHEN v.Статус = N'Видано' THEN 
                        CASE WHEN v.ЧитачID = 1 THEN N'Взяв GuestLogin' ELSE N'Читач № ' + CAST(v.ЧитачID AS NVARCHAR) END
                        ELSE N'На полиці' END FROM Видачі v WHERE v.КнигаID = k.КнигаID ORDER BY v.ВидачаID DESC), N'На полиці') AS [Статус]
                        FROM Книги k";

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                        if (col.Name.ToUpper().Contains("ID")) col.Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка завантаження: " + ex.Message); }
        }

        private int GetBookIdFromInput(string input)
        {
            using (SqlConnection conn = new SqlConnection(_connString))
            {
                conn.Open();
                string sql = "SELECT TOP 1 КнигаID FROM Книги WHERE Назва = @input OR ISBN = @input";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@input", input);
                object? res = cmd.ExecuteScalar();
                return res != null ? Convert.ToInt32(res) : -1;
            }
        }

        private void btnBorrowBook_Click(object sender, EventArgs e)
        {
            if (_role?.Trim().ToLower() == "admin") { MessageBox.Show("Адмін не може брати книги."); return; }

            int bookId = -1;
            string bookInput = txtBookID.Text.Trim();

            if (!string.IsNullOrEmpty(bookInput)) bookId = GetBookIdFromInput(bookInput);
            else if (dataGridView1.CurrentRow != null)
                bookId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["КнигаID"].Value);

            if (bookId == -1) { MessageBox.Show("Виберіть книгу!"); return; }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Видачі (ВидачаID, ЧитачID, КнигаID, [Дата Видачі], Статус) " +
                                 "VALUES ((SELECT ISNULL(MAX(ВидачаID), 0) + 1 FROM Видачі), 1, @ID, GETDATE(), N'Видано')";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ID", bookId);
                    cmd.ExecuteNonQuery();
                    LoadAllData();
                    MessageBox.Show("Готово!");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            int bookId = -1;
            if (!string.IsNullOrEmpty(txtBookID.Text)) bookId = GetBookIdFromInput(txtBookID.Text.Trim());
            else if (dataGridView1.CurrentRow != null) bookId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["КнигаID"].Value);

            if (bookId == -1) return;

            if (MessageBox.Show("Видалити?", "Увага", MessageBoxButtons.YesNo) == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string sql = "DELETE FROM [Книги Автори] WHERE КнигаID = @ID; DELETE FROM Видачі WHERE КнигаID = @ID; DELETE FROM Книги WHERE КнигаID = @ID;";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ID", bookId);
                    cmd.ExecuteNonQuery();
                    LoadAllData();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnSearchBook_Click(object sender, EventArgs e)
        {
            string search = txtBookID.Text.Trim();
            if (string.IsNullOrEmpty(search)) { LoadAllData(); return; }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string sql = "SELECT * FROM Книги WHERE Назва LIKE @s OR ISBN LIKE @s";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@s", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            string title = txtNewTitle.Text.Trim();
            string year = txtNewYear.Text.Trim();
            string isbn = txtNewISBN.Text.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(isbn))
            {
                MessageBox.Show("Будь ласка, введіть Назву та ISBN книги!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string sql = @"
                INSERT INTO Книги (КнигаID, Назва, [Рік Видання], ISBN) 
                VALUES ((SELECT ISNULL(MAX(КнигаID), 0) + 1 FROM Книги), @title, @year, @isbn)";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@year", string.IsNullOrEmpty(year) ? (object)DBNull.Value : year);
                    cmd.Parameters.AddWithValue("@isbn", isbn);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show($"Книгу '{title}' успішно додано до бібліотеки!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNewTitle.Clear();
                    txtNewYear.Clear();
                    txtNewISBN.Clear();

                    LoadAllData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка додавання: " + ex.Message, "Помилка SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBookStats_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();

                    string sql = @"
                SELECT 
                    (SELECT COUNT(*) FROM Книги) AS Total,
                    (SELECT COUNT(*) FROM Видачі WHERE Статус = N'Видано') AS OnHand";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int total = Convert.ToInt32(reader["Total"]);
                            int onHand = Convert.ToInt32(reader["OnHand"]);

                            MessageBox.Show(
                                $"Статистика бібліотеки:\n\n" +
                                $"Всього книг: {total}\n" +
                                $"Книг зараз у читачів: {onHand}\n" +
                                $"Доступно на полицях: {total - onHand}",
                                "Звіт",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка отримання статистики: " + ex.Message);
            }
        }

        private void btnBackToMenu1_Click(object sender, EventArgs e) => this.Close();

        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void txtID_TextChanged(object sender, EventArgs e) { }
    }
}