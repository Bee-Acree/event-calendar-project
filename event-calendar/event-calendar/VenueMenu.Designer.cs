namespace event_calendar
{
    partial class VenueMenu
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
            this.venueMenuTitleLabel = new System.Windows.Forms.Label();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.addressTextBox = new System.Windows.Forms.TextBox();
            this.ageRestrictedCheckBox = new System.Windows.Forms.CheckBox();
            this.exitButton = new System.Windows.Forms.Button();
            this.submitButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // venueMenuTitleLabel
            // 
            this.venueMenuTitleLabel.AutoSize = true;
            this.venueMenuTitleLabel.Location = new System.Drawing.Point(13, 13);
            this.venueMenuTitleLabel.Name = "venueMenuTitleLabel";
            this.venueMenuTitleLabel.Size = new System.Drawing.Size(215, 32);
            this.venueMenuTitleLabel.TabIndex = 0;
            this.venueMenuTitleLabel.Text = "Create a venue!";
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new System.Drawing.Point(13, 49);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(775, 38);
            this.nameTextBox.TabIndex = 1;
            this.nameTextBox.Text = "Enter name of venue";
            // 
            // addressTextBox
            // 
            this.addressTextBox.Location = new System.Drawing.Point(13, 94);
            this.addressTextBox.Multiline = true;
            this.addressTextBox.Name = "addressTextBox";
            this.addressTextBox.Size = new System.Drawing.Size(775, 194);
            this.addressTextBox.TabIndex = 2;
            this.addressTextBox.Text = "Enter address";
            // 
            // ageRestrictedCheckBox
            // 
            this.ageRestrictedCheckBox.AutoSize = true;
            this.ageRestrictedCheckBox.Location = new System.Drawing.Point(13, 295);
            this.ageRestrictedCheckBox.Name = "ageRestrictedCheckBox";
            this.ageRestrictedCheckBox.Size = new System.Drawing.Size(245, 36);
            this.ageRestrictedCheckBox.TabIndex = 3;
            this.ageRestrictedCheckBox.Text = "Age Restriction";
            this.ageRestrictedCheckBox.UseVisualStyleBackColor = true;
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(146, 417);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(509, 74);
            this.exitButton.TabIndex = 11;
            this.exitButton.Text = "Done";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // submitButton
            // 
            this.submitButton.Location = new System.Drawing.Point(146, 337);
            this.submitButton.Name = "submitButton";
            this.submitButton.Size = new System.Drawing.Size(509, 74);
            this.submitButton.TabIndex = 10;
            this.submitButton.Text = "Submit";
            this.submitButton.UseVisualStyleBackColor = true;
            this.submitButton.Click += new System.EventHandler(this.submitButton_Click);
            // 
            // VenueMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 501);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.submitButton);
            this.Controls.Add(this.ageRestrictedCheckBox);
            this.Controls.Add(this.addressTextBox);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.venueMenuTitleLabel);
            this.Name = "VenueMenu";
            this.Text = "VenueMenu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label venueMenuTitleLabel;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox addressTextBox;
        private System.Windows.Forms.CheckBox ageRestrictedCheckBox;
        private System.Windows.Forms.Button exitButton;
        private System.Windows.Forms.Button submitButton;
    }
}