using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace Phys_project1
{
    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            // Включаем двойную буферизацию и оптимизированную перерисовку
            this.SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            this.UpdateStyles();
        }
    }
    public partial class ElectricMotorForm : Form
    {
        private System.Windows.Forms.Timer animationTimer;
        private CheckBox motorEnableCheck;
        private CheckBox pwmEnableCheck;
        private TrackBar motorSpeedTrackBar;
        private Label motorSpeedLabel;
        private Button pulseButton;
        private Panel motorCanvas;

        // Параметры импульса
        private const int PulseDurationMs = 700;   // сколько длится «форсаж»
        private const int PulseRampMs = 200;       // плавный спад после импульса
        private int pulseRemainingMs = 0;

        private double motorAngle = 0;
        private double motorBaseSpeed = 0.10;

        public ElectricMotorForm()
        {
            InitializeComponent();

            this.Text = "Электродвигатель (ШИМ-регулирование)";
            this.ClientSize = new Size(500, 640);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            motorEnableCheck = new CheckBox
            {
                Text = "Питание двигателя",
                Location = new Point(15, 15),
                Size = new Size(220, 24),
                Checked = true
            };
            pwmEnableCheck = new CheckBox
            {
                Text = "ШИМ-регулирование включено",
                Location = new Point(15, 45),
                Size = new Size(280, 24),
                Checked = true
            };
            motorSpeedLabel = new Label
            {
                Location = new Point(15, 80),
                Size = new Size(280, 20),
                Text = "Скорость (скважность): 50%"
            };
            motorSpeedTrackBar = new TrackBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 50,
                Location = new Point(15, 100),
                Size = new Size(280, 45),
                TickFrequency = 10
            };
            motorSpeedTrackBar.ValueChanged += (s, e) =>
            {
                motorSpeedLabel.Text = $"Скорость (скважность): {motorSpeedTrackBar.Value}%";
                motorCanvas.Invalidate();
            };

            // Кнопка «Импульс» — кратковременная раскрутка до 100% ШИМ
            pulseButton = new Button
            {
                Text = "⚡ Импульс (100% ШИМ)",
                Location = new Point(310, 100),
                Size = new Size(170, 45),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 200, 50),
                FlatStyle = FlatStyle.Flat
            };
            pulseButton.Click += (s, e) =>
            {
                if (!motorEnableCheck.Checked) return;
                pulseRemainingMs = PulseDurationMs;
                motorCanvas.Invalidate();
            };

            motorCanvas = new BufferedPanel
            {
                Location = new Point(10, 170),
                Size = new Size(480, 450),
                BackColor = Color.White
            };
            motorCanvas.Paint += MotorCanvas_Paint;

            this.Controls.Add(motorEnableCheck);
            this.Controls.Add(pwmEnableCheck);
            this.Controls.Add(motorSpeedLabel);
            this.Controls.Add(motorSpeedTrackBar);
            this.Controls.Add(pulseButton);
            this.Controls.Add(motorCanvas);

            animationTimer = new System.Windows.Forms.Timer { Interval = 16 };
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            // Уменьшаем остаток импульса
            if (pulseRemainingMs > 0)
                pulseRemainingMs -= animationTimer.Interval;
            if (pulseRemainingMs < 0) pulseRemainingMs = 0;

            motorAngle += CurrentMotorSpeed();
            if (motorAngle >= 2 * Math.PI) motorAngle -= 2 * Math.PI;

            motorCanvas.Invalidate();
        }

        // Фактическая скважность с учётом импульса (0..1)
        private double EffectiveDuty()
        {
            double baseDuty = motorSpeedTrackBar.Value / 100.0;

            if (pulseRemainingMs <= 0)
                return baseDuty;

            // Пока импульс активен — 100%, затем плавный спад за PulseRampMs
            if (pulseRemainingMs > PulseRampMs)
                return 1.0;

            double t = pulseRemainingMs / (double)PulseRampMs; // 1 → 0
            return baseDuty + (1.0 - baseDuty) * t;
        }

        private double CurrentMotorSpeed()
        {
            if (!motorEnableCheck.Checked) return 0.0;

            double duty = EffectiveDuty();
            double speed = motorBaseSpeed * duty;

            if (pwmEnableCheck.Checked)
            {
                // Небольшая пульсация от ШИМ (визуальная «рябь»)
                double ripple = 0.05 * (1.0 - duty);
                speed *= (1.0 + ripple * Math.Sin(motorAngle * 6));
            }
            return speed;
        }

        private void MotorCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float cx = motorCanvas.Width / 2f;
            float cy = 150;
            float R = 90;

            // Статор
            using (var statorPen = new Pen(Color.DarkSlateGray, 6))
                g.DrawEllipse(statorPen, cx - R - 10, cy - R - 10, (R + 10) * 2, (R + 10) * 2);

            for (int i = 0; i < 4; i++)
            {
                double a = i * Math.PI / 2 + Math.PI / 4;
                float wx = cx + (float)(Math.Cos(a) * (R + 4));
                float wy = cy + (float)(Math.Sin(a) * (R + 4));
                using var wb = new SolidBrush(Color.Orange);
                g.FillEllipse(wb, wx - 12, wy - 12, 24, 24);
            }

            // Ротор
            float rotR = R * 0.7f;
            using (var rb = new SolidBrush(Color.LightSteelBlue))
                g.FillEllipse(rb, cx - rotR, cy - rotR, rotR * 2, rotR * 2);
            using (var rp = new Pen(Color.SteelBlue, 2))
                g.DrawEllipse(rp, cx - rotR, cy - rotR, rotR * 2, rotR * 2);

            for (int i = 0; i < 4; i++)
            {
                double a = motorAngle + i * Math.PI / 2;
                float mx = cx + (float)(Math.Cos(a) * rotR * 0.6);
                float my = cy + (float)(Math.Sin(a) * rotR * 0.6);
                using var mb = new SolidBrush(Color.Crimson);
                g.FillRectangle(mb, mx - 6, my - 6, 12, 12);
            }

            using (var sp = new Pen(Color.Black, 4))
                g.DrawLine(sp, cx - 8, cy - 8, cx + 8, cy + 8);

            // Стрелка вращения — цвет и толщина зависят от импульса
            float arrowR = rotR + 25;
            Color arrowColor = !motorEnableCheck.Checked ? Color.Gray
                             : pulseRemainingMs > 0 ? Color.OrangeRed
                             : Color.Green;
            using (var ap = new Pen(arrowColor, pulseRemainingMs > 0 ? 5 : 3))
                g.DrawArc(ap, cx - arrowR, cy - arrowR, arrowR * 2, arrowR * 2, 200, 140);

            // Статус
            double eff = EffectiveDuty();
            string status;
            if (!motorEnableCheck.Checked) status = "Питание ОТКЛЮЧЕНО";
            else if (pulseRemainingMs > 0) status = $"ИМПУЛЬС! скважность {eff * 100:F0}%";
            else if (pwmEnableCheck.Checked) status = $"ШИМ: {motorSpeedTrackBar.Value}%";
            else status = "Прямое питание";

            using (var f = new Font("Consolas", 11f, FontStyle.Bold))
                g.DrawString(status, f,
                    pulseRemainingMs > 0 ? Brushes.OrangeRed : (motorEnableCheck.Checked ? Brushes.Green : Brushes.Gray),
                    10, 300);

            // Осциллограмма ШИМ
            DrawPwmWaveform(g, 10, 335, 460, 100);
        }

        private void DrawPwmWaveform(Graphics g, float x, float y, float w, float h)
        {
            using (var frame = new Pen(Color.Gray, 1))
                g.DrawRectangle(frame, x, y, w, h);
            using (var bg = new SolidBrush(Color.Black))
                g.FillRectangle(bg, x + 1, y + 1, w - 2, h - 2);

            if (!motorEnableCheck.Checked)
            {
                using var off = new Pen(Color.DarkGray, 2);
                g.DrawLine(off, x + 5, y + h / 2, x + w - 5, y + h / 2);
                using var fl = new Font("Consolas", 9f);
                g.DrawString("НЕТ ПИТАНИЯ", fl, Brushes.Gray, x + 10, y + 5);
                return;
            }

            double duty = EffectiveDuty();
            double pixelsPerPeriod = w / 3.0;
            double highPixels = pixelsPerPeriod * duty;

            bool pulsing = pulseRemainingMs > 0;
            Color waveColor = pulsing ? Color.OrangeRed : Color.LimeGreen;

            using var wave = new Pen(waveColor, 2);
            for (int p = 0; p < 3; p++)
            {
                float px = x + (float)(p * pixelsPerPeriod);
                float yLow = y + h - 15;
                float yHigh = y + 20;

                if (!pwmEnableCheck.Checked)
                {
                    // Прямое питание — ровная линия высокого уровня
                    g.DrawLine(wave, px, yHigh, px + (float)pixelsPerPeriod, yHigh);
                }
                else
                {
                    g.DrawLine(wave, px, yLow, px, yHigh);
                    g.DrawLine(wave, px, yHigh, px + (float)highPixels, yHigh);
                    g.DrawLine(wave, px + (float)highPixels, yHigh, px + (float)highPixels, yLow);
                    g.DrawLine(wave, px + (float)highPixels, yLow, px + (float)pixelsPerPeriod, yLow);
                }
            }

            using var info = new Font("Consolas", 9f, FontStyle.Bold);
            string label = pulsing
                ? $"ИМПУЛЬС: скважность {duty * 100:F0}%"
                : $"Скважность {motorSpeedTrackBar.Value}%";
            g.DrawString(label, info,
                pulsing ? Brushes.OrangeRed : Brushes.LightGreen,
                x + 5, y + h - 22);
        }
    }
}