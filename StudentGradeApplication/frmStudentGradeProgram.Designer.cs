namespace StudentGradeApplication
{
    partial class frmStudentGradeProgram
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
            this.nameL = new System.Windows.Forms.Label();
            this.nameTB = new System.Windows.Forms.TextBox();
            this.gradesL = new System.Windows.Forms.Label();
            this.englishGradeTB = new System.Windows.Forms.TextBox();
            this.mathGradeTB = new System.Windows.Forms.TextBox();
            this.scienceGradeTB = new System.Windows.Forms.TextBox();
            this.filipinoGradeTB = new System.Windows.Forms.TextBox();
            this.historyGradeTB = new System.Windows.Forms.TextBox();
            this.englishL = new System.Windows.Forms.Label();
            this.mathL = new System.Windows.Forms.Label();
            this.scienceL = new System.Windows.Forms.Label();
            this.filipinoL = new System.Windows.Forms.Label();
            this.historyL = new System.Windows.Forms.Label();
            this.generateAveButton = new System.Windows.Forms.Button();
            this.outputAverage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // nameL
            // 
            this.nameL.AutoSize = true;
            this.nameL.Location = new System.Drawing.Point(12, 9);
            this.nameL.Name = "nameL";
            this.nameL.Size = new System.Drawing.Size(38, 13);
            this.nameL.TabIndex = 0;
            this.nameL.Text = "Name:";
            // 
            // nameTB
            // 
            this.nameTB.Location = new System.Drawing.Point(56, 6);
            this.nameTB.Name = "nameTB";
            this.nameTB.Size = new System.Drawing.Size(279, 20);
            this.nameTB.TabIndex = 1;
            // 
            // gradesL
            // 
            this.gradesL.AutoSize = true;
            this.gradesL.Location = new System.Drawing.Point(60, 33);
            this.gradesL.Name = "gradesL";
            this.gradesL.Size = new System.Drawing.Size(41, 13);
            this.gradesL.TabIndex = 2;
            this.gradesL.Text = "Grades";
            // 
            // englishGradeTB
            // 
            this.englishGradeTB.Location = new System.Drawing.Point(56, 49);
            this.englishGradeTB.Name = "englishGradeTB";
            this.englishGradeTB.Size = new System.Drawing.Size(100, 20);
            this.englishGradeTB.TabIndex = 3;
            // 
            // mathGradeTB
            // 
            this.mathGradeTB.Location = new System.Drawing.Point(56, 75);
            this.mathGradeTB.Name = "mathGradeTB";
            this.mathGradeTB.Size = new System.Drawing.Size(100, 20);
            this.mathGradeTB.TabIndex = 4;
            // 
            // scienceGradeTB
            // 
            this.scienceGradeTB.Location = new System.Drawing.Point(56, 101);
            this.scienceGradeTB.Name = "scienceGradeTB";
            this.scienceGradeTB.Size = new System.Drawing.Size(100, 20);
            this.scienceGradeTB.TabIndex = 5;
            // 
            // filipinoGradeTB
            // 
            this.filipinoGradeTB.Location = new System.Drawing.Point(56, 127);
            this.filipinoGradeTB.Name = "filipinoGradeTB";
            this.filipinoGradeTB.Size = new System.Drawing.Size(100, 20);
            this.filipinoGradeTB.TabIndex = 6;
            // 
            // historyGradeTB
            // 
            this.historyGradeTB.Location = new System.Drawing.Point(56, 153);
            this.historyGradeTB.Name = "historyGradeTB";
            this.historyGradeTB.Size = new System.Drawing.Size(100, 20);
            this.historyGradeTB.TabIndex = 7;
            // 
            // englishL
            // 
            this.englishL.AutoSize = true;
            this.englishL.Location = new System.Drawing.Point(12, 52);
            this.englishL.Name = "englishL";
            this.englishL.Size = new System.Drawing.Size(41, 13);
            this.englishL.TabIndex = 8;
            this.englishL.Text = "English";
            // 
            // mathL
            // 
            this.mathL.AutoSize = true;
            this.mathL.Location = new System.Drawing.Point(12, 78);
            this.mathL.Name = "mathL";
            this.mathL.Size = new System.Drawing.Size(31, 13);
            this.mathL.TabIndex = 9;
            this.mathL.Text = "Math";
            // 
            // scienceL
            // 
            this.scienceL.AutoSize = true;
            this.scienceL.Location = new System.Drawing.Point(12, 104);
            this.scienceL.Name = "scienceL";
            this.scienceL.Size = new System.Drawing.Size(46, 13);
            this.scienceL.TabIndex = 10;
            this.scienceL.Text = "Science";
            // 
            // filipinoL
            // 
            this.filipinoL.AutoSize = true;
            this.filipinoL.Location = new System.Drawing.Point(12, 130);
            this.filipinoL.Name = "filipinoL";
            this.filipinoL.Size = new System.Drawing.Size(39, 13);
            this.filipinoL.TabIndex = 11;
            this.filipinoL.Text = "Filipino";
            // 
            // historyL
            // 
            this.historyL.AutoSize = true;
            this.historyL.Location = new System.Drawing.Point(12, 156);
            this.historyL.Name = "historyL";
            this.historyL.Size = new System.Drawing.Size(39, 13);
            this.historyL.TabIndex = 12;
            this.historyL.Text = "History";
            // 
            // generateAveButton
            // 
            this.generateAveButton.BackColor = System.Drawing.SystemColors.ControlLight;
            this.generateAveButton.Location = new System.Drawing.Point(15, 179);
            this.generateAveButton.Name = "generateAveButton";
            this.generateAveButton.Size = new System.Drawing.Size(141, 23);
            this.generateAveButton.TabIndex = 13;
            this.generateAveButton.Text = "Generate Average";
            this.generateAveButton.UseVisualStyleBackColor = false;
            this.generateAveButton.Click += new System.EventHandler(this.generateAveButton_Click);
            // 
            // outputAverage
            // 
            this.outputAverage.AutoSize = true;
            this.outputAverage.Location = new System.Drawing.Point(300, 108);
            this.outputAverage.Name = "outputAverage";
            this.outputAverage.Size = new System.Drawing.Size(51, 13);
            this.outputAverage.TabIndex = 14;
            this.outputAverage.Text = "Initial text";
            this.outputAverage.Visible = false;
            // 
            // frmStudentGradeProgram
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.outputAverage);
            this.Controls.Add(this.generateAveButton);
            this.Controls.Add(this.historyL);
            this.Controls.Add(this.filipinoL);
            this.Controls.Add(this.scienceL);
            this.Controls.Add(this.mathL);
            this.Controls.Add(this.englishL);
            this.Controls.Add(this.historyGradeTB);
            this.Controls.Add(this.filipinoGradeTB);
            this.Controls.Add(this.scienceGradeTB);
            this.Controls.Add(this.mathGradeTB);
            this.Controls.Add(this.englishGradeTB);
            this.Controls.Add(this.gradesL);
            this.Controls.Add(this.nameTB);
            this.Controls.Add(this.nameL);
            this.Name = "frmStudentGradeProgram";
            this.Text = "Student Grade Application";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label nameL;
        private System.Windows.Forms.TextBox nameTB;
        private System.Windows.Forms.Label gradesL;
        private System.Windows.Forms.TextBox englishGradeTB;
        private System.Windows.Forms.TextBox mathGradeTB;
        private System.Windows.Forms.TextBox scienceGradeTB;
        private System.Windows.Forms.TextBox filipinoGradeTB;
        private System.Windows.Forms.TextBox historyGradeTB;
        private System.Windows.Forms.Label englishL;
        private System.Windows.Forms.Label mathL;
        private System.Windows.Forms.Label scienceL;
        private System.Windows.Forms.Label filipinoL;
        private System.Windows.Forms.Label historyL;
        private System.Windows.Forms.Button generateAveButton;
        private System.Windows.Forms.Label outputAverage;
    }
}

