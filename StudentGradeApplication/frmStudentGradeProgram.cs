using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApplication
{
    public partial class frmStudentGradeProgram : Form
    {
        public frmStudentGradeProgram()
        {
            InitializeComponent();
        }
        private void generateAveButton_Click(object sender, EventArgs e)
        {
            string name = nameTB.Text;
            double englishGrade = Convert.ToDouble(englishGradeTB.Text);
            double mathGrade = Convert.ToDouble(mathGradeTB.Text);
            double scienceGrade = Convert.ToDouble(scienceGradeTB.Text);
            double filipinoGrade = Convert.ToDouble(filipinoGradeTB.Text);
            double historyGrade = Convert.ToDouble(historyGradeTB.Text);
            double averageGrade = (englishGrade + mathGrade + scienceGrade + filipinoGrade + historyGrade) / 5;

            if (averageGrade >= 75.00)
            {
                outputAverage.Visible = true;
                outputAverage.Text = "The student passed.\nThe general average of " + name + " is " + averageGrade;
            }
            else
            {
                outputAverage.Visible = true;
                outputAverage.Text = "The student failed.\nThe general average of " + name + " is " + averageGrade;
            }
        }
    }
}

