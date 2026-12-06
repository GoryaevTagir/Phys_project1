namespace Phys_project1
{
    partial class ElectricMotorForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(500, 640);
            this.Name = "ElectricMotorForm";
            this.Text = "Электродвигатель";
            this.ResumeLayout(false);
        }
    }
}