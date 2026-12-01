namespace event_calendar
{
    partial class EventMenu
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
            this.eventMenuTitleLabel = new System.Windows.Forms.Label();
            this.eventDatePicker = new System.Windows.Forms.DateTimePicker();
            this.venueTextBox = new System.Windows.Forms.TextBox();
            this.performersTextBox = new System.Windows.Forms.TextBox();
            this.ticketPriceUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.ageRestrictedCheckBox = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pwycCheckBox = new System.Windows.Forms.CheckBox();
            this.submitButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ticketPriceUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // eventMenuTitleLabel
            // 
            this.eventMenuTitleLabel.AutoSize = true;
            this.eventMenuTitleLabel.Location = new System.Drawing.Point(12, 9);
            this.eventMenuTitleLabel.Name = "eventMenuTitleLabel";
            this.eventMenuTitleLabel.Size = new System.Drawing.Size(266, 32);
            this.eventMenuTitleLabel.TabIndex = 0;
            this.eventMenuTitleLabel.Text = "Create a new event!";
            // 
            // eventDatePicker
            // 
            this.eventDatePicker.Location = new System.Drawing.Point(13, 45);
            this.eventDatePicker.Name = "eventDatePicker";
            this.eventDatePicker.Size = new System.Drawing.Size(510, 38);
            this.eventDatePicker.TabIndex = 1;
            // 
            // venueTextBox
            // 
            this.venueTextBox.Location = new System.Drawing.Point(13, 90);
            this.venueTextBox.Name = "venueTextBox";
            this.venueTextBox.Size = new System.Drawing.Size(510, 38);
            this.venueTextBox.TabIndex = 2;
            this.venueTextBox.Text = "Enter event venue";
            // 
            // performersTextBox
            // 
            this.performersTextBox.Location = new System.Drawing.Point(13, 135);
            this.performersTextBox.Multiline = true;
            this.performersTextBox.Name = "performersTextBox";
            this.performersTextBox.Size = new System.Drawing.Size(510, 191);
            this.performersTextBox.TabIndex = 3;
            this.performersTextBox.Text = "Enter bands/artists performing separated by commas";
            // 
            // ticketPriceUpDown1
            // 
            this.ticketPriceUpDown1.DecimalPlaces = 2;
            this.ticketPriceUpDown1.Location = new System.Drawing.Point(12, 364);
            this.ticketPriceUpDown1.Name = "ticketPriceUpDown1";
            this.ticketPriceUpDown1.Size = new System.Drawing.Size(510, 38);
            this.ticketPriceUpDown1.TabIndex = 4;
            this.ticketPriceUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // ageRestrictedCheckBox
            // 
            this.ageRestrictedCheckBox.AutoSize = true;
            this.ageRestrictedCheckBox.Location = new System.Drawing.Point(12, 450);
            this.ageRestrictedCheckBox.Name = "ageRestrictedCheckBox";
            this.ageRestrictedCheckBox.Size = new System.Drawing.Size(318, 36);
            this.ageRestrictedCheckBox.TabIndex = 5;
            this.ageRestrictedCheckBox.Text = "Age Restricted Event";
            this.ageRestrictedCheckBox.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 329);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 32);
            this.label1.TabIndex = 6;
            this.label1.Text = "Ticket price:";
            // 
            // pwycCheckBox
            // 
            this.pwycCheckBox.AutoSize = true;
            this.pwycCheckBox.Location = new System.Drawing.Point(12, 408);
            this.pwycCheckBox.Name = "pwycCheckBox";
            this.pwycCheckBox.Size = new System.Drawing.Size(400, 36);
            this.pwycCheckBox.TabIndex = 7;
            this.pwycCheckBox.Text = "Pay What You Can (PWYC)";
            this.pwycCheckBox.UseVisualStyleBackColor = true;
            this.pwycCheckBox.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // submitButton
            // 
            this.submitButton.Location = new System.Drawing.Point(90, 505);
            this.submitButton.Name = "submitButton";
            this.submitButton.Size = new System.Drawing.Size(335, 74);
            this.submitButton.TabIndex = 8;
            this.submitButton.Text = "Submit";
            this.submitButton.UseVisualStyleBackColor = true;
            this.submitButton.Click += new System.EventHandler(this.submitButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(90, 585);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(335, 74);
            this.exitButton.TabIndex = 9;
            this.exitButton.Text = "Done";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // EventMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(535, 685);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.submitButton);
            this.Controls.Add(this.pwycCheckBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ageRestrictedCheckBox);
            this.Controls.Add(this.ticketPriceUpDown1);
            this.Controls.Add(this.performersTextBox);
            this.Controls.Add(this.venueTextBox);
            this.Controls.Add(this.eventDatePicker);
            this.Controls.Add(this.eventMenuTitleLabel);
            this.Name = "EventMenu";
            this.Text = "EventMenu";
            ((System.ComponentModel.ISupportInitialize)(this.ticketPriceUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label eventMenuTitleLabel;
        private System.Windows.Forms.DateTimePicker eventDatePicker;
        private System.Windows.Forms.TextBox venueTextBox;
        private System.Windows.Forms.TextBox performersTextBox;
        private System.Windows.Forms.NumericUpDown ticketPriceUpDown1;
        private System.Windows.Forms.CheckBox ageRestrictedCheckBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox pwycCheckBox;
        private System.Windows.Forms.Button submitButton;
        private System.Windows.Forms.Button exitButton;
    }
}