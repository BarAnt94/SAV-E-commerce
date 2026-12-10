using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SQLite;

namespace SAV_E_commerce
{
    public partial class HistoricForm : Form
    {
        private readonly string _connectionString;
        public static int CurrentUserId { get; set; }
        public HistoricForm(string connectionString, int userId)
        {
            InitializeComponent();
            _connectionString = connectionString;
            CurrentUserId = userId;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            PrintHistoric();
        }
        public void PrintHistoric()
        {
            using var connection = new SQLiteConnection(_connectionString);
            connection.Open();
            string sql = @"SELECT *
                           FROM Message
                           WHERE user_id = @userId";
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@userId", CurrentUserId);
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                }
            }
        }
    }
}
