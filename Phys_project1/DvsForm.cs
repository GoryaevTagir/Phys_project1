using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Phys_project1
{
    public partial class DvsForm : Form
    {
        private System.Windows.Forms.Timer animationTimer;
        private TrackBar speedTrackBar;
        private TrackBar fuelTrackBar;
        private Label infoLabel;
        private Label fuelLabel;
        private Label errorLabel;

        private double crankRadius = 50;
        private double rodLength = 160;
        private double crankAngle = 0;
        private PointF crankCenter = new PointF(250, 320);
        private int fuelPercent = 50;

        private class Particle
        {
            public PointF Pos;
            public PointF Vel;
            public float Life;
            public Color Color;
        }
        private readonly System.Collections.Generic.List<Particle> fuelParticles = new();
        private readonly System.Collections.Generic.List<Particle> exhaustParticles = new();
        private Random rng = new Random();

        public DvsForm()
        {
            InitializeComponent();

            this.Text = "ДВС (кривошипно-шатунный механизм)";
            this.ClientSize = new Size(520, 620);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            speedTrackBar = new TrackBar
            {
                Minimum = 1,
                Maximum = 20,
                Value = 5,
                Location = new Point(10, 420),
                Size = new Size(200, 45)
            };

            fuelLabel = new Label
            {
                Location = new Point(10, 470),
                Size = new Size(200, 20),
                Text = "Бензин: 50%"
            };
            fuelTrackBar = new TrackBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 50,
                Location = new Point(10, 490),
                Size = new Size(200, 45),
                TickFrequency = 10
            };
            fuelTrackBar.ValueChanged += (s, e) =>
            {
                fuelPercent = fuelTrackBar.Value;
                fuelLabel.Text = $"Бензин: {fuelPercent}%";
            };

            infoLabel = new Label
            {
                Location = new Point(220, 415),
                Size = new Size(280, 90),
                Font = new Font("Consolas", 9f)
            };
            errorLabel = new Label
            {
                Location = new Point(220, 515),
                Size = new Size(280, 60),
                Font = new Font("Consolas", 10f, FontStyle.Bold),
                ForeColor = Color.Red
            };

            this.Controls.Add(speedTrackBar);
            this.Controls.Add(fuelLabel);
            this.Controls.Add(fuelTrackBar);
            this.Controls.Add(infoLabel);
            this.Controls.Add(errorLabel);

            animationTimer = new System.Windows.Forms.Timer { Interval = 16 };
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private double CurrentAngularVelocity()
        {
            double baseV = speedTrackBar.Value * 0.01;
            double fuelFactor;
            if (fuelPercent < 15) fuelFactor = Math.Max(0.05, fuelPercent / 15.0 * 0.4);
            else if (fuelPercent > 90) fuelFactor = Math.Max(0.1, 1.0 - (fuelPercent - 90) / 10.0 * 0.6);
            else fuelFactor = 1.0;
            return baseV * fuelFactor;
        }

        private void UpdateFuelError()
        {
            if (fuelPercent < 15) errorLabel.Text = "ОШИБКА: подача бензина слишком мала!";
            else if (fuelPercent > 90) errorLabel.Text = "ОШИБКА: подача бензина слишком велика!";
            else errorLabel.Text = "";
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            UpdateFuelError();
            crankAngle += CurrentAngularVelocity();
            if (crankAngle >= 4 * Math.PI) crankAngle -= 4 * Math.PI;

            double degree = (crankAngle * 180 / Math.PI) % 720;
            float chamberTop = crankCenter.Y - 230;

            if (degree < 180 && fuelPercent >= 15)
            {
                int n = Math.Max(1, fuelPercent / 25);
                for (int i = 0; i < n; i++)
                {
                    if (rng.NextDouble() < 0.5)
                        fuelParticles.Add(new Particle
                        {
                            Pos = new PointF(crankCenter.X + (float)(rng.NextDouble() - 0.5) * 4, chamberTop + 5),
                            Vel = new PointF((float)((rng.NextDouble() - 0.5) * 1.5), (float)(1.5 + rng.NextDouble() * 1.5)),
                            Life = 1f,
                            Color = Color.FromArgb(180, 100, 220, 255)
                        });
                }
            }

            if (degree >= 540 && rng.NextDouble() < 0.7)
            {
                exhaustParticles.Add(new Particle
                {
                    Pos = new PointF(crankCenter.X + (float)(rng.NextDouble() - 0.5) * 8, chamberTop + 5),
                    Vel = new PointF((float)((rng.NextDouble() - 0.5) * 2.0), (float)(-2.0 - rng.NextDouble() * 2.0)),
                    Life = 1f,
                    Color = Color.FromArgb(160, 120, 120, 120)
                });
            }

            for (int i = fuelParticles.Count - 1; i >= 0; i--)
            {
                var p = fuelParticles[i];
                p.Pos = new PointF(p.Pos.X + p.Vel.X, p.Pos.Y + p.Vel.Y);
                p.Vel = new PointF(p.Vel.X, p.Vel.Y + 0.15f);
                p.Life -= 0.04f;
                if (p.Life <= 0) fuelParticles.RemoveAt(i);
            }
            for (int i = exhaustParticles.Count - 1; i >= 0; i--)
            {
                var p = exhaustParticles[i];
                p.Pos = new PointF(p.Pos.X + p.Vel.X, p.Pos.Y + p.Vel.Y);
                p.Vel = new PointF(p.Vel.X, p.Vel.Y * 0.97f);
                p.Life -= 0.02f;
                if (p.Life <= 0) exhaustParticles.RemoveAt(i);
            }

            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float crankPinX = crankCenter.X + (float)(crankRadius * Math.Sin(crankAngle));
            float crankPinY = crankCenter.Y - (float)(crankRadius * Math.Cos(crankAngle));

            double sinPhi = Math.Sin(crankAngle);
            double cosPhi = Math.Cos(crankAngle);
            double pistonOffset = crankRadius * cosPhi + Math.Sqrt(rodLength * rodLength - crankRadius * crankRadius * sinPhi * sinPhi);
            float pistonY = crankCenter.Y - (float)pistonOffset;
            float pistonX = crankCenter.X;

            double degree = (crankAngle * 180 / Math.PI) % 720;
            string stroke = degree < 180 ? "1. Впуск" : degree < 360 ? "2. Сжатие" : degree < 540 ? "3. Рабочий ход" : "4. Выпуск";

            g.DrawEllipse(Pens.LightGray, crankCenter.X - (float)crankRadius, crankCenter.Y - (float)crankRadius, (float)crankRadius * 2, (float)crankRadius * 2);

            float cylinderWidth = 70;
            g.DrawLine(Pens.Black, crankCenter.X - cylinderWidth / 2, crankCenter.Y - 230, crankCenter.X - cylinderWidth / 2, crankCenter.Y - 90);
            g.DrawLine(Pens.Black, crankCenter.X + cylinderWidth / 2, crankCenter.Y - 230, crankCenter.X + cylinderWidth / 2, crankCenter.Y - 90);

            float injectorX = crankCenter.X - cylinderWidth / 2 - 25;
            float injectorY = crankCenter.Y - 230;
            using (var injPen = new Pen(Color.SteelBlue, 3))
            {
                g.DrawLine(injPen, injectorX, injectorY - 30, injectorX, injectorY);
                g.DrawLine(injPen, injectorX, injectorY, crankCenter.X - cylinderWidth / 2 + 5, injectorY);
            }
            g.FillRectangle(Brushes.SteelBlue, injectorX - 6, injectorY - 40, 12, 12);

            float exhaustX = crankCenter.X + cylinderWidth / 2;
            float exhaustY = crankCenter.Y - 230;
            using (var exPen = new Pen(Color.DimGray, 4))
            {
                g.DrawLine(exPen, exhaustX, exhaustY, exhaustX + 30, exhaustY);
                g.DrawLine(exPen, exhaustX + 30, exhaustY, exhaustX + 30, exhaustY - 40);
            }

            Color chamberColor;
            if (degree < 180)
            {
                double t = degree / 180.0;
                chamberColor = Color.FromArgb((int)(80 + 40 * t), 150, (int)(200 + 55 * t));
            }
            else if (degree < 360)
            {
                double t = (degree - 180) / 180.0;
                double boost = Math.Min(1.0, fuelPercent / 70.0);
                chamberColor = Color.FromArgb((int)(200 + 30 * boost), (int)(150 + 80 * t * boost), (int)(200 * (1 - t)));
            }
            else if (degree < 540)
            {
                double t = (degree - 360) / 180.0;
                double boost = Math.Min(1.0, fuelPercent / 60.0);
                chamberColor = Color.FromArgb(220, 255, (int)(230 * (1 - t) * boost), 0);
            }
            else
            {
                double t = (degree - 540) / 180.0;
                int gray = (int)(100 + 60 * t);
                chamberColor = Color.FromArgb(120, gray, gray, gray);
            }

            float chamberTop = crankCenter.Y - 230;
            float chamberHeight = (pistonY - 25) - chamberTop;
            using (var brush = new SolidBrush(chamberColor))
                g.FillRectangle(brush, crankCenter.X - cylinderWidth / 2 + 1, chamberTop, cylinderWidth - 2, chamberHeight);

            if (degree >= 360 && degree < 400)
            {
                float progress = (float)((degree - 360) / 40.0);
                float intensity = Math.Min(1.0f, fuelPercent / 70f) * (1f - progress);
                if (intensity > 0.01f)
                {
                    float cx = crankCenter.X, cy = chamberTop + chamberHeight * 0.5f, radius = 40f + 60f * progress;
                    using (var pen = new Pen(Color.FromArgb((int)(255 * intensity), 255, 200, 0), 3))
                        for (int i = 0; i < 12; i++)
                        {
                            double ang = i * Math.PI / 6 + progress * 2;
                            g.DrawLine(pen,
                                cx + (float)(Math.Cos(ang) * radius * 0.3), cy + (float)(Math.Sin(ang) * radius * 0.3),
                                cx + (float)(Math.Cos(ang) * radius), cy + (float)(Math.Sin(ang) * radius));
                        }
                    using (var cb = new SolidBrush(Color.FromArgb((int)(220 * intensity), 255, 255, 180)))
                    {
                        float coreR = 25f * (1f - progress) + 10f;
                        g.FillEllipse(cb, cx - coreR, cy - coreR, coreR * 2, coreR * 2);
                    }
                }
            }

            foreach (var p in fuelParticles)
            {
                int a = (int)(200 * p.Life);
                using var b = new SolidBrush(Color.FromArgb(a, p.Color));
                g.FillEllipse(b, p.Pos.X - 2, p.Pos.Y - 2, 4, 4);
            }
            foreach (var p in exhaustParticles)
            {
                int a = (int)(160 * p.Life);
                using var b = new SolidBrush(Color.FromArgb(a, p.Color));
                g.FillEllipse(b, p.Pos.X - 4, p.Pos.Y - 4, 8, 8);
            }

            if (degree >= 355 && degree < 365)
            {
                using var sparkPen = new Pen(Color.OrangeRed, 2);
                g.DrawLine(sparkPen, crankCenter.X, chamberTop, crankCenter.X - 10, chamberTop + 20);
                g.DrawLine(sparkPen, crankCenter.X, chamberTop, crankCenter.X + 10, chamberTop + 25);
            }

            using (var rodPen = new Pen(Color.DarkBlue, 4))
                g.DrawLine(rodPen, crankPinX, crankPinY, pistonX, pistonY);
            using (var crankPen = new Pen(Color.DarkRed, 5))
                g.DrawLine(crankPen, crankCenter.X, crankCenter.Y, crankPinX, crankPinY);

            float pw = 64, ph = 40;
            g.FillRectangle(Brushes.DimGray, pistonX - pw / 2, pistonY - ph / 2, pw, ph);
            g.DrawRectangle(Pens.Black, pistonX - pw / 2, pistonY - ph / 2, pw, ph);

            g.FillEllipse(Brushes.Black, crankCenter.X - 4, crankCenter.Y - 4, 8, 8);
            g.FillEllipse(Brushes.Yellow, crankPinX - 4, crankPinY - 4, 8, 8);
            g.FillEllipse(Brushes.Yellow, pistonX - 4, pistonY - 4, 8, 8);

            infoLabel.Text = $"Угол вала: {(int)degree}°\n" +
                             $"Высота поршня: {pistonOffset:F1} px\n" +
                             $"Топливо: {fuelPercent}%\n" +
                             $"Такт: {stroke}";
        }
    }
}