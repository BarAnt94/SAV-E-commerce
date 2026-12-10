using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace SAV_E_commerce
{
    public partial class MessageForm : Form
    {
        private readonly string _connectionString;
        public static int CurrentUserId { get; set; }
        Demande_SAV demande;
        string selectedName = "";
        DateTime selectedDateCommand = DateTime.MinValue;
        string selectedNumCommand = "";
        string selectedNumReference = "";

        string subject = "";
        public MessageForm(string connectionString, int userId)
        {
            InitializeComponent();
            Panel_Mail.Visible = false;
            content_textBox.Visible = false;
            subject_label.Visible = false;
            _connectionString = connectionString;
            CurrentUserId = userId;
        }

        private void Select_command_button_Click(object sender, EventArgs e)
        {
            selectedName = name_product_textBox.Text;
            selectedDateCommand = product_dateTimePicker.Value;
            selectedNumCommand = number_command_textBox.Text;
            selectedNumReference = number_reference_textBox.Text;
            subject = "Problème avec la commande";
            demande = new(selectedName, selectedDateCommand, selectedNumCommand, selectedNumReference, subject);
            problem_label.Visible = false;
            DesactivatePanels();
            ShowMessage();
        }

        private void Deliver_button_Click(object sender, EventArgs e)
        {
            selectedName = name_product_textBox.Text;
            selectedDateCommand = product_dateTimePicker.Value;
            selectedNumCommand = number_command_textBox.Text;
            selectedNumReference = number_reference_textBox.Text;
            subject = "Problème avec la livraison";
            demande = new(selectedName, selectedDateCommand, selectedNumCommand, selectedNumReference, subject);
            problem_label.Visible = false;
            DesactivatePanels();
            ShowMessage();
        }

        private void Refund_button_Click(object sender, EventArgs e)
        {
            selectedName = name_product_textBox.Text;
            selectedDateCommand = product_dateTimePicker.Value;
            selectedNumCommand = number_command_textBox.Text;
            selectedNumReference = number_reference_textBox.Text;
            subject = "Problème avec le remboursement";
            demande = new(selectedName, selectedDateCommand, selectedNumCommand, selectedNumReference, subject);
            problem_label.Visible = false;
            DesactivatePanels();
            ShowMessage();
        }

        private void Website_button_Click(object sender, EventArgs e)
        {
            selectedName = name_product_textBox.Text;
            selectedDateCommand = product_dateTimePicker.Value;
            selectedNumCommand = number_command_textBox.Text;
            selectedNumReference = number_reference_textBox.Text;
            subject = "Problème avec le produit";
            demande = new(selectedName, selectedDateCommand, selectedNumCommand, selectedNumReference, subject);
            problem_label.Visible = false;
            DesactivatePanels();
            ShowMessage();
        }
        public void DesactivatePanels()
        {
            Panel_Command.Visible = false;
            Panel_Delivery.Visible = false;
            Panel_Refund.Visible = false;
            Panel_Website.Visible = false;
        }
        public void ActivatePanels()
        {
            Panel_Command.Visible = true;
            Panel_Delivery.Visible = true;
            Panel_Refund.Visible = true;
            Panel_Website.Visible = true;
        }

        public void ShowMessage()
        {
            info_label.Text = $"Indiqué votre message ici";
            Panel_Mail.Visible = true;
            content_textBox.Visible = true;
            subject_label.Visible = true;
            subject_label.Text = $"Sujet : {subject}";
        }
        private void Reset_button_Click(object sender, EventArgs e)
        {
            Panel_Mail.Visible = false;
            content_textBox.Visible = false;
            subject_label.Visible = false;
            ActivatePanels();
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            using var connection = new SQLiteConnection(_connectionString);
            connection.Open();
            string sql = "INSERT INTO Message (user_id, num_reference,num_command, name, date_command,description,subject) VALUES (@user_id, @num_reference, @num_command, @name, @date_command, @description, @subject)";
            if (string.IsNullOrEmpty(content_textBox.Text))
            {
                MessageBox.Show("Veuillez remplir le champ de message avant d'envoyer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(selectedName) || selectedDateCommand == DateTime.MinValue || string.IsNullOrEmpty(selectedNumCommand) || string.IsNullOrEmpty(selectedNumReference))
            {
                MessageBox.Show("Veuillez remplir tous les champs avant d'envoyer le message.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@user_id", CurrentUserId);
                command.Parameters.AddWithValue("@num_reference", selectedNumReference);
                command.Parameters.AddWithValue("@num_command", selectedNumCommand);
                command.Parameters.AddWithValue("@name", selectedName);
                command.Parameters.AddWithValue("@date_command", selectedDateCommand);
                command.Parameters.AddWithValue("@description", content_textBox.Text);
                command.Parameters.AddWithValue("@subject", subject);
                command.ExecuteNonQuery();
            }
            if (Website_button_Click != null || Refund_button_Click != null || Deliver_button_Click != null || Select_command_button_Click != null)
            {
                MessageBox.Show("Votre message a été envoyé avec succès !", "Message envoyé", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un problème avant d'envoyer le message.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
