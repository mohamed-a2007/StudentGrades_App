using System;
using System.Windows.Forms;
using System.Drawing;

namespace StudenGradesApp 
{
    public partial class Form1 : Form
    {
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblResult;
        private Label lblTitle;
        private Label lblFooter;

        public Form1()
        {
            this.Text = "نظام التقييم الدراسي";
            this.Size = new Size(800, 600);
            this.BackColor = Color.WhiteSmoke;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;

            lblTitle = new Label
            {
                Text = "🎓 نظام تقييم درجات الطلاب",
                Font = new Font("Arial", 24, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Left = 200,
                Top = 30
            };

            Label lblInputHint = new Label
            {
                Text = "رقم الطالب ID:",
                Left = 100,
                Top = 120,
                Font = new Font("Arial", 14, FontStyle.Bold)
            };

            txtSearch = new TextBox
            {
                Left = 250,
                Top = 115,
                Width = 200,
                Font = new Font("Arial", 14)
            };

            btnSearch = new Button
            {
                Text = "🔍 بحث",
                Left = 470,
                Top = 110,
                Width = 120,
                Height = 40,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 12, FontStyle.Bold)
            };

            lblResult = new Label
            {
                Left = 100,
                Top = 180,
                Width = 600,
                Height = 300,
                Font = new Font("Consolas", 14, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.FromArgb(50, 0, 0, 0) 
            };

            lblFooter = new Label
            {
                Text = "المعرفات المتاحة للبحث: S001, S002, S003, S004, S005,S006,S007",
                Font = new Font("Arial", 9, FontStyle.Italic),
                ForeColor = Color.Black,
                AutoSize = true,
                Left = 20,
                Top = 520 
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblInputHint);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnSearch);
            this.Controls.Add(lblResult);
            this.Controls.Add(lblFooter);

            btnSearch.Click += BtnSearch_Click;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var student = StudentData.Find(txtSearch.Text);

            if (student != null)
            {
                string info = $"📊 تقرير الطالب: {student.Name}\n";
                info += "━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
                foreach (var g in student.Grades)
                {
                    info += $"   • {g.Subject,-25} : {g.Score} \n";
                }

                info += "\n------------------------------------------\n";
                info += "🏆 مبروك يا بطل ومن نجاح لنجاح إن شاء الله ✨";
                lblResult.Text = info;
            }
            else
            {
                MessageBox.Show(" بالاسفل ID عفوا الادخال خاطئ تأكد من ");
            }
        }
    }
}