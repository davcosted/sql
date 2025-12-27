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


namespace SuvorovV6_sql
{
    public partial class Form1 : Form
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;

        private string connectionString =
            @"Data Source=PC325L-01\SQLEXPRESS; Initial Catalog=Suvorov_V6; Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
            InitializeDatabase();
            ConfigureDataGridView();
        }

        private void InitializeDatabase()
        {
            connection = new SqlConnection(connectionString);
        }

        private void ConfigureDataGridView()
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadCombinedData(string searchText = "")
        {
            try
            {
                string query = @"
SELECT
    p.Номер AS '№ поручения',
    p.Дата_выдачи AS 'Дата выдачи',
    r.Название AS 'Работа',
    s.ФИО AS 'Сотрудник',
    s.Должность AS 'Должность',
    p.Трудоемкость AS 'Трудоемкость',
    p.Плановая_дата AS 'Плановая дата',
    p.Реальная_дата AS 'Реальная дата'
FROM Поручения p
JOIN Работы r ON p.Работа = r.Шифр_работы
JOIN Сотрудники s ON p.Сотрудник = s.Табельный_номер
";

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query += @" WHERE r.Название LIKE @search
                                OR s.ФИО LIKE @search
                                OR s.Должность LIKE @search";
                }

                query += " ORDER BY p.Номер";

                adapter = new SqlDataAdapter(query, connection);

                if (!string.IsNullOrWhiteSpace(searchText))
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchText + "%");

                dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }   
        private void DeleteAssignment(string assignmentId)
        {
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Поручения WHERE Номер = @id", connection);
                cmd.Parameters.AddWithValue("@id" +
                    "", assignmentId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка удаления");
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnLoad_Click_1(object sender, EventArgs e)
        {
            LoadCombinedData();
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            LoadCombinedData(txtSearch.Text.Trim());
        } 

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления");
                return;
            }

            string id = dataGridView1.SelectedRows[0]
                .Cells["№ поручения"].Value.ToString();

            if (MessageBox.Show("Удалить выбранное поручение?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DeleteAssignment(id);
                LoadCombinedData();
            }
        }
    }
}
