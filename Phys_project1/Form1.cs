using System;
using System.Drawing;
using System.Windows.Forms;

namespace Phys_project1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Text = "Физические модели двигателей";
            this.ClientSize = new Size(420, 320);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            var title = new Label
            {
                Text = "Выберите модель двигателя",
                Location = new Point(20, 20),
                Size = new Size(380, 30),
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnDvs = new Button
            {
                Text = "1. ДВС (кривошипно-шатунный)",
                Location = new Point(40, 70),
                Size = new Size(340, 55),
                Font = new Font("Segoe UI", 11f)
            };
            btnDvs.Click += (s, e) => new DvsForm().ShowDialog(this);

            var btnMotor = new Button
            {
                Text = "2. Электродвигатель (ШИМ)",
                Location = new Point(40, 140),
                Size = new Size(340, 55),
                Font = new Font("Segoe UI", 11f)
            };
            btnMotor.Click += (s, e) => new ElectricMotorForm().ShowDialog(this);

            var btnRocket = new Button
            {
                Text = "3. Ракетный двигатель",
                Location = new Point(40, 210),
                Size = new Size(340, 55),
                Font = new Font("Segoe UI", 11f)
            };
            btnRocket.Click += (s, e) => new RocketForm().ShowDialog(this);

            this.Controls.Add(title);
            this.Controls.Add(btnDvs);
            this.Controls.Add(btnMotor);
            this.Controls.Add(btnRocket);
        }
    }
}