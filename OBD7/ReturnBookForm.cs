using System;
using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace OBD7
{
    public partial class ReturnBookForm : Form
    {
        private string _connString;
        private string _role;

        private const string COL_EDIT_AUTH = "colEditAuth";
        private const string COL_EDIT_PUB = "colEditPub";
        private const string COL_EDIT_GEN = "colEditGen";

        private bool _eventsAttached = false;

        public ReturnBookForm(string role, string connString)
        {
            InitializeComponent();
            _role = role;
            _connString = connString;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void ReturnBookForm_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);

            bool isAdmin = _role?.Trim().ToLower() == "admin";

            StyleAllButtons();

            textBox1.Visible = textBox2.Visible = textBox3.Visible = true;
            btnDel1.Visible = btnDel2.Visible = btnDel3.Visible = isAdmin;

            labelID1.Text = "Пошук:";
            labelID2.Text = "Пошук:";
            labelID3.Text = "Пошук:";

            txtAddAuthLastName.Visible = txtAddAuthFirstName.Visible = txtAddAuthMiddleName.Visible = btnAddAuthor.Visible = isAdmin;
            txtAddPubName.Visible = txtAddPubAddress.Visible = txtAddPubPhone.Visible = btnAddPublisher.Visible = isAdmin;
            txtAddGenreName.Visible = btnAddGenre.Visible = isAdmin;

            SetAddLabelsVisibility(isAdmin);

            if (isAdmin && !_eventsAttached)
            {
                dataGridView1.CellClick += (s, ev) =>
                {
                    if (ev.RowIndex >= 0 && dataGridView1.Columns[ev.ColumnIndex].Name == COL_EDIT_AUTH)
                    {
                        var row = dataGridView1.Rows[ev.RowIndex];
                        if (row.Cells["АвторID"].Value != null && row.Cells["АвторID"].Value != DBNull.Value)
                            EditAuthorRow(row);
                    }
                };

                dataGridView2.CellClick += (s, ev) =>
                {
                    if (ev.RowIndex >= 0 && dataGridView2.Columns[ev.ColumnIndex].Name == COL_EDIT_PUB)
                    {
                        var row = dataGridView2.Rows[ev.RowIndex];
                        if (row.Cells["ВидавництвоID"].Value != null && row.Cells["ВидавництвоID"].Value != DBNull.Value)
                            EditPublisherRow(row);
                    }
                };

                dataGridView3.CellClick += (s, ev) =>
                {
                    if (ev.RowIndex >= 0 && dataGridView3.Columns[ev.ColumnIndex].Name == COL_EDIT_GEN)
                    {
                        var row = dataGridView3.Rows[ev.RowIndex];
                        if (row.Cells["ЖанрID"].Value != null && row.Cells["ЖанрID"].Value != DBNull.Value)
                            EditGenreRow(row);
                    }
                };
                _eventsAttached = true;
            }

            LoadCurrentTab();
        }

        private void StyleAllButtons()
        {
            UITheme.ApplyButtonKind(btnSearch1, ButtonKind.Primary);
            UITheme.ApplyButtonKind(btnAddAuthor, ButtonKind.Primary);
            UITheme.ApplyButtonKind(btnDel1, ButtonKind.Danger);
            UITheme.ApplyButtonKind(btnBackToMenu1, ButtonKind.Secondary);

            UITheme.ApplyButtonKind(btnSearch2, ButtonKind.Primary);
            UITheme.ApplyButtonKind(btnAddPublisher, ButtonKind.Primary);
            UITheme.ApplyButtonKind(btnDel2, ButtonKind.Danger);
            UITheme.ApplyButtonKind(btnBackToMenu2, ButtonKind.Secondary);

            UITheme.ApplyButtonKind(btnSearch3, ButtonKind.Primary);
            UITheme.ApplyButtonKind(btnAddGenre, ButtonKind.Primary);
            UITheme.ApplyButtonKind(btnDel3, ButtonKind.Danger);
            UITheme.ApplyButtonKind(btnBackToMenu3, ButtonKind.Secondary);
        }

        private void SetAddLabelsVisibility(bool visible)
        {
            HideLabelsRecursive(this, visible);
        }

        private void HideLabelsRecursive(Control parent, bool visible)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Label lbl && lbl.Name != "labelID1" && lbl.Name != "labelID2" && lbl.Name != "labelID3")
                {
                    string t = lbl.Text.ToLower();
                    if (t.Contains("додат") || t.Contains("звіщ") || t.Contains("ім'я") ||
                        t.Contains("батьк") || t.Contains("назв") || t.Contains("адрес") ||
                        t.Contains("телеф"))
                    {
                        lbl.Visible = visible;
                    }
                }

                if (ctrl.HasChildren) HideLabelsRecursive(ctrl, visible);
            }
        }

        private void LoadCurrentTab()
        {
            if (tabControl1.SelectedIndex == 0) LoadData("SELECT * FROM Автори", dataGridView1);
            else if (tabControl1.SelectedIndex == 1) LoadData("SELECT * FROM Видавництва", dataGridView2);
            else if (tabControl1.SelectedIndex == 2) LoadData("SELECT * FROM Жанри", dataGridView3);
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e) => LoadCurrentTab();

        private void AddEditColToGrid(DataGridView dgv, string colName)
        {
            if (dgv.Columns.Contains(colName)) return;
            dgv.Columns.Add(new DataGridViewButtonColumn
            {
                Name = colName,
                HeaderText = "",
                Text = "✏ Редагувати",
                UseColumnTextForButtonValue = true,
                Width = 110,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = {
                    BackColor = UITheme.AccentBlue, ForeColor = Color.White,
                    Font = UITheme.FontBtnSmall, SelectionBackColor = UITheme.AccentBlue,
                    SelectionForeColor = Color.White, Padding = new Padding(4,2,4,2)
                }
            });
        }

        private string TryGetCell(DataGridViewRow row, params string[] columnNames)
        {
            foreach (var name in columnNames)
            {
                try { if (row.DataGridView.Columns.Contains(name)) return row.Cells[name].Value?.ToString() ?? ""; }
                catch { }
            }
            return "";
        }

        private Form MakeEditDialog(string title, int height)
        {
            return new Form
            {
                Text = title,
                Size = new Size(420, height + 60),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = UITheme.BgDark
            };
        }

        private TextBox AddDialogField(Form dlg, string label, string value, int y)
        {
            dlg.Controls.Add(new Label
            {
                Text = label,
                ForeColor = UITheme.TextSecondary,
                BackColor = Color.Transparent,
                Font = UITheme.FontLabel,
                AutoSize = true,
                Location = new Point(20, y)
            });
            var tb = new TextBox { Text = value, Location = new Point(20, y + 22), Size = new Size(360, 28) };
            UITheme.StyleTextBox(tb);
            dlg.Controls.Add(tb);
            return tb;
        }

        private void AddSaveCancel(Form dlg, int y, Action onSave)
        {
            var btnSave = new Button { Text = "💾 Зберегти", Location = new Point(20, y), Size = new Size(130, 36) };
            UITheme.ApplyButtonKind(btnSave, ButtonKind.Primary);

            btnSave.Click += (s, e) =>
            {
                try { onSave(); MessageBox.Show("Збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };

            var btnCancel = new Button { Text = "Скасувати", Location = new Point(165, y), Size = new Size(110, 36), DialogResult = DialogResult.Cancel };
            UITheme.ApplyButtonKind(btnCancel, ButtonKind.Secondary);

            dlg.Controls.Add(btnSave);
            dlg.Controls.Add(btnCancel);
            dlg.AcceptButton = btnSave;
            dlg.CancelButton = btnCancel;
        }

        private void EditAuthorRow(DataGridViewRow row)
        {
            int id = Convert.ToInt32(row.Cells["АвторID"].Value);
            string lastName = TryGetCell(row, "Прізвище");
            string firstName = TryGetCell(row, "Ім'я", "Імя", "Ім_я");
            string middleName = TryGetCell(row, "По батькові", "По Батькові", "ПоБатькові");

            using var dlg = MakeEditDialog("Редагувати автора", 240);
            var tbL = AddDialogField(dlg, "Прізвище", lastName, 20);
            var tbF = AddDialogField(dlg, "Ім'я", firstName, 80);
            var tbM = AddDialogField(dlg, "По батькові", middleName, 140);

            AddSaveCancel(dlg, 205, () =>
            {
                using var conn = new SqlConnection(_connString);
                conn.Open();
                var cmd = new SqlCommand("UPDATE Автори SET Прізвище=@l, [Ім'я]=@f, [По батькові]=@m WHERE АвторID=@id", conn);
                cmd.Parameters.AddWithValue("@l", tbL.Text.Trim());
                cmd.Parameters.AddWithValue("@f", tbF.Text.Trim());
                cmd.Parameters.AddWithValue("@m", string.IsNullOrEmpty(tbM.Text.Trim()) ? (object)DBNull.Value : tbM.Text.Trim());
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
                LoadCurrentTab();
            });
            dlg.ShowDialog(this);
        }

        private void EditPublisherRow(DataGridViewRow row)
        {
            int id = Convert.ToInt32(row.Cells["ВидавництвоID"].Value);
            string name = TryGetCell(row, "Назва");
            string address = TryGetCell(row, "Адреса");
            string phone = TryGetCell(row, "Телефон");

            using var dlg = MakeEditDialog("Редагувати видавництво", 240);
            var tbN = AddDialogField(dlg, "Назва", name, 20);
            var tbA = AddDialogField(dlg, "Адреса", address, 80);
            var tbP = AddDialogField(dlg, "Телефон", phone, 140);

            AddSaveCancel(dlg, 205, () =>
            {
                using var conn = new SqlConnection(_connString);
                conn.Open();
                var cmd = new SqlCommand("UPDATE Видавництва SET Назва=@n, Адреса=@a, Телефон=@p WHERE ВидавництвоID=@id", conn);
                cmd.Parameters.AddWithValue("@n", tbN.Text.Trim());
                cmd.Parameters.AddWithValue("@a", tbA.Text.Trim());
                cmd.Parameters.AddWithValue("@p", tbP.Text.Trim());
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
                LoadCurrentTab();
            });
            dlg.ShowDialog(this);
        }

        private void EditGenreRow(DataGridViewRow row)
        {
            int id = Convert.ToInt32(row.Cells["ЖанрID"].Value);
            string name = TryGetCell(row, "Назва Жанру", "НазваЖанру", "Назва");

            using var dlg = MakeEditDialog("Редагувати жанр", 140);
            var tbN = AddDialogField(dlg, "Назва жанру", name, 20);

            AddSaveCancel(dlg, 95, () =>
            {
                using var conn = new SqlConnection(_connString);
                conn.Open();
                var cmd = new SqlCommand("UPDATE Жанри SET [Назва Жанру]=@n WHERE ЖанрID=@id", conn);
                cmd.Parameters.AddWithValue("@n", tbN.Text.Trim());
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
                LoadCurrentTab();
            });
            dlg.ShowDialog(this);
        }

        #region Додавання записів 
        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            string lastName = txtAddAuthLastName.Text.Trim();
            string firstName = txtAddAuthFirstName.Text.Trim();
            string middleName = txtAddAuthMiddleName.Text.Trim();

            if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show("Прізвище та ім'я є обов'язковими.");
                return;
            }

            string sql = "INSERT INTO Автори (АвторID, Прізвище, [Ім'я], [По батькові]) " +
                         "VALUES ((SELECT ISNULL(MAX(АвторID), 0) + 1 FROM Автори), @lastName, @firstName, @middleName)";

            ExecuteNonQuery(sql, new SqlParameter("@lastName", lastName),
                                 new SqlParameter("@firstName", firstName),
                                 new SqlParameter("@middleName", middleName == "" ? (object)DBNull.Value : middleName));

            txtAddAuthLastName.Clear(); txtAddAuthFirstName.Clear(); txtAddAuthMiddleName.Clear();
            LoadCurrentTab();
        }

        private void btnAddPublisher_Click(object sender, EventArgs e)
        {
            string name = txtAddPubName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Назва обов'язкова."); return; }

            string sql = "INSERT INTO Видавництва (ВидавництвоID, Назва, Адреса, Телефон) " +
                         "VALUES ((SELECT ISNULL(MAX(ВидавництвоID), 0) + 1 FROM Видавництва), @name, @address, @phone)";

            ExecuteNonQuery(sql, new SqlParameter("@name", name),
                                 new SqlParameter("@address", txtAddPubAddress.Text.Trim()),
                                 new SqlParameter("@phone", txtAddPubPhone.Text.Trim()));

            txtAddPubName.Clear(); txtAddPubAddress.Clear(); txtAddPubPhone.Clear();
            LoadCurrentTab();
        }

        private void btnAddGenre_Click(object sender, EventArgs e)
        {
            string genre = txtAddGenreName.Text.Trim();
            if (string.IsNullOrWhiteSpace(genre)) return;

            string sql = "INSERT INTO Жанри (ЖанрID, [Назва Жанру]) " +
                         "VALUES ((SELECT ISNULL(MAX(ЖанрID), 0) + 1 FROM Жанри), @genre)";

            ExecuteNonQuery(sql, new SqlParameter("@genre", genre));
            txtAddGenreName.Clear();
            LoadCurrentTab();
        }
        #endregion

        #region Пошук 
        private void btnSearch1_Click(object sender, EventArgs e)
        {
            string val = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(val)) { LoadCurrentTab(); return; }
            string sql = "SELECT * FROM Автори WHERE Прізвище LIKE @search OR [Ім'я] LIKE @search OR CAST(АвторID AS NVARCHAR) = @val";
            LoadDataWithParam(sql, dataGridView1, val);
        }

        private void btnSearch2_Click(object sender, EventArgs e)
        {
            string val = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(val)) { LoadCurrentTab(); return; }
            string sql = "SELECT * FROM Видавництва WHERE Назва LIKE @search OR Адреса LIKE @search OR CAST(ВидавництвоID AS NVARCHAR) = @val";
            LoadDataWithParam(sql, dataGridView2, val);
        }

        private void btnSearch3_Click(object sender, EventArgs e)
        {
            string val = textBox3.Text.Trim();
            if (string.IsNullOrEmpty(val)) { LoadCurrentTab(); return; }
            string sql = "SELECT * FROM Жанри WHERE [Назва Жанру] LIKE @search OR CAST(ЖанрID AS NVARCHAR) = @val";
            LoadDataWithParam(sql, dataGridView3, val);
        }
        #endregion

        #region Розумне Видалення
        private string? GetIdFromUI(TextBox txt, DataGridView dgv, string columnName)
        {
            if (!string.IsNullOrWhiteSpace(txt.Text)) return txt.Text.Trim();
            return dgv.CurrentRow?.Cells[columnName]?.Value?.ToString();
        }

        private void btnDel1_Click(object sender, EventArgs e) =>
            ExecuteDelete("Автори", "АвторID", "Прізвище", GetIdFromUI(textBox1, dataGridView1, "АвторID"));

        private void btnDel2_Click(object sender, EventArgs e) =>
            ExecuteDelete("Видавництва", "ВидавництвоID", "Назва", GetIdFromUI(textBox2, dataGridView2, "ВидавництвоID"));

        private void btnDel3_Click(object sender, EventArgs e) =>
            ExecuteDelete("Жанри", "ЖанрID", "Назва Жанру", GetIdFromUI(textBox3, dataGridView3, "ЖанрID"));

        private void ExecuteDelete(string table, string pkColumn, string nameColumn, string? pkValue)
        {
            if (string.IsNullOrWhiteSpace(pkValue))
            {
                MessageBox.Show("Виберіть рядок або введіть дані.");
                return;
            }

            if (MessageBox.Show($"Ви дійсно хочете видалити запис '{pkValue}'?", "Увага", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string sql = $@"DELETE FROM [{table}] WHERE CAST([{pkColumn}] AS NVARCHAR) = @id OR [{nameColumn}] = @id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", pkValue);
                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0) MessageBox.Show("Запис не знайдено.");
                    LoadCurrentTab();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("Цей запис неможливо видалити, бо він використовується в таблиці 'Книги'!");
                else
                    MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }
        #endregion

        #region Допоміжні методи
        private void LoadData(string sql, DataGridView dgv)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgv.DataSource = dt;
                    HideIDColumns(dgv);

                    dgv.ReadOnly = true;
                    dgv.AllowUserToAddRows = false;

                    bool isAdmin = _role?.Trim().ToLower() == "admin";
                    if (isAdmin)
                    {
                        if (dgv == dataGridView1) AddEditColToGrid(dataGridView1, COL_EDIT_AUTH);
                        if (dgv == dataGridView2) AddEditColToGrid(dataGridView2, COL_EDIT_PUB);
                        if (dgv == dataGridView3) AddEditColToGrid(dataGridView3, COL_EDIT_GEN);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }

        private void LoadDataWithParam(string sql, DataGridView dgv, string value)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@search", "%" + value + "%");
                    cmd.Parameters.AddWithValue("@val", value);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgv.DataSource = dt;
                    HideIDColumns(dgv);

                    dgv.ReadOnly = true;
                    dgv.AllowUserToAddRows = false;

                    bool isAdmin = _role?.Trim().ToLower() == "admin";
                    if (isAdmin)
                    {
                        if (dgv == dataGridView1) AddEditColToGrid(dataGridView1, COL_EDIT_AUTH);
                        if (dgv == dataGridView2) AddEditColToGrid(dataGridView2, COL_EDIT_PUB);
                        if (dgv == dataGridView3) AddEditColToGrid(dataGridView3, COL_EDIT_GEN);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }

        private void ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка БД: " + ex.Message); }
        }

        private void HideIDColumns(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
                if (col.Name.ToUpper().Contains("ID")) col.Visible = false;
        }
        #endregion

        private void btnBackToMenu1_Click(object sender, EventArgs e) => this.Close();
        private void btnBackToMenu2_Click(object sender, EventArgs e) => this.Close();
        private void btnBackToMenu3_Click(object sender, EventArgs e) => this.Close();

        private void labelID1_Click(object sender, EventArgs e) { }
        private void labelID3_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }

        private void Автори_Click(object sender, EventArgs e)
        {

        }
    }
}