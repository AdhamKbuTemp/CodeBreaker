namespace VPProject
{
    partial class Form2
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
            lblTitle = new Label();
            btnEasy = new Button();
            btnHard = new Button();
            menuStrip1 = new MenuStrip();
            menuExport = new ToolStripMenuItem();
            mnuLogout = new ToolStripMenuItem();
            pnlChart = new Panel();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(167, 42);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(89, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Select Difficulty";
            // 
            // btnEasy
            // 
            btnEasy.Location = new Point(167, 60);
            btnEasy.Name = "btnEasy";
            btnEasy.Size = new Size(89, 41);
            btnEasy.TabIndex = 1;
            btnEasy.Text = "Easy";
            btnEasy.UseVisualStyleBackColor = true;
            btnEasy.Click += btnEasy_Click;
            // 
            // btnHard
            // 
            btnHard.Location = new Point(167, 107);
            btnHard.Name = "btnHard";
            btnHard.Size = new Size(89, 42);
            btnHard.TabIndex = 2;
            btnHard.Text = "Hard";
            btnHard.UseVisualStyleBackColor = true;
            btnHard.Click += btnHard_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuExport, mnuLogout });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(432, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuExport
            // 
            menuExport.Name = "menuExport";
            menuExport.Size = new Size(92, 20);
            menuExport.Text = "Export Results";
            menuExport.Click += menuExport_Click;
            // 
            // mnuLogout
            // 
            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new Size(57, 20);
            mnuLogout.Text = "Logout";
            mnuLogout.Click += mnuLogout_Click;
            // 
            // pnlChart
            // 
            pnlChart.Location = new Point(12, 155);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(408, 130);
            pnlChart.TabIndex = 4;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 292);
            Controls.Add(pnlChart);
            Controls.Add(btnHard);
            Controls.Add(btnEasy);
            Controls.Add(lblTitle);
            Controls.Add(menuStrip1);
            MaximizeBox = false;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Select Difficulty";
            Load += Form2_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnEasy;
        private Button btnHard;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuExport;
        private ToolStripMenuItem mnuLogout;
        private Panel pnlChart;
    }
}