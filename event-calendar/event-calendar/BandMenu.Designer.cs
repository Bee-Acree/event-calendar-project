namespace event_calendar
{
    partial class BandMenu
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
            this.BandMenuTitleLabel = new System.Windows.Forms.Label();
            this.bandGroupBox = new System.Windows.Forms.GroupBox();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.artistGroupBox = new System.Windows.Forms.GroupBox();
            this.submitBandButton = new System.Windows.Forms.Button();
            this.genreTextBox = new System.Windows.Forms.TextBox();
            this.membersTextBox = new System.Windows.Forms.TextBox();
            this.cityTextBox = new System.Windows.Forms.TextBox();
            this.instrumentsTextBox = new System.Windows.Forms.TextBox();
            this.bandsTextBox = new System.Windows.Forms.TextBox();
            this.submitArtistButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.bandGroupBox.SuspendLayout();
            this.artistGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // BandMenuTitleLabel
            // 
            this.BandMenuTitleLabel.AutoSize = true;
            this.BandMenuTitleLabel.Location = new System.Drawing.Point(12, 9);
            this.BandMenuTitleLabel.Name = "BandMenuTitleLabel";
            this.BandMenuTitleLabel.Size = new System.Drawing.Size(361, 32);
            this.BandMenuTitleLabel.TabIndex = 0;
            this.BandMenuTitleLabel.Text = "Create a new band or artist!";
            // 
            // bandGroupBox
            // 
            this.bandGroupBox.Controls.Add(this.submitBandButton);
            this.bandGroupBox.Controls.Add(this.cityTextBox);
            this.bandGroupBox.Controls.Add(this.membersTextBox);
            this.bandGroupBox.Controls.Add(this.genreTextBox);
            this.bandGroupBox.Location = new System.Drawing.Point(18, 88);
            this.bandGroupBox.Name = "bandGroupBox";
            this.bandGroupBox.Size = new System.Drawing.Size(392, 525);
            this.bandGroupBox.TabIndex = 1;
            this.bandGroupBox.TabStop = false;
            this.bandGroupBox.Text = "Band";
            this.bandGroupBox.Enter += new System.EventHandler(this.BandOrArtistGroupBox_Enter);
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new System.Drawing.Point(18, 44);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(770, 38);
            this.nameTextBox.TabIndex = 2;
            this.nameTextBox.Text = "Enter band/artist name here";
            // 
            // artistGroupBox
            // 
            this.artistGroupBox.Controls.Add(this.submitArtistButton);
            this.artistGroupBox.Controls.Add(this.bandsTextBox);
            this.artistGroupBox.Controls.Add(this.instrumentsTextBox);
            this.artistGroupBox.Location = new System.Drawing.Point(416, 88);
            this.artistGroupBox.Name = "artistGroupBox";
            this.artistGroupBox.Size = new System.Drawing.Size(372, 525);
            this.artistGroupBox.TabIndex = 2;
            this.artistGroupBox.TabStop = false;
            this.artistGroupBox.Text = "Artist";
            // 
            // submitBandButton
            // 
            this.submitBandButton.Location = new System.Drawing.Point(106, 457);
            this.submitBandButton.Name = "submitBandButton";
            this.submitBandButton.Size = new System.Drawing.Size(187, 58);
            this.submitBandButton.TabIndex = 3;
            this.submitBandButton.Text = "Create Band";
            this.submitBandButton.UseVisualStyleBackColor = true;
            // 
            // genreTextBox
            // 
            this.genreTextBox.Location = new System.Drawing.Point(6, 37);
            this.genreTextBox.Name = "genreTextBox";
            this.genreTextBox.Size = new System.Drawing.Size(380, 38);
            this.genreTextBox.TabIndex = 0;
            this.genreTextBox.Text = "Enter genre(s)";
            this.genreTextBox.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // membersTextBox
            // 
            this.membersTextBox.Location = new System.Drawing.Point(6, 125);
            this.membersTextBox.Multiline = true;
            this.membersTextBox.Name = "membersTextBox";
            this.membersTextBox.Size = new System.Drawing.Size(380, 326);
            this.membersTextBox.TabIndex = 1;
            this.membersTextBox.Text = "Enter member names separated by commas";
            // 
            // cityTextBox
            // 
            this.cityTextBox.Location = new System.Drawing.Point(6, 81);
            this.cityTextBox.Name = "cityTextBox";
            this.cityTextBox.Size = new System.Drawing.Size(380, 38);
            this.cityTextBox.TabIndex = 2;
            this.cityTextBox.Text = "Enter city of origin";
            // 
            // instrumentsTextBox
            // 
            this.instrumentsTextBox.Location = new System.Drawing.Point(7, 37);
            this.instrumentsTextBox.Multiline = true;
            this.instrumentsTextBox.Name = "instrumentsTextBox";
            this.instrumentsTextBox.Size = new System.Drawing.Size(359, 192);
            this.instrumentsTextBox.TabIndex = 3;
            this.instrumentsTextBox.Text = "Enter instruments used separated by commas";
            // 
            // bandsTextBox
            // 
            this.bandsTextBox.Location = new System.Drawing.Point(7, 235);
            this.bandsTextBox.Multiline = true;
            this.bandsTextBox.Name = "bandsTextBox";
            this.bandsTextBox.Size = new System.Drawing.Size(359, 216);
            this.bandsTextBox.TabIndex = 4;
            this.bandsTextBox.Text = "Enter bands separated by commas";
            // 
            // submitArtistButton
            // 
            this.submitArtistButton.Location = new System.Drawing.Point(97, 457);
            this.submitArtistButton.Name = "submitArtistButton";
            this.submitArtistButton.Size = new System.Drawing.Size(191, 58);
            this.submitArtistButton.TabIndex = 4;
            this.submitArtistButton.Text = "Create Artist";
            this.submitArtistButton.UseVisualStyleBackColor = true;
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(24, 619);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(758, 57);
            this.exitButton.TabIndex = 3;
            this.exitButton.Text = "Done";
            this.exitButton.UseVisualStyleBackColor = true;
            // 
            // BandMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 686);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.artistGroupBox);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.bandGroupBox);
            this.Controls.Add(this.BandMenuTitleLabel);
            this.Name = "BandMenu";
            this.Text = "BandMenu";
            this.bandGroupBox.ResumeLayout(false);
            this.bandGroupBox.PerformLayout();
            this.artistGroupBox.ResumeLayout(false);
            this.artistGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label BandMenuTitleLabel;
        private System.Windows.Forms.GroupBox bandGroupBox;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox genreTextBox;
        private System.Windows.Forms.GroupBox artistGroupBox;
        private System.Windows.Forms.Button submitBandButton;
        private System.Windows.Forms.TextBox cityTextBox;
        private System.Windows.Forms.TextBox membersTextBox;
        private System.Windows.Forms.Button submitArtistButton;
        private System.Windows.Forms.TextBox bandsTextBox;
        private System.Windows.Forms.TextBox instrumentsTextBox;
        private System.Windows.Forms.Button exitButton;
    }
}