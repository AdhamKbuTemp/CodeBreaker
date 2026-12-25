namespace VPProject
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblInstruction = new Label();
            lblTitle = new Label();
            lblScore = new Label();
            lblSecret = new Label();
            lblAttempts = new Label();
            txtGuess = new TextBox();
            btnRestart = new Button();
            lstHistory = new ListView();
            guess = new ColumnHeader();
            correct = new ColumnHeader();
            wrong = new ColumnHeader();
            incorrect = new ColumnHeader();
            btnGuess = new Button();
            SuspendLayout();
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.Location = new Point(315, 193);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(94, 15);
            lblInstruction.TabIndex = 0;
            lblInstruction.Text = "Enter your guess";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(315, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(89, 15);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "CODE BREAKER";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(35, 79);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(48, 15);
            lblScore.TabIndex = 2;
            lblScore.Text = "Score: 0";
            // 
            // lblSecret
            // 
            lblSecret.AutoSize = true;
            lblSecret.Location = new Point(347, 143);
            lblSecret.Name = "lblSecret";
            lblSecret.Size = new Size(28, 15);
            lblSecret.TabIndex = 3;
            lblSecret.Text = "? ? ?";
            // 
            // lblAttempts
            // 
            lblAttempts.AutoSize = true;
            lblAttempts.Location = new Point(35, 109);
            lblAttempts.Name = "lblAttempts";
            lblAttempts.Size = new Size(74, 15);
            lblAttempts.TabIndex = 4;
            lblAttempts.Text = "Attempts: 10";
            // 
            // txtGuess
            // 
            txtGuess.Location = new Point(285, 211);
            txtGuess.Name = "txtGuess";
            txtGuess.Size = new Size(149, 23);
            txtGuess.TabIndex = 5;
            // 
            // btnRestart
            // 
            btnRestart.Location = new Point(35, 19);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(110, 48);
            btnRestart.TabIndex = 6;
            btnRestart.Text = "Restart";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Click += btnRestart_Click;
            // 
            // lstHistory
            // 
            lstHistory.Columns.AddRange(new ColumnHeader[] { guess, correct, wrong, incorrect });
            lstHistory.FullRowSelect = true;
            lstHistory.GridLines = true;
            lstHistory.Location = new Point(12, 308);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(776, 97);
            lstHistory.TabIndex = 8;
            lstHistory.UseCompatibleStateImageBehavior = false;
            lstHistory.View = View.Details;
            // 
            // guess
            // 
            guess.Text = "Guess";
            guess.Width = 130;
            // 
            // correct
            // 
            correct.Text = "Correct Position";
            correct.Width = 130;
            // 
            // wrong
            // 
            wrong.Text = "Wrong Position";
            wrong.Width = 130;
            // 
            // incorrect
            // 
            incorrect.Text = "Incorrect";
            incorrect.Width = 130;
            // 
            // btnGuess
            // 
            btnGuess.Location = new Point(315, 258);
            btnGuess.Name = "btnGuess";
            btnGuess.Size = new Size(94, 44);
            btnGuess.TabIndex = 9;
            btnGuess.Text = "Guess";
            btnGuess.UseVisualStyleBackColor = true;
            btnGuess.Click += btnGuess_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGuess);
            Controls.Add(lstHistory);
            Controls.Add(btnRestart);
            Controls.Add(txtGuess);
            Controls.Add(lblAttempts);
            Controls.Add(lblSecret);
            Controls.Add(lblScore);
            Controls.Add(lblTitle);
            Controls.Add(lblInstruction);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInstruction;
        private Label lblTitle;
        private Label lblScore;
        private Label lblSecret;
        private Label lblAttempts;
        private TextBox txtGuess;
        private Button btnRestart;
        private ListView lstHistory;
        private ColumnHeader guess;
        private ColumnHeader correct;
        private ColumnHeader wrong;
        private ColumnHeader incorrect;
        private Button btnGuess;
    }
}
