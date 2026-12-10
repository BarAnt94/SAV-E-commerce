using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace SAV_E_commerce
{
    public partial class AccueilForm : Form
    {
        private readonly string _connectionString;
        public static int _CurrentUserId { get; set; }
        public AccueilForm(string connectionString, int userId)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _CurrentUserId = userId;
        }

        private void Quit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Message_Click(object sender, EventArgs e)
        {
            Form message = new MessageForm(
             _connectionString,
             _CurrentUserId
            );

            message.Show();
        }
        private void Historic_Click(object sender, EventArgs e)
        {
            Form historic = new HistoricForm(_connectionString, _CurrentUserId);
            historic.Show();
            
        }
    }
}
