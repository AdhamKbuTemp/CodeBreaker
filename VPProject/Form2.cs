using CodeBreaker;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
namespace VPProject
{


    public partial class Form2 : Form
    {


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int UserId { get; set; }
        public Form2()
        {
            InitializeComponent();
        }

        private void btnEasy_Click(object sender, EventArgs e)
        {
            Form1 game = new Form1();

            game.CodeLength = 3;
            game.MaxAttempts = 10;
            game.ScoreMultiplier = 1;

            game.UserId = UserId;
            game.ShowDialog();
            LoadScores();
        }

        private void btnHard_Click(object sender, EventArgs e)
        {
            Form1 game = new Form1();

            game.CodeLength = 4;
            game.MaxAttempts = 8;
            game.ScoreMultiplier = 2;

            game.UserId = UserId;
            game.ShowDialog();
            LoadScores();
        }

        private void menuExport_Click(object sender, EventArgs e)
        {
            List<int> scores = Database.GetScores(UserId);

            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "Text Files (*.txt)|*.txt";
            dialog.FileName = "scores.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(dialog.FileName))
                {
                    for (int i = 0; i < scores.Count; i++)
                    {
                        writer.WriteLine($"Game {i + 1}: {scores[i]} points");
                    }
                }

                MessageBox.Show("Results exported successfully.");
            }
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private Chart chartScores = new Chart();

        private void LoadScores()
        {
            List<int> scores = Database.GetScores(UserId);

            chartScores.Series["Scores"].Points.Clear();

            for (int i = 0; i < scores.Count; i++)
            {
                chartScores.Series["Scores"].Points.AddXY(i + 1, scores[i]);
            }
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            chartScores.Dock = DockStyle.Fill;

            chartScores.ChartAreas.Add(new ChartArea("Main"));

            Series series = new Series("Scores");
            series.ChartType = SeriesChartType.Column;

            chartScores.Series.Add(series);

            pnlChart.Controls.Add(chartScores);

            LoadScores();
        }
    }
}
