namespace DesktopServer
{
    partial class ServerForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pbDesktop = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbDesktop).BeginInit();
            SuspendLayout();
            // 
            // pbDesktop
            // 
            pbDesktop.Dock = DockStyle.Fill;
            pbDesktop.Location = new Point(0, 0);
            pbDesktop.Name = "pbDesktop";
            pbDesktop.Size = new Size(800, 450);
            pbDesktop.SizeMode = PictureBoxSizeMode.StretchImage;
            pbDesktop.TabIndex = 0;
            pbDesktop.TabStop = false;
            // 
            // ServerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pbDesktop);
            Name = "ServerForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pbDesktop).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbDesktop;
    }
}
