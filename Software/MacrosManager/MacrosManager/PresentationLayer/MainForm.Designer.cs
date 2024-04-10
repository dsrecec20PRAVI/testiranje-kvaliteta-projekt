namespace PresentationLayer
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlNavigationIndicator = new System.Windows.Forms.Panel();
            this.lblProfile = new System.Windows.Forms.Label();
            this.pbProfile = new System.Windows.Forms.PictureBox();
            this.lblFood = new System.Windows.Forms.Label();
            this.pbFood = new System.Windows.Forms.PictureBox();
            this.lblStats = new System.Windows.Forms.Label();
            this.pbStats = new System.Windows.Forms.PictureBox();
            this.lblLog = new System.Windows.Forms.Label();
            this.pbLog = new System.Windows.Forms.PictureBox();
            this.lblToday = new System.Windows.Forms.Label();
            this.pbToday = new System.Windows.Forms.PictureBox();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbProfile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFood)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbStats)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLog)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbToday)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(190)))), ((int)(((byte)(200)))));
            this.panel1.Controls.Add(this.pnlNavigationIndicator);
            this.panel1.Controls.Add(this.lblProfile);
            this.panel1.Controls.Add(this.pbProfile);
            this.panel1.Controls.Add(this.lblFood);
            this.panel1.Controls.Add(this.pbFood);
            this.panel1.Controls.Add(this.lblStats);
            this.panel1.Controls.Add(this.pbStats);
            this.panel1.Controls.Add(this.lblLog);
            this.panel1.Controls.Add(this.pbLog);
            this.panel1.Controls.Add(this.lblToday);
            this.panel1.Controls.Add(this.pbToday);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(76, 681);
            this.panel1.TabIndex = 0;
            // 
            // pnlNavigationIndicator
            // 
            this.pnlNavigationIndicator.BackColor = System.Drawing.Color.White;
            this.pnlNavigationIndicator.Location = new System.Drawing.Point(0, 12);
            this.pnlNavigationIndicator.Name = "pnlNavigationIndicator";
            this.pnlNavigationIndicator.Size = new System.Drawing.Size(5, 40);
            this.pnlNavigationIndicator.TabIndex = 1;
            // 
            // lblProfile
            // 
            this.lblProfile.AutoSize = true;
            this.lblProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblProfile.Font = new System.Drawing.Font("Roboto", 9.75F);
            this.lblProfile.ForeColor = System.Drawing.Color.White;
            this.lblProfile.Location = new System.Drawing.Point(17, 634);
            this.lblProfile.Name = "lblProfile";
            this.lblProfile.Size = new System.Drawing.Size(43, 15);
            this.lblProfile.TabIndex = 14;
            this.lblProfile.Text = "Profile";
            this.lblProfile.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblProfile.Click += new System.EventHandler(this.lblProfile_Click);
            // 
            // pbProfile
            // 
            this.pbProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbProfile.Image = global::PresentationLayer.Properties.Resources.icon_profile;
            this.pbProfile.Location = new System.Drawing.Point(18, 591);
            this.pbProfile.Margin = new System.Windows.Forms.Padding(18, 30, 3, 3);
            this.pbProfile.Name = "pbProfile";
            this.pbProfile.Size = new System.Drawing.Size(40, 40);
            this.pbProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbProfile.TabIndex = 13;
            this.pbProfile.TabStop = false;
            this.pbProfile.Click += new System.EventHandler(this.pbProfile_Click);
            // 
            // lblFood
            // 
            this.lblFood.AutoSize = true;
            this.lblFood.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblFood.Font = new System.Drawing.Font("Roboto", 9.75F);
            this.lblFood.ForeColor = System.Drawing.Color.White;
            this.lblFood.Location = new System.Drawing.Point(20, 319);
            this.lblFood.Name = "lblFood";
            this.lblFood.Size = new System.Drawing.Size(35, 15);
            this.lblFood.TabIndex = 12;
            this.lblFood.Text = "Food";
            this.lblFood.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFood.Click += new System.EventHandler(this.lblFood_Click);
            // 
            // pbFood
            // 
            this.pbFood.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbFood.Image = global::PresentationLayer.Properties.Resources.icon_food;
            this.pbFood.Location = new System.Drawing.Point(18, 276);
            this.pbFood.Margin = new System.Windows.Forms.Padding(18, 30, 3, 3);
            this.pbFood.Name = "pbFood";
            this.pbFood.Size = new System.Drawing.Size(40, 40);
            this.pbFood.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFood.TabIndex = 11;
            this.pbFood.TabStop = false;
            this.pbFood.Click += new System.EventHandler(this.pbFood_Click);
            // 
            // lblStats
            // 
            this.lblStats.AutoSize = true;
            this.lblStats.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblStats.Font = new System.Drawing.Font("Roboto", 9.75F);
            this.lblStats.ForeColor = System.Drawing.Color.White;
            this.lblStats.Location = new System.Drawing.Point(20, 231);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(37, 15);
            this.lblStats.TabIndex = 10;
            this.lblStats.Text = "Stats";
            this.lblStats.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStats.Click += new System.EventHandler(this.lblStats_Click);
            // 
            // pbStats
            // 
            this.pbStats.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbStats.Image = global::PresentationLayer.Properties.Resources.icon_stats;
            this.pbStats.Location = new System.Drawing.Point(18, 188);
            this.pbStats.Margin = new System.Windows.Forms.Padding(18, 30, 3, 3);
            this.pbStats.Name = "pbStats";
            this.pbStats.Size = new System.Drawing.Size(40, 40);
            this.pbStats.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbStats.TabIndex = 9;
            this.pbStats.TabStop = false;
            this.pbStats.Click += new System.EventHandler(this.pbStats_Click);
            // 
            // lblLog
            // 
            this.lblLog.AutoSize = true;
            this.lblLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblLog.Font = new System.Drawing.Font("Roboto", 9.75F);
            this.lblLog.ForeColor = System.Drawing.Color.White;
            this.lblLog.Location = new System.Drawing.Point(25, 143);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(28, 15);
            this.lblLog.TabIndex = 8;
            this.lblLog.Text = "Log";
            this.lblLog.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLog.Click += new System.EventHandler(this.lblLog_Click);
            // 
            // pbLog
            // 
            this.pbLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbLog.Image = global::PresentationLayer.Properties.Resources.icon_log;
            this.pbLog.Location = new System.Drawing.Point(18, 100);
            this.pbLog.Margin = new System.Windows.Forms.Padding(18, 30, 3, 3);
            this.pbLog.Name = "pbLog";
            this.pbLog.Size = new System.Drawing.Size(40, 40);
            this.pbLog.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbLog.TabIndex = 7;
            this.pbLog.TabStop = false;
            this.pbLog.Click += new System.EventHandler(this.pbLog_Click);
            // 
            // lblToday
            // 
            this.lblToday.AutoSize = true;
            this.lblToday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblToday.Font = new System.Drawing.Font("Roboto", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToday.ForeColor = System.Drawing.Color.White;
            this.lblToday.Location = new System.Drawing.Point(18, 55);
            this.lblToday.Name = "lblToday";
            this.lblToday.Size = new System.Drawing.Size(41, 15);
            this.lblToday.TabIndex = 6;
            this.lblToday.Text = "Today";
            this.lblToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblToday.Click += new System.EventHandler(this.lblToday_Click);
            // 
            // pbToday
            // 
            this.pbToday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbToday.Image = ((System.Drawing.Image)(resources.GetObject("pbToday.Image")));
            this.pbToday.Location = new System.Drawing.Point(18, 12);
            this.pbToday.Margin = new System.Windows.Forms.Padding(18, 3, 3, 3);
            this.pbToday.Name = "pbToday";
            this.pbToday.Size = new System.Drawing.Size(40, 40);
            this.pbToday.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbToday.TabIndex = 1;
            this.pbToday.TabStop = false;
            this.pbToday.Click += new System.EventHandler(this.pbToday_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlContent.Location = new System.Drawing.Point(76, 0);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1188, 681);
            this.pnlContent.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Macros Manager";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbProfile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFood)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbStats)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLog)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbToday)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pbToday;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.PictureBox pbLog;
        private System.Windows.Forms.Label lblToday;
        private System.Windows.Forms.Label lblFood;
        private System.Windows.Forms.PictureBox pbFood;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.PictureBox pbStats;
        private System.Windows.Forms.Label lblProfile;
        private System.Windows.Forms.PictureBox pbProfile;
        private System.Windows.Forms.Panel pnlNavigationIndicator;
        private System.Windows.Forms.Panel pnlContent;
    }
}