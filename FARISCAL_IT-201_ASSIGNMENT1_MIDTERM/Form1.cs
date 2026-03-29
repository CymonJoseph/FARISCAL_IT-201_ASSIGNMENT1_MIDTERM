using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FARISCAL_IT_201_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            textBox48.ReadOnly = true;
            textBox49.ReadOnly = true;
            textBox50.ReadOnly = true;
            textBox51.ReadOnly = true;
            textBox52.ReadOnly = true;
            textBox53.ReadOnly = true;
            textBox54.ReadOnly = true;
            textBox55.ReadOnly = true;
            textBox56.ReadOnly = true;
            textBox57.ReadOnly = true;
            textBox58.ReadOnly = true;
            textBox59.ReadOnly = true;
            textBox60.ReadOnly = true;
            textBox61.ReadOnly = true;
            textBox62.ReadOnly = true;
            textBox63.ReadOnly = true;
            textBox64.ReadOnly = true;
            textBox65.ReadOnly = true;
            textBox66.ReadOnly = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] cpInputs = { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6 };
                double sum = 0;

                for (int i = 0; i < cpInputs.Length; i++)
                {
                    double score = double.Parse(cpInputs[i].Text);
                    // IF Validation
                    if (score < 0 || score > 100)
                    {
                        MessageBox.Show("Score must be between 0-100");
                        return;
                    }
                    sum += score;
                }
                // Calculate the Average first
                double average = sum / cpInputs.Length;

                // Apply the 10% 
                double tenPercentContribution = average * 0.10;

                textBox48.Text = (sum / cpInputs.Length).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers in Class Performance."); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Array of the 4 Lab TextBoxes
                TextBox[] labInputs = { textBox7, textBox8, textBox9, textBox10 };
                double sum = 0;

                for (int i = 0; i < labInputs.Length; i++)
                {
                    double score = double.Parse(labInputs[i].Text);
                    if (score < 0 || score > 100) { MessageBox.Show("Score must be 0-100"); return; }
                    sum += score;
                }

                // Calculation: (Average) * 10%
                double average = sum / labInputs.Length;
                textBox49.Text = (average * 0.10).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers in Laboratory."); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] quizInputs = { textBox11, textBox12, textBox13 };
                double sum = 0;

                for (int i = 0; i < quizInputs.Length; i++)
                {
                    double score = double.Parse(quizInputs[i].Text);
                    if (score < 0 || score > 100) { MessageBox.Show("Score must be 0-100"); return; }
                    sum += score;
                }

                // Calculation: (Average) * 20%
                double average = sum / quizInputs.Length;
                textBox50.Text = (average * 0.20).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers in Quizzes."); }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] labExamInputs = { textBox14, textBox15 };
                double sum = 0;

                for (int i = 0; i < labExamInputs.Length; i++)
                {
                    double score = double.Parse(labExamInputs[i].Text);
                    if (score < 0 || score > 100) { MessageBox.Show("Score must be 0-100"); return; }
                    sum += score;
                }

                // Calculation: (Average) * 20%
                double average = sum / labExamInputs.Length;
                textBox51.Text = (average * 0.20).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers in Lab Exam."); }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                double score = double.Parse(textBox16.Text);

                if (score < 0 || score > 100)
                {
                    MessageBox.Show("Score must be between 0-100");
                    return;
                }

                // Calculation: (Score) * 40% 
                textBox52.Text = (score * 0.40).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter a valid Written Exam score."); }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Get the weighted totals from each of the 5 GroupBoxes
                double cpWeighted = double.Parse(textBox48.Text);
                double labExWeighted = double.Parse(textBox49.Text);
                double quizWeighted = double.Parse(textBox50.Text);
                double labExamWeighted = double.Parse(textBox51.Text);
                double writtenWeighted = double.Parse(textBox52.Text);

                // 2. Sum them to get the Raw Prelim Grade (0-100)
                double rawPrelimGrade = cpWeighted + labExWeighted + quizWeighted + labExamWeighted + writtenWeighted;

                // 3. Validation: IF Statement to check if the grade is within a realistic range
                if (rawPrelimGrade > 100)
                {
                    MessageBox.Show("Error: Prelim grade exceeds 100. Please check individual totals.");
                    return;
                }

                // 4. Calculate the 33% contribution for the Final Grade
                double prelimContribution = rawPrelimGrade * 0.33;

                // 5. Display the result
                textBox53.Text = prelimContribution.ToString("F2");
            }
            catch (FormatException)
            {
                // TRY-CATCH: If any of the 5 group totals are empty
                MessageBox.Show("Please compute all 5 group box before calculating the Prelim Section total.");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Using IF Statement to ask the user for confirmation
            DialogResult result = MessageBox.Show("Are you sure you want to clear all Prelim fields?",
                                                  "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Using Try-Catch to handle any UI update errors
                try
                {
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    textBox6.Clear();
                    textBox7.Clear();
                    textBox8.Clear();
                    textBox9.Clear();
                    textBox10.Clear();
                    textBox11.Clear();
                    textBox12.Clear();
                    textBox13.Clear();
                    textBox14.Clear();
                    textBox15.Clear();
                    textBox16.Clear();
                    textBox48.Clear();
                    textBox49.Clear();
                    textBox50.Clear();
                    textBox51.Clear();
                    textBox52.Clear();
                    textBox53.Clear();
                    textBox1.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while clearing: " + ex.Message);
                }
            }
            else
            {
                return;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] cpInputs = { textBox17, textBox18, textBox19, textBox20, textBox21, textBox22 };
                double sum = 0;

                for (int i = 0; i < cpInputs.Length; i++)
                {
                    double score = double.Parse(cpInputs[i].Text);
                    // IF Validation
                    if (score < 0 || score > 100)
                    {
                        MessageBox.Show("Score must be between 0-100");
                        return;
                    }
                    sum += score;
                }
                // Calculate the Average first
                double average = sum / cpInputs.Length;

                // Apply the 10% 
                double tenPercentContribution = average * 0.10;

                textBox54.Text = (sum / cpInputs.Length).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers in Class Performance."); }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                // Array of the 4 Lab TextBoxes
                TextBox[] labInputs = { textBox23, textBox24, textBox25, textBox26 };
                double sum = 0;

                for (int i = 0; i < labInputs.Length; i++)
                {
                    double score = double.Parse(labInputs[i].Text);
                    if (score < 0 || score > 100) { MessageBox.Show("Score must be 0-100"); return; }
                    sum += score;
                }

                // Calculation: (Average) * 10%
                double average = sum / labInputs.Length;
                textBox55.Text = (average * 0.10).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers in Laboratory."); }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] quizInputs = { textBox27, textBox28, textBox29 };
                double sum = 0;

                for (int i = 0; i < quizInputs.Length; i++)
                {
                    double score = double.Parse(quizInputs[i].Text);
                    if (score < 0 || score > 100) { MessageBox.Show("Score must be 0-100"); return; }
                    sum += score;
                }

                // Calculation: (Average) * 20%
                double average = sum / quizInputs.Length;
                textBox56.Text = (average * 0.20).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers in Quizzes."); }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] labExamInputs = { textBox30, textBox31 };
                double sum = 0;

                for (int i = 0; i < labExamInputs.Length; i++)
                {
                    double score = double.Parse(labExamInputs[i].Text);
                    if (score < 0 || score > 100) { MessageBox.Show("Score must be 0-100"); return; }
                    sum += score;
                }

                // Calculation: (Average) * 20%
                double average = sum / labExamInputs.Length;
                textBox57.Text = (average * 0.20).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers in Lab Exam."); }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            try
            {
                double score = double.Parse(textBox32.Text);

                if (score < 0 || score > 100)
                {
                    MessageBox.Show("Score must be between 0-100");
                    return;
                }

                // Calculation: (Score) * 40% 
                textBox58.Text = (score * 0.40).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter a valid Written Exam score."); }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Get the weighted totals from each of the 5 GroupBoxes
                double cpWeighted = double.Parse(textBox54.Text);
                double labExWeighted = double.Parse(textBox55.Text);
                double quizWeighted = double.Parse(textBox56.Text);
                double labExamWeighted = double.Parse(textBox57.Text);
                double writtenWeighted = double.Parse(textBox58.Text);

                // 2. Sum them to get the Raw Prelim Grade (0-100)
                double rawPrelimGrade = cpWeighted + labExWeighted + quizWeighted + labExamWeighted + writtenWeighted;

                // 3. Validation: IF Statement to check if the grade is within a realistic range
                if (rawPrelimGrade > 100)
                {
                    MessageBox.Show("Error: Prelim grade exceeds 100. Please check individual totals.");
                    return;
                }

                // 4. Calculate the 33% contribution for the Final Grade
                double prelimContribution = rawPrelimGrade * 0.33;

                // 5. Display the result
                textBox59.Text = prelimContribution.ToString("F2");
            }
            catch (FormatException)
            {
                // TRY-CATCH: If any of the 5 group totals are empty
                MessageBox.Show("Please compute all 5 group box before calculating the Midterm Section total.");
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            // Using IF Statement to ask the user for confirmation
            DialogResult result = MessageBox.Show("Are you sure you want to clear the Midterm fields?",
                                                  "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // Using Try-Catch to handle any potential UI errors safely
                try
                {
                    textBox17.Clear();
                    textBox18.Clear();
                    textBox19.Clear();
                    textBox20.Clear();
                    textBox21.Clear();
                    textBox22.Clear();
                    textBox23.Clear();
                    textBox24.Clear();
                    textBox25.Clear();
                    textBox26.Clear();
                    textBox27.Clear();
                    textBox28.Clear();
                    textBox29.Clear();
                    textBox30.Clear();
                    textBox31.Clear();
                    textBox54.Clear();
                    textBox55.Clear();
                    textBox56.Clear();
                    textBox58.Clear();
                    textBox59.Clear();
                    textBox17.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
            else
            {
                return;
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] cpInputs = { textBox33, textBox34, textBox35, textBox36, textBox37, textBox38 };
                double sum = 0;

                for (int i = 0; i < cpInputs.Length; i++)
                {
                    double score = double.Parse(cpInputs[i].Text);
                    // IF Validation
                    if (score < 0 || score > 100)
                    {
                        MessageBox.Show("Score must be between 0-100");
                        return;
                    }
                    sum += score;
                }
                // Calculate the Average first
                double average = sum / cpInputs.Length;

                // Apply the 10% 
                double tenPercentContribution = average * 0.5;

                textBox60.Text = (sum / cpInputs.Length).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers in Class Performance."); }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            try
            {
                // Array of the 4 Lab TextBoxes
                TextBox[] labInputs = { textBox39, textBox40, textBox41, textBox42 };
                double sum = 0;

                for (int i = 0; i < labInputs.Length; i++)
                {
                    double score = double.Parse(labInputs[i].Text);
                    if (score < 0 || score > 100) { MessageBox.Show("Score must be 0-100"); return; }
                    sum += score;
                }

                // Calculation: (Average) * 10%
                double average = sum / labInputs.Length;
                textBox61.Text = (average * 0.10).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers in Laboratory."); }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] quizInputs = { textBox43, textBox44, textBox45 };
                double sum = 0;

                for (int i = 0; i < quizInputs.Length; i++)
                {
                    double score = double.Parse(quizInputs[i].Text);
                    if (score < 0 || score > 100) { MessageBox.Show("Score must be 0-100"); return; }
                    sum += score;
                }

                // Calculation: (Average) * 20%
                double average = sum / quizInputs.Length;
                textBox62.Text = (average * 0.20).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers in Quizzes."); }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            try
            {
                double score = double.Parse(textBox46.Text);

                if (score < 0 || score > 100)
                {
                    MessageBox.Show("Score must be between 0-100");
                    return;
                }

                // Calculation: (Score) * 25% 
                textBox63.Text = (score * 0.40).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter a valid Final Project score."); }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            try
            {
                double score = double.Parse(textBox47.Text);

                if (score < 0 || score > 100)
                {
                    MessageBox.Show("Score must be between 0-100");
                    return;
                }

                // Calculation: (Score) * 40% 
                textBox64.Text = (score * 0.40).ToString("F2");
            }
            catch (FormatException) { MessageBox.Show("Please enter a valid Written Exam score."); }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Get the weighted totals from each of the 5 GroupBoxes
                double cpWeighted = double.Parse(textBox60.Text);
                double labExWeighted = double.Parse(textBox61.Text);
                double quizWeighted = double.Parse(textBox62.Text);
                double labExamWeighted = double.Parse(textBox63.Text);
                double writtenWeighted = double.Parse(textBox64.Text);

                // 2. Sum them to get the Raw Prelim Grade (0-100)
                double rawPrelimGrade = cpWeighted + labExWeighted + quizWeighted + labExamWeighted + writtenWeighted;

                // 3. Validation: IF Statement to check if the grade is within a realistic range
                if (rawPrelimGrade > 100)
                {
                    MessageBox.Show("Error: Prelim grade exceeds 100. Please check individual totals.");
                    return;
                }

                // 4. Calculate the 33% contribution for the Final Grade
                double prelimContribution = rawPrelimGrade * 0.33;

                // 5. Display the result
                textBox65.Text = prelimContribution.ToString("F2");
            }
            catch (FormatException)
            {
                // TRY-CATCH: If any of the 5 group totals are empty
                MessageBox.Show("Please compute all 5 group box before calculating the Finals Section total.");
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            // Using IF Statement to ask the user for confirmation
            DialogResult result = MessageBox.Show("Are you sure you want to clear the Midterm fields?",
                                                  "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes) {
                // Using Try-Catch to handle any potential UI errors safely
                try
                {
                    textBox33.Clear();
                    textBox34.Clear();
                    textBox35.Clear();
                    textBox36.Clear();  
                    textBox37.Clear();  
                    textBox38.Clear();
                    textBox39.Clear();
                    textBox40.Clear();
                    textBox41.Clear();
                    textBox42.Clear();
                    textBox43.Clear();
                    textBox44.Clear();
                    textBox45.Clear();
                    textBox46.Clear();
                    textBox47.Clear();
                    textBox60.Clear();
                    textBox61.Clear();
                    textBox62.Clear();
                    textBox63.Clear();
                    textBox65.Clear();
                }
                catch (Exception ex) {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
            else {
                return;
            }
        }

        private void textBox66_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button22_Click(object sender, EventArgs e)
        {
            double num1 = 0, num2 = 0, num3 = 0;

            double.TryParse(textBox53.Text, out num1);
            double.TryParse(textBox59.Text, out num2);
            double.TryParse(textBox65.Text, out num3);

            double finalGrade = num1 + num2 + num3;
            textBox66.Text = finalGrade.ToString();
        }

        private void button23_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to close?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes) {
                this.Close();
            }
        }
    }
}
