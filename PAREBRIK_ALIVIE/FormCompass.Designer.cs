namespace PAREBRIK_ALIVIE
{
    partial class FormCompass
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCompass));
            labelDirection = new Label();
            SuspendLayout();
            // 
            // labelDirection
            // 
            labelDirection.AutoSize = true;
            labelDirection.BackColor = Color.Transparent;
            labelDirection.Font = new Font("Alagard-12px-unicode", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelDirection.Location = new Point(49, 55);
            labelDirection.Name = "labelDirection";
            labelDirection.Size = new Size(51, 22);
            labelDirection.TabIndex = 0;
            labelDirection.Text = "label1";
            // 
            // FormCompass
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(640, 384);
            Controls.Add(labelDirection);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormCompass";
            Text = "FormCompass";
            Load += FormCompass_Load;
            KeyDown += FormCompass_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDirection;
    }
}