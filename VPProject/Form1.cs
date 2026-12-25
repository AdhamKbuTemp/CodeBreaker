using CodeBreaker;
using System.ComponentModel;
namespace VPProject
{
    public partial class Form1 : Form
    {
        private Random random = new Random();
        private string secretCode = "";
        private int codeLength = 3;
        private int attempts = 10;
        private int score = 0;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CodeLength { get; set; } = 3;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int MaxAttempts { get; set; } = 10;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int UserId { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ScoreMultiplier { get; set; } = 1; public Form1()


        {
            InitializeComponent();
            GenerateCode();

        }
        private void GenerateCode()
        {
            secretCode = "";

            while (secretCode.Length < codeLength)
            {
                string digit = random.Next(0, 10).ToString();

                if (!secretCode.Contains(digit))
                {
                    secretCode += digit;
                }
            }
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            string guess = txtGuess.Text.Trim();

            if (guess.Length != codeLength)
            {
                MessageBox.Show($"Enter exactly {codeLength} digits.");
                return;
            }

            if (!int.TryParse(guess, out _) ||
                !guess.All(c => c >= '0' && c <= '9'))
            {
                MessageBox.Show("Enter numbers only.");
                return;
            }

            if (guess.Distinct().Count() != codeLength)
            {
                MessageBox.Show("Digits must not repeat.");
                return;
            }

            int correctPosition = 0;
            int wrongPosition = 0;
            int incorrect = 0;

            for (int i = 0; i < codeLength; i++)
            {
                if (guess[i] == secretCode[i])
                {
                    correctPosition++;
                }
                else if (secretCode.Contains(guess[i]))
                {
                    wrongPosition++;
                }
                else
                {
                    incorrect++;
                }
            }
            ListViewItem item = new ListViewItem(guess);

            item.SubItems.Add(correctPosition.ToString());
            item.SubItems.Add(wrongPosition.ToString());
            item.SubItems.Add(incorrect.ToString());

            lstHistory.Items.Add(item);

            txtGuess.Clear();
            txtGuess.Focus();
            attempts--;
            lblAttempts.Text = $"Attempts: {attempts}";
            if (correctPosition == codeLength)
            {
                score = (attempts + 1) * 100 * ScoreMultiplier;
                lblScore.Text = $"Score: {score}";
                lblSecret.Text = secretCode;

                btnGuess.Enabled = false;
                txtGuess.Enabled = false;
                string level = codeLength == 3 ? "Easy" : "Hard";
                Database.SaveScore(UserId, level, score);
                MessageBox.Show($"You cracked the code! Score: {score}");
            }
            else if (attempts == 0)
            {
                lblSecret.Text = secretCode;

                btnGuess.Enabled = false;
                txtGuess.Enabled = false;
                string level = codeLength == 3 ? "Easy" : "Hard";
                Database.SaveScore(UserId, level, 0);
                MessageBox.Show($"Game Over! The code was {secretCode}");
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            attempts = MaxAttempts;
            score = 0;

            GenerateCode();

            lblAttempts.Text = $"Attempts: {attempts}";
            lblScore.Text = $"Score: {score}";
            lblSecret.Text = new string('?', codeLength);

            lstHistory.Items.Clear();
            txtGuess.Clear();

            btnGuess.Enabled = true;
            txtGuess.Enabled = true;

            txtGuess.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            codeLength = CodeLength;
            attempts = MaxAttempts;

            lblAttempts.Text = $"Attempts: {attempts}";
            lblSecret.Text = new string('?', codeLength);

            GenerateCode();
        }
    }
}
