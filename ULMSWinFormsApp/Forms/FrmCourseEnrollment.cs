using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmCourseEnrollment : Form
    {
        // FIX: store enrolments in memory for duplicate check
        private static List<Enrollment> enrolments = new List<Enrollment>();

        public FrmCourseEnrollment()
        {
            InitializeComponent();
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            string studentId = txtEnrollStudentId.Text;
            string course = cmbCourse.Text;
            string semester = cmbSemester.Text;

            // FIX: duplicate enrolment validation
            foreach (var eItem in enrolments)
            {
                if (eItem.StudentId == studentId && eItem.CourseName == course)
                {
                    MessageBox.Show("Student is already enrolled in this course!");
                    return;
                }
            }

            Enrollment enrollment = new Enrollment
            {
                StudentId = studentId,
                StudentName = txtEnrollStudentName.Text,
                CourseName = course,
                Semester = semester
            };

            enrolments.Add(enrollment);

            txtEnrollmentOutput.Text =
                "Enrollment completed successfully!" + Environment.NewLine +
                "Student ID: " + enrollment.StudentId + Environment.NewLine +
                "Student Name: " + enrollment.StudentName + Environment.NewLine +
                "Course: " + enrollment.CourseName + Environment.NewLine +
                "Semester: " + enrollment.Semester;
        }
    
    private void btnClearEnrollment_Click(object sender, EventArgs e)
        {
            txtEnrollStudentId.Clear();
            txtEnrollStudentName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtEnrollmentOutput.Clear();
            txtEnrollStudentId.Focus();

         }
        private void btnBackEnrollment_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
    