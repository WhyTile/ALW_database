using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.IO;
using FastReport.Export.Pdf; // Обов'язково для експорту в PDF

namespace OBD7
{
    public partial class Menuform : Form
    {
        private readonly string _connectionString = string.Empty;
        private readonly string _role = string.Empty;

        // Зберігаємо твої робочі SQL-запити у змінні, щоб не дублювати код
        private readonly string sqlBooks = @"
            SELECT 
                k.Назва AS [Книга], 
                k.ISBN, 
                a.Прізвище + ' ' + a.[Ім'я] AS [Автор],
                v.Назва AS [Видавництво], 
                g.[Назва Жанру] AS [Жанр],
                CASE 
                    WHEN vid.Статус = N'Видано' THEN N'Взяв: ' + c.ПІБ + N' (тел: ' + c.Телефон + N')'
                    ELSE N'На полиці' 
                END AS [Статус]
            FROM Книги k
            LEFT JOIN [Книги Автори] ka ON k.КнигаID = ka.КнигаID
            LEFT JOIN Автори a ON ka.АвторID = a.АвторID
            LEFT JOIN Видавництва v ON k.ВидавництвоID = v.ВидавництвоID
            LEFT JOIN Жанри g ON k.ЖанрID = g.ЖанрID
            LEFT JOIN Видачі vid ON k.КнигаID = vid.КнигаID AND vid.Статус = N'Видано'
            LEFT JOIN Читачі c ON vid.ЧитачID = c.ЧитачID";

        private readonly string sqlReaders = "SELECT ПІБ, Адреса, Телефон, Email, [Дата Реєстрації] FROM Читачі";

        public Menuform()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        public Menuform(string role, string connectionString) : this()
        {
            _role = role ?? "guest";
            _connectionString = connectionString ?? string.Empty;
        }

        private void Menuform_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);

            // Стилізація
            UITheme.ApplyButtonKind(btnOpenMain, ButtonKind.Primary);
            UITheme.ApplyButtonKind(btnDictionaries, ButtonKind.Primary);
            UITheme.ApplyButtonKind(btnReturnBook, ButtonKind.Primary);
            UITheme.ApplyButtonKind(btnAdminStats, ButtonKind.Primary);
            UITheme.ApplyButtonKind(btnOpenReport, ButtonKind.Secondary);
            UITheme.ApplyButtonKind(btnReadersReport, ButtonKind.Secondary);

            // Стилізація кнопок PDF (червоні)
            if (btnBooksReportPdf != null) UITheme.ApplyButtonKind(btnBooksReportPdf, ButtonKind.Danger);
            if (btnReadersReportPdf != null) UITheme.ApplyButtonKind(btnReadersReportPdf, ButtonKind.Danger);

            UITheme.ApplyButtonKind(btnSwitchUser, ButtonKind.Ghost);
            UITheme.ApplyButtonKind(btnExit, ButtonKind.Danger);

            labelrole.Text = _role;
            try
            {
                if (!string.IsNullOrEmpty(_connectionString))
                {
                    SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(_connectionString);
                    labeluser.Text = builder.UserID ?? "Unknown";
                }
            }
            catch { labeluser.Text = "Unknown"; }

            bool isAdmin = !string.IsNullOrWhiteSpace(_role) && _role.Trim().ToLower() == "admin";

            btnAdminStats.Visible = isAdmin;
            btnAdminStats.Enabled = isAdmin;
            btnOpenReport.Visible = isAdmin;
            btnReadersReport.Visible = isAdmin;

            if (btnBooksReportPdf != null) btnBooksReportPdf.Visible = isAdmin;
            if (btnReadersReportPdf != null) btnReadersReportPdf.Visible = isAdmin;

            btnDictionaries.Text = isAdmin ? "Усі користувачі" : "МІЙ ПРОФІЛЬ";
        }

        // --- УНІВЕРСАЛЬНИЙ МЕТОД ДЛЯ ПОКАЗУ АБО ЗБЕРЕЖЕННЯ В PDF ---
        private void ProcessReport(string sql, string tableName, string reportFile, bool exportToPdf, string pdfFileName = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable { TableName = tableName };
                    adapter.Fill(dt);

                    using (FastReport.Report report = new FastReport.Report())
                    {
                        if (File.Exists(reportFile))
                        {
                            report.Load(reportFile);
                            report.RegisterData(dt, tableName);

                            // Гарантовано активуємо таблицю для звіту
                            report.GetDataSource(tableName).Enabled = true;

                            if (report.Prepare())
                            {
                                if (exportToPdf)
                                {
                                    // Логіка збереження у PDF
                                    using (SaveFileDialog saveDialog = new SaveFileDialog())
                                    {
                                        saveDialog.Filter = "PDF файл (*.pdf)|*.pdf";
                                        saveDialog.FileName = pdfFileName;
                                        if (saveDialog.ShowDialog() == DialogResult.OK)
                                        {
                                            PDFExport pdfExport = new PDFExport();
                                            report.Export(pdfExport, saveDialog.FileName);
                                            MessageBox.Show("Звіт успішно збережено у PDF!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                    }
                                }
                                else
                                {
                                    // Логіка звичайного показу
                                    report.Show();
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show($"Шаблон звіту '{reportFile}' не знайдено!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка обробки звіту: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- ЗВИЧАЙНІ ЗВІТИ (Перегляд) ---
        private void btnOpenReport_Click(object sender, EventArgs e)
        {
            ProcessReport(sqlBooks, "BooksTable", "BooksReport.frx", false);
        }

        private void btnReadersReport_Click(object sender, EventArgs e)
        {
            ProcessReport(sqlReaders, "ReadersTable", "ReadersList.frx", false);
        }

        // --- PDF ЗВІТИ (Експорт) ---
        private void btnBooksReportPdf_Click(object sender, EventArgs e)
        {
            ProcessReport(sqlBooks, "BooksTable", "BooksReport.frx", true, "Звіт_Книги.pdf");
        }

        private void btnReadersReportPdf_Click(object sender, EventArgs e)
        {
            ProcessReport(sqlReaders, "ReadersTable", "ReadersList.frx", true, "Список_Читачів.pdf");
        }

        // --- НАВІГАЦІЯ ТА СИСТЕМНІ КНОПКИ ---
        private void btnOpenMain_Click(object sender, EventArgs e)
        {
            MainForm main = new MainForm(_role, _connectionString);
            main.Show();
        }

        private void btnDictionaries_Click(object sender, EventArgs e)
        {
            DictionariesForm dictForm = new DictionariesForm(_role, _connectionString);
            dictForm.Show();
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            ReturnBookForm returnform = new ReturnBookForm(_role, _connectionString);
            returnform.ShowDialog();
        }

        private void btnAdminStats_Click(object sender, EventArgs e)
        {
            AdminStatsForm adminForm = new AdminStatsForm(_connectionString);
            adminForm.Show();
        }

        private void btnSwitchUser_Click(object sender, EventArgs e) => Application.Restart();

        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();

        // --- ЗАГЛУШКИ (для Дизайнера) ---
        private void label1_Click(object sender, EventArgs e) { }
        private void lblUser_Click(object sender, EventArgs e) { }
        private void labeluser_Click(object sender, EventArgs e) { }
    }
}