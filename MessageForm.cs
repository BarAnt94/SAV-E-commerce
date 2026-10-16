using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SAV_E_commerce
{
    public partial class MessageForm : Form
    {
        string selectedName = "";
        DateTime selectedDateCommand = DateTime.MinValue;
        string selectedNumCommand = "";
        string selectedNumReference = "";

        string subject = "";
        public MessageForm()
        {
            InitializeComponent();
            Panel_Mail.Visible = false;
            content_textBox.Visible = false;
            subject_label.Visible = false;
        }

        private void Select_command_button_Click(object sender, EventArgs e)
        {
            selectedName = name_product_textBox.Text;
            selectedDateCommand = product_dateTimePicker.Value;
            selectedNumCommand = number_command_textBox.Text;
            selectedNumReference = number_reference_textBox.Text;
            subject = "Problème avec la commande";
            Demande_SAV demande = new(selectedName, selectedDateCommand, selectedNumCommand, selectedNumReference, subject);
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
            Demande_SAV demande = new(selectedName, selectedDateCommand, selectedNumCommand, selectedNumReference, subject);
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
            Demande_SAV demande = new(selectedName, selectedDateCommand, selectedNumCommand, selectedNumReference, subject);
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
            Demande_SAV demande = new(selectedName, selectedDateCommand, selectedNumCommand, selectedNumReference, subject);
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

        public void ShowMessage()
        {
            info_label.Text = $"Indiqué votre message ici";
            Panel_Mail.Visible = true;
            content_textBox.Visible = true;
            subject_label.Visible = true;
            subject_label.Text = $"Sujet : {subject}";
        }
    }
}
