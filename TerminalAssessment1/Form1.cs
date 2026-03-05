using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TerminalAssessment1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    MessageBox.Show("Please enter the student's name.", "Input Error");
                    return;
                }

                Student s = new Student(
                    txtFirstName.Text,
                    txtLastName.Text,
                    double.Parse(txtPrelim.Text),
                    double.Parse(txtMidterm.Text),
                    double.Parse(txtFinal.Text)
                );

                double avg = s.ComputeAverage();
                string remarks = s.GetRemarks();

                lblResult.Text = $"Full Name: {s.GetFullName()}\n" +
                                 $"Average: {avg:F2}\n" +
                                 $"Remarks: {remarks}";

                lblResult.ForeColor = (remarks == "Passed") ? Color.Green : Color.Red;
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for the grades.", "Numeric Error");
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPrelim.Clear();
            txtMidterm.Clear();
            txtFinal.Clear();
            lblResult.Text = "Result: ---";
            lblResult.ForeColor = Color.Black;
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e) { }

        private void btnLoad_Click_1(object sender, EventArgs e)
        {

        }

        private void lstHistory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

    public interface IGradeReport
    {
        string GetRemarks();
    }

    public abstract class GradeCalculator
    {
        public abstract double ComputeAverage();
    }

    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string GetFullName() => $"{FirstName} {LastName}";
    }

    public class Student : Person, IGradeReport
    {
        public double PrelimGrade { get; set; }
        public double MidtermGrade { get; set; }
        public double FinalGrade { get; set; }

        public Student(string fn, string ln, double p, double m, double f)
        {
            FirstName = fn; LastName = ln;
            PrelimGrade = p; MidtermGrade = m; FinalGrade = f;
        }

        public double ComputeAverage() => (PrelimGrade + MidtermGrade + FinalGrade) / 3;

        public string GetRemarks() => ComputeAverage() >= 75 ? "Passed" : "Failed";
    }
}