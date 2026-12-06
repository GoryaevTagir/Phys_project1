using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Phys_project1
{
    public partial class RocketForm : Form
    {
        private System.Windows.Forms.Timer animationTimer;
        private TrackBar fuelTrackBar;       // подача горючего
        private TrackBar oxidizerTrackBar;   // подача окислителя
        private Label fuelLabel, oxidizerLabel;
        private Label infoLabel, errorLabel;
        private Panel canvas;

        private int fuelPercent = 50;
        private int oxidizerPercent = 50;

        private class Particle
        {
            public PointF Pos;
            public PointF Vel;
            public float Life;
            public float Size;
            public Color Color;
        }
        private readonly System.Collections.Generic.List<Particle> flameParticles = new();
        private Random rng = new Random();

        private double thrust = 0;        // условная тяга
        private double isp = 0;           // удельный импульс

        public RocketForm()
        {
            InitializeComponent();

            this.Text = "Ракетный двигатель";
            this.ClientSize = new Size(760, 560);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Управление
            fuelLabel = new Label { Location = new Point(10, 10), Size = new Size(200, 20), Text = "Горючее: 50%" };
            fuelTrackBar = new TrackBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 50,
                Location = new Point(10, 30),
                Size = new Size(200, 45),
                TickFrequency = 10
            };
            fuelTrackBar.ValueChanged += (s, e) =>
            {
                fuelPercent = fuelTrackBar.Value;
                fuelLabel.Text = $"Горючее: {fuelPercent}%";
            };

            oxidizerLabel = new Label { Location = new Point(10, 85), Size = new Size(200, 20), Text = "Окислитель: 50%" };
            oxidizerTrackBar = new TrackBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 50,
                Location = new Point(10, 105),
                Size = new Size(200, 45),
                TickFrequency = 10
            };
            oxidizerTrackBar.ValueChanged += (s, e) =>
            {
                oxidizerPercent = oxidizerTrackBar.Value;
                oxidizerLabel.Text = $"Окислитель: {oxidizerPercent}%";
            };

            infoLabel = new Label
            {
                Location = new Point(10, 160),
                Size = new Size(240, 110),
                Font = new Font("Consolas", 9f)
            };
            errorLabel = new Label
            {
                Location = new Point(10, 280),
                Size = new Size(240, 80),
                Font = new Font("Consolas", 9.5f, FontStyle.Bold),
                ForeColor = Color.Red
            };

            canvas = new BufferedPanel
            {
                Location = new Point(260, 10),
                Size = new Size(490, 540),
                BackColor = Color.Black
            };
            canvas.Paint += Canvas_Paint;

            this.Controls.Add(fuelLabel);
            this.Controls.Add(fuelTrackBar);
            this.Controls.Add(oxidizerLabel);
            this.Controls.Add(oxidizerTrackBar);
            this.Controls.Add(infoLabel);
            this.Controls.Add(errorLabel);
            this.Controls.Add(canvas);

            animationTimer = new System.Windows.Forms.Timer { Interval = 16 };
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            // Проверка смеси
            if (fuelPercent < 10 && oxidizerPercent < 10)
                errorLabel.Text = "ОШИБКА: нет подачи компонентов — двигатель не запустится!";
            else if (fuelPercent < 10)
                errorLabel.Text = "ОШИБКА: недостаточно горючего!";
            else if (oxidizerPercent < 10)
                errorLabel.Text = "ОШИБКА: недостаточно окислителя!";
            else if (fuelPercent > 90 && oxidizerPercent > 90)
                errorLabel.Text = "ОШИБКА: перерасход компонентов — риск разрушения камеры!";
            else if (Math.Abs(fuelPercent - oxidizerPercent) > 60)
                errorLabel.Text = "ОШИБКА: сильный дисбаланс смеси (неоптимальное соотношение)!";
            else
                errorLabel.Text = "";

            // Расчёт тяги и удельного импульса
            double mix = Math.Min(fuelPercent, oxidizerPercent) / 100.0;
            double balance = 1.0 - Math.Abs(fuelPercent - oxidizerPercent) / 100.0;
            double efficiency = mix * (0.5 + 0.5 * balance);

            thrust = 120.0 * efficiency;               // условные единицы тяги
            isp = 250.0 + 150.0 * balance;             // удельный импульс, с

            // Генерация пламени при наличии смеси
            bool engineRunning = fuelPercent >= 10 && oxidizerPercent >= 10;
            if (engineRunning)
            {
                int n = (int)(efficiency * 12);
                float nozzleX = canvas.Width * 0.62f;
                float nozzleY = canvas.Height * 0.5f;

                for (int i = 0; i < n; i++)
                {
                    double ang = (rng.NextDouble() - 0.5) * 0.6;
                    float speed = 4f + (float)rng.NextDouble() * 6f * (float)efficiency;
                    flameParticles.Add(new Particle
                    {
                        Pos = new PointF(nozzleX, nozzleY + (float)(rng.NextDouble() - 0.5) * 10),
                        Vel = new PointF((float)(Math.Cos(ang) * speed), (float)(Math.Sin(ang) * speed)),
                        Life = 1f,
                        Size = 6f + (float)rng.NextDouble() * 10f,
                        Color = Color.FromArgb(255, 255, (int)(100 + rng.Next(0, 155)), 0)
                    });
                }
            }

            // Обновление частиц
            for (int i = flameParticles.Count - 1; i >= 0; i--)
            {
                var p = flameParticles[i];
                p.Pos = new PointF(p.Pos.X + p.Vel.X, p.Pos.Y + p.Vel.Y);
                p.Vel = new PointF(p.Vel.X * 0.96f, p.Vel.Y * 0.96f);
                p.Size *= 1.03f;
                p.Life -= 0.03f;
                if (p.Life <= 0 || p.Pos.X > canvas.Width + 50) flameParticles.RemoveAt(i);
            }

            // Обновление информации
            infoLabel.Text = $"Горючее: {fuelPercent}%\n" +
                             $"Окислитель: {oxidizerPercent}%\n" +
                             $"Тяга: {thrust:F1} кН\n" +
                             $"Уд. импульс: {isp:F0} с\n" +
                             $"Эффективность: {efficiency * 100:F0}%";

            canvas.Invalidate();
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float cx = canvas.Width / 2f;
            float cy = canvas.Height / 2f;

            // Корпус ракеты (слева)
            float bodyX = 30;
            float bodyY = cy - 45;
            float bodyW = 160;
            float bodyH = 90;

            using (var bodyBrush = new LinearGradientBrush(
                new RectangleF(bodyX, bodyY, bodyW, bodyH),
                Color.Silver, Color.Gray, 90f))
            {
                g.FillRectangle(bodyBrush, bodyX, bodyY, bodyW, bodyH);
            }
            g.DrawRectangle(Pens.WhiteSmoke, bodyX, bodyY, bodyW, bodyH);

            // Носовой конус
            PointF[] nose =
            {
                new PointF(bodyX + bodyW, bodyY),
                new PointF(bodyX + bodyW + 60, cy),
                new PointF(bodyX + bodyW, bodyY + bodyH)
            };
            using (var noseBrush = new SolidBrush(Color.DarkRed))
                g.FillPolygon(noseBrush, nose);

            // Камера сгорания
            float chamberX = bodyX + 20;
            float chamberY = bodyY + 25;
            float chamberW = 70;
            float chamberH = 40;
            Color chamberColor = fuelPercent >= 10 && oxidizerPercent >= 10
                ? Color.FromArgb(255, 255, 140, 0)
                : Color.FromArgb(80, 60, 60, 60);
            using (var cb = new SolidBrush(chamberColor))
                g.FillRectangle(cb, chamberX, chamberY, chamberW, chamberH);
            g.DrawRectangle(Pens.White, chamberX, chamberY, chamberW, chamberH);
            g.DrawString("Камера", new Font("Consolas", 8f), Brushes.White, chamberX + 12, chamberY + 12);

            // Сопло Лаваля
            PointF[] nozzle =
            {
                new PointF(bodyX + bodyW, cy - 20),
                new PointF(bodyX + bodyW, cy + 20),
                new PointF(bodyX + bodyW + 35, cy + 35),
                new PointF(bodyX + bodyW + 35, cy - 35)
            };
            using (var nb = new SolidBrush(Color.DimGray))
                g.FillPolygon(nb, nozzle);
            g.DrawPolygon(Pens.WhiteSmoke, nozzle);

            // Пламя (частицы)
            foreach (var p in flameParticles)
            {
                int a = (int)(220 * p.Life);
                if (a < 10) continue;
                using var b = new SolidBrush(Color.FromArgb(a, p.Color));
                g.FillEllipse(b, p.Pos.X - p.Size / 2, p.Pos.Y - p.Size / 2, p.Size, p.Size);
            }

            // Стрелка тяги
            if (thrust > 1)
            {
                float arrowLen = (float)(40 + thrust * 0.6);
                float ax = bodyX + bodyW + 45;
                using var ap = new Pen(Color.LimeGreen, 3);
                using var cap = new SolidBrush(Color.LimeGreen);
                g.DrawLine(ap, ax, cy, ax + arrowLen, cy);
                PointF[] head =
                {
                    new PointF(ax + arrowLen, cy),
                    new PointF(ax + arrowLen - 12, cy - 8),
                    new PointF(ax + arrowLen - 12, cy + 8)
                };
                g.FillPolygon(cap, head);
                using var f = new Font("Consolas", 9f, FontStyle.Bold);
                g.DrawString($"Тяга {thrust:F0} кН", f, Brushes.LimeGreen, ax, cy - 25);
            }

            // Соотношение компонентов (индикатор)
            float barX = bodyX;
            float barY = bodyY + bodyH + 20;
            float barW = bodyW + 60;
            float barH = 14;

            g.DrawRectangle(Pens.White, barX, barY, barW, barH);
            float ratio = fuelPercent + oxidizerPercent > 0
                ? fuelPercent / (float)(fuelPercent + oxidizerPercent)
                : 0.5f;
            using (var fb = new SolidBrush(Color.Orange))
                g.FillRectangle(fb, barX, barY, barW * ratio, barH);
            using (var ob = new SolidBrush(Color.DeepSkyBlue))
                g.FillRectangle(ob, barX + barW * ratio, barY, barW * (1 - ratio), barH);
            g.DrawString("Горючее", new Font("Consolas", 7f), Brushes.Orange, barX, barY + barH + 2);
            g.DrawString("Окислитель", new Font("Consolas", 7f), Brushes.DeepSkyBlue, barX + barW - 60, barY + barH + 2);
        }
    }
}