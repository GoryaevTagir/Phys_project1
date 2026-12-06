namespace Phys_project1
{
    partial class RocketForm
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
            this.ClientSize = new Size(760, 560);
            this.Name = "RocketForm";
            this.Text = "Ракетный двигатель";
            this.ResumeLayout(false);
        }
    }
}