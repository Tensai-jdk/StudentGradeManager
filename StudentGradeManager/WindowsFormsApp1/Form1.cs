using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {

        int[] grades = new int[10];

        
        int index = 0;

        public Form1()
        {
            InitializeComponent();
        }


        static double ComputeAverage(int[] numbers, int count)
        {
            int sum = 0;

            for (int i = 0; i < count; i++)
            {
                sum += numbers[i];
            }

            double average = (double)sum / count;
            return average;
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int grade = Convert.ToInt32(txtGrade.Text);

                if (grade < 0 || grade > 100)
                {
                    MessageBox.Show("Grade must be between 0 and 100.");
                    return;
                }

                grades[index] = grade;
                lstGrades.Items.Add(grade);

                index++;

                txtGrade.Clear();
                txtGrade.Focus();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid number.");
            }
            catch (IndexOutOfRangeException)
            {
                MessageBox.Show("Maximum number of grades reached.");
            }
        }


        private void btnAverage_Click(object sender, EventArgs e)
        {
            try
            {
                if (index == 0)
                {
                    MessageBox.Show("No grades entered.");
                    return;
                }

                double avg = ComputeAverage(grades, index);
                lblResult.Text = "Average: " + avg.ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            lstGrades.Items.Clear();
            txtGrade.Clear();
            lblResult.Text = "Average:";
            index = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}