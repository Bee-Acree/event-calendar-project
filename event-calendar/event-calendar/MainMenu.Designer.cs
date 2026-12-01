namespace event_calendar
{
    partial class MainMenu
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
            this.MainMenuTitle = new System.Windows.Forms.Label();
            this.createBandButton = new System.Windows.Forms.Button();
            this.CreateVenueButton = new System.Windows.Forms.Button();
            this.CreateEventButton = new System.Windows.Forms.Button();
            this.ViewCalendarButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // MainMenuTitle
            // 
            this.MainMenuTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.MainMenuTitle.AutoSize = true;
            this.MainMenuTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuTitle.Location = new System.Drawing.Point(596, 103);
            this.MainMenuTitle.Name = "MainMenuTitle";
            this.MainMenuTitle.Size = new System.Drawing.Size(885, 135);
            this.MainMenuTitle.TabIndex = 0;
            this.MainMenuTitle.Text = "Event Calendar";
            // 
            // createBandButton
            // 
            this.createBandButton.Location = new System.Drawing.Point(479, 357);
            this.createBandButton.Name = "createBandButton";
            this.createBandButton.Size = new System.Drawing.Size(301, 142);
            this.createBandButton.TabIndex = 1;
            this.createBandButton.Text = "Create Band/Artist";
            this.createBandButton.UseVisualStyleBackColor = true;
            this.createBandButton.Click += new System.EventHandler(this.CreateBandButton_Click);
            // 
            // CreateVenueButton
            // 
            this.CreateVenueButton.Location = new System.Drawing.Point(873, 357);
            this.CreateVenueButton.Name = "CreateVenueButton";
            this.CreateVenueButton.Size = new System.Drawing.Size(301, 142);
            this.CreateVenueButton.TabIndex = 2;
            this.CreateVenueButton.Text = "Create Venue";
            this.CreateVenueButton.UseVisualStyleBackColor = true;
            this.CreateVenueButton.Click += new System.EventHandler(this.CreateVenueButton_Click);
            // 
            // CreateEventButton
            // 
            this.CreateEventButton.Location = new System.Drawing.Point(1259, 357);
            this.CreateEventButton.Name = "CreateEventButton";
            this.CreateEventButton.Size = new System.Drawing.Size(301, 142);
            this.CreateEventButton.TabIndex = 3;
            this.CreateEventButton.Text = "Create Event";
            this.CreateEventButton.UseVisualStyleBackColor = true;
            this.CreateEventButton.Click += new System.EventHandler(this.CreateEventButton_Click);
            // 
            // ViewCalendarButton
            // 
            this.ViewCalendarButton.Location = new System.Drawing.Point(873, 703);
            this.ViewCalendarButton.Name = "ViewCalendarButton";
            this.ViewCalendarButton.Size = new System.Drawing.Size(301, 142);
            this.ViewCalendarButton.TabIndex = 4;
            this.ViewCalendarButton.Text = "View Calendar";
            this.ViewCalendarButton.UseVisualStyleBackColor = true;
            this.ViewCalendarButton.Click += new System.EventHandler(this.ViewCalendarButton_Click);
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2133, 1073);
            this.Controls.Add(this.ViewCalendarButton);
            this.Controls.Add(this.CreateEventButton);
            this.Controls.Add(this.CreateVenueButton);
            this.Controls.Add(this.createBandButton);
            this.Controls.Add(this.MainMenuTitle);
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.Name = "MainMenu";
            this.Text = "MainMenu";
            this.Load += new System.EventHandler(this.MainMenu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label MainMenuTitle;
        private System.Windows.Forms.Button createBandButton;
        private System.Windows.Forms.Button CreateVenueButton;
        private System.Windows.Forms.Button CreateEventButton;
        private System.Windows.Forms.Button ViewCalendarButton;
    }
}

