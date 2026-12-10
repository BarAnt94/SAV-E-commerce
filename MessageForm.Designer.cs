namespace SAV_E_commerce
{
    partial class MessageForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            number_command_textBox = new TextBox();
            number_command = new Label();
            product_dateTimePicker = new DateTimePicker();
            date_command = new Label();
            number_reference = new Label();
            number_reference_textBox = new TextBox();
            name_product = new Label();
            name_product_textBox = new TextBox();
            Panel_Command = new Panel();
            Select_command_button = new Button();
            problem_command_label = new Label();
            Panel_Delivery = new Panel();
            Deliver_button = new Button();
            problem_deliver_label = new Label();
            Panel_Refund = new Panel();
            Refund_button = new Button();
            refund_label = new Label();
            Panel_Website = new Panel();
            Website_button = new Button();
            problem_website_label = new Label();
            problem_label = new Label();
            Panel_NameProduct = new Panel();
            Panel_Date = new Panel();
            Panel_NumCommand = new Panel();
            Panel_NumRef = new Panel();
            info_label = new Label();
            Send_button = new Button();
            Panel_Mail = new Panel();
            sendButton = new Button();
            content_textBox = new TextBox();
            subject_label = new Label();
            Reset_button = new Button();
            Panel_Command.SuspendLayout();
            Panel_Delivery.SuspendLayout();
            Panel_Refund.SuspendLayout();
            Panel_Website.SuspendLayout();
            Panel_NameProduct.SuspendLayout();
            Panel_Date.SuspendLayout();
            Panel_NumCommand.SuspendLayout();
            Panel_NumRef.SuspendLayout();
            Panel_Mail.SuspendLayout();
            SuspendLayout();
            // 
            // number_command_textBox
            // 
            number_command_textBox.Location = new Point(3, 93);
            number_command_textBox.Name = "number_command_textBox";
            number_command_textBox.Size = new Size(283, 31);
            number_command_textBox.TabIndex = 0;
            // 
            // number_command
            // 
            number_command.AutoSize = true;
            number_command.Location = new Point(0, 65);
            number_command.Name = "number_command";
            number_command.Size = new Size(283, 25);
            number_command.TabIndex = 1;
            number_command.Text = "Indiquer le numéro de commande";
            // 
            // product_dateTimePicker
            // 
            product_dateTimePicker.Location = new Point(3, 90);
            product_dateTimePicker.Name = "product_dateTimePicker";
            product_dateTimePicker.Size = new Size(300, 31);
            product_dateTimePicker.TabIndex = 2;
            // 
            // date_command
            // 
            date_command.AutoSize = true;
            date_command.Location = new Point(3, 62);
            date_command.Name = "date_command";
            date_command.Size = new Size(256, 25);
            date_command.TabIndex = 3;
            date_command.Text = "Indiquer la date de commande";
            // 
            // number_reference
            // 
            number_reference.AutoSize = true;
            number_reference.Location = new Point(17, 52);
            number_reference.Name = "number_reference";
            number_reference.Size = new Size(265, 25);
            number_reference.TabIndex = 5;
            number_reference.Text = "Indiquer le numéro de référence";
            // 
            // number_reference_textBox
            // 
            number_reference_textBox.Location = new Point(3, 89);
            number_reference_textBox.Name = "number_reference_textBox";
            number_reference_textBox.Size = new Size(283, 31);
            number_reference_textBox.TabIndex = 4;
            // 
            // name_product
            // 
            name_product.AutoSize = true;
            name_product.Location = new Point(33, 65);
            name_product.Name = "name_product";
            name_product.Size = new Size(228, 25);
            name_product.TabIndex = 7;
            name_product.Text = "Indiquer le nom du produit";
            // 
            // name_product_textBox
            // 
            name_product_textBox.Location = new Point(14, 93);
            name_product_textBox.Name = "name_product_textBox";
            name_product_textBox.Size = new Size(283, 31);
            name_product_textBox.TabIndex = 6;
            // 
            // Panel_Command
            // 
            Panel_Command.Controls.Add(Select_command_button);
            Panel_Command.Controls.Add(problem_command_label);
            Panel_Command.Location = new Point(55, 592);
            Panel_Command.Name = "Panel_Command";
            Panel_Command.Size = new Size(300, 210);
            Panel_Command.TabIndex = 8;
            // 
            // Select_command_button
            // 
            Select_command_button.Location = new Point(75, 163);
            Select_command_button.Name = "Select_command_button";
            Select_command_button.Size = new Size(137, 34);
            Select_command_button.TabIndex = 1;
            Select_command_button.Text = "Sélectionnez";
            Select_command_button.UseVisualStyleBackColor = true;
            Select_command_button.Click += Select_command_button_Click;
            // 
            // problem_command_label
            // 
            problem_command_label.AutoSize = true;
            problem_command_label.Location = new Point(95, 49);
            problem_command_label.Name = "problem_command_label";
            problem_command_label.Size = new Size(105, 25);
            problem_command_label.TabIndex = 0;
            problem_command_label.Text = "Commande";
            // 
            // Panel_Delivery
            // 
            Panel_Delivery.Controls.Add(Deliver_button);
            Panel_Delivery.Controls.Add(problem_deliver_label);
            Panel_Delivery.Location = new Point(433, 592);
            Panel_Delivery.Name = "Panel_Delivery";
            Panel_Delivery.Size = new Size(300, 210);
            Panel_Delivery.TabIndex = 9;
            // 
            // Deliver_button
            // 
            Deliver_button.Location = new Point(65, 163);
            Deliver_button.Name = "Deliver_button";
            Deliver_button.Size = new Size(153, 34);
            Deliver_button.TabIndex = 1;
            Deliver_button.Text = "Sélectionnez";
            Deliver_button.UseVisualStyleBackColor = true;
            Deliver_button.Click += Deliver_button_Click;
            // 
            // problem_deliver_label
            // 
            problem_deliver_label.AutoSize = true;
            problem_deliver_label.Location = new Point(103, 49);
            problem_deliver_label.Name = "problem_deliver_label";
            problem_deliver_label.Size = new Size(81, 25);
            problem_deliver_label.TabIndex = 0;
            problem_deliver_label.Text = "Livraison";
            // 
            // Panel_Refund
            // 
            Panel_Refund.Controls.Add(Refund_button);
            Panel_Refund.Controls.Add(refund_label);
            Panel_Refund.Location = new Point(860, 592);
            Panel_Refund.Name = "Panel_Refund";
            Panel_Refund.Size = new Size(300, 210);
            Panel_Refund.TabIndex = 10;
            // 
            // Refund_button
            // 
            Refund_button.Location = new Point(84, 154);
            Refund_button.Name = "Refund_button";
            Refund_button.Size = new Size(153, 34);
            Refund_button.TabIndex = 1;
            Refund_button.Text = "Sélectionnez";
            Refund_button.UseVisualStyleBackColor = true;
            Refund_button.Click += Refund_button_Click;
            // 
            // refund_label
            // 
            refund_label.AutoSize = true;
            refund_label.Location = new Point(84, 64);
            refund_label.Name = "refund_label";
            refund_label.Size = new Size(143, 25);
            refund_label.TabIndex = 0;
            refund_label.Text = "Remboursement";
            // 
            // Panel_Website
            // 
            Panel_Website.Controls.Add(Website_button);
            Panel_Website.Controls.Add(problem_website_label);
            Panel_Website.Location = new Point(1218, 592);
            Panel_Website.Name = "Panel_Website";
            Panel_Website.Size = new Size(300, 210);
            Panel_Website.TabIndex = 11;
            // 
            // Website_button
            // 
            Website_button.Location = new Point(76, 154);
            Website_button.Name = "Website_button";
            Website_button.Size = new Size(153, 34);
            Website_button.TabIndex = 1;
            Website_button.Text = "Sélectionnez";
            Website_button.UseVisualStyleBackColor = true;
            Website_button.Click += Website_button_Click;
            // 
            // problem_website_label
            // 
            problem_website_label.AutoSize = true;
            problem_website_label.Location = new Point(113, 64);
            problem_website_label.Name = "problem_website_label";
            problem_website_label.Size = new Size(79, 25);
            problem_website_label.TabIndex = 0;
            problem_website_label.Text = "Site web";
            // 
            // problem_label
            // 
            problem_label.AutoSize = true;
            problem_label.Location = new Point(664, 474);
            problem_label.Name = "problem_label";
            problem_label.Size = new Size(190, 25);
            problem_label.TabIndex = 12;
            problem_label.Text = "Quel est le problème ?";
            // 
            // Panel_NameProduct
            // 
            Panel_NameProduct.Controls.Add(name_product);
            Panel_NameProduct.Controls.Add(name_product_textBox);
            Panel_NameProduct.Location = new Point(25, 131);
            Panel_NameProduct.Name = "Panel_NameProduct";
            Panel_NameProduct.Size = new Size(300, 150);
            Panel_NameProduct.TabIndex = 13;
            // 
            // Panel_Date
            // 
            Panel_Date.Controls.Add(date_command);
            Panel_Date.Controls.Add(product_dateTimePicker);
            Panel_Date.Location = new Point(736, 131);
            Panel_Date.Name = "Panel_Date";
            Panel_Date.Size = new Size(300, 150);
            Panel_Date.TabIndex = 14;
            // 
            // Panel_NumCommand
            // 
            Panel_NumCommand.Controls.Add(number_command);
            Panel_NumCommand.Controls.Add(number_command_textBox);
            Panel_NumCommand.Location = new Point(374, 131);
            Panel_NumCommand.Name = "Panel_NumCommand";
            Panel_NumCommand.Size = new Size(300, 150);
            Panel_NumCommand.TabIndex = 15;
            // 
            // Panel_NumRef
            // 
            Panel_NumRef.Controls.Add(number_reference);
            Panel_NumRef.Controls.Add(number_reference_textBox);
            Panel_NumRef.Location = new Point(1147, 131);
            Panel_NumRef.Name = "Panel_NumRef";
            Panel_NumRef.Size = new Size(300, 150);
            Panel_NumRef.TabIndex = 16;
            // 
            // info_label
            // 
            info_label.AutoSize = true;
            info_label.Location = new Point(589, 46);
            info_label.Name = "info_label";
            info_label.Size = new Size(367, 25);
            info_label.TabIndex = 17;
            info_label.Text = "Veuillez renseigner les informations suivantes\r\n";
            // 
            // Send_button
            // 
            Send_button.Location = new Point(1026, 429);
            Send_button.Name = "Send_button";
            Send_button.Size = new Size(112, 34);
            Send_button.TabIndex = 1;
            Send_button.Text = "Envoyer";
            Send_button.UseVisualStyleBackColor = true;
            // 
            // Panel_Mail
            // 
            Panel_Mail.Controls.Add(Reset_button);
            Panel_Mail.Controls.Add(sendButton);
            Panel_Mail.Controls.Add(content_textBox);
            Panel_Mail.Location = new Point(292, 380);
            Panel_Mail.Name = "Panel_Mail";
            Panel_Mail.Size = new Size(1018, 488);
            Panel_Mail.TabIndex = 8;
            // 
            // sendButton
            // 
            sendButton.Location = new Point(882, 432);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(112, 34);
            sendButton.TabIndex = 1;
            sendButton.Text = "Envoyer";
            sendButton.UseVisualStyleBackColor = true;
            sendButton.Click += sendButton_Click;
            // 
            // content_textBox
            // 
            content_textBox.Location = new Point(85, 12);
            content_textBox.Multiline = true;
            content_textBox.Name = "content_textBox";
            content_textBox.Size = new Size(838, 413);
            content_textBox.TabIndex = 0;
            // 
            // subject_label
            // 
            subject_label.AutoSize = true;
            subject_label.Location = new Point(569, 302);
            subject_label.Name = "subject_label";
            subject_label.Size = new Size(0, 25);
            subject_label.TabIndex = 18;
            // 
            // Reset_button
            // 
            Reset_button.Location = new Point(29, 431);
            Reset_button.Name = "Reset_button";
            Reset_button.Size = new Size(112, 34);
            Reset_button.TabIndex = 2;
            Reset_button.Text = "Retour";
            Reset_button.UseVisualStyleBackColor = true;
            Reset_button.Click += Reset_button_Click;
            // 
            // MessageForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1591, 855);
            Controls.Add(subject_label);
            Controls.Add(Panel_Mail);
            Controls.Add(info_label);
            Controls.Add(Panel_NumRef);
            Controls.Add(Panel_NumCommand);
            Controls.Add(Panel_Date);
            Controls.Add(Panel_NameProduct);
            Controls.Add(problem_label);
            Controls.Add(Panel_Website);
            Controls.Add(Panel_Refund);
            Controls.Add(Panel_Delivery);
            Controls.Add(Panel_Command);
            Name = "MessageForm";
            Text = "MessageForm";
            Panel_Command.ResumeLayout(false);
            Panel_Command.PerformLayout();
            Panel_Delivery.ResumeLayout(false);
            Panel_Delivery.PerformLayout();
            Panel_Refund.ResumeLayout(false);
            Panel_Refund.PerformLayout();
            Panel_Website.ResumeLayout(false);
            Panel_Website.PerformLayout();
            Panel_NameProduct.ResumeLayout(false);
            Panel_NameProduct.PerformLayout();
            Panel_Date.ResumeLayout(false);
            Panel_Date.PerformLayout();
            Panel_NumCommand.ResumeLayout(false);
            Panel_NumCommand.PerformLayout();
            Panel_NumRef.ResumeLayout(false);
            Panel_NumRef.PerformLayout();
            Panel_Mail.ResumeLayout(false);
            Panel_Mail.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox number_command_textBox;
        private Label number_command;
        private DateTimePicker product_dateTimePicker;
        private Label date_command;
        private Label number_reference;
        private TextBox number_reference_textBox;
        private Label name_product;
        private TextBox name_product_textBox;
        private Panel Panel_Command;
        private Label problem_command_label;
        private Button Select_command_button;
        private Panel Panel_Delivery;
        private Button Deliver_button;
        private Label problem_deliver_label;
        private Panel Panel_Refund;
        private Button Refund_button;
        private Label refund_label;
        private Panel Panel_Website;
        private Button Website_button;
        private Label problem_website_label;
        private Label problem_label;
        private Panel Panel_NameProduct;
        private Panel Panel_Date;
        private Panel Panel_NumCommand;
        private Panel Panel_NumRef;
        private Label info_label;
        private Button Send_button;
        private Panel Panel_Mail;
        private TextBox content_textBox;
        private Label subject_label;
        private Button sendButton;
        private Button Reset_button;
    }
}