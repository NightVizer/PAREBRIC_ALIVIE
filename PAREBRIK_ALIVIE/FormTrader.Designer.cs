namespace PAREBRIK_ALIVIE
{
    partial class FormTrader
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTrader));
            labelExit = new Label();
            labelPhrase = new Label();
            SuspendLayout();
            // 
            // labelExit
            // 
            labelExit.AutoSize = true;
            labelExit.BackColor = Color.Transparent;
            labelExit.Font = new Font("Alagard-12px-unicode", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelExit.ForeColor = Color.Moccasin;
            labelExit.Location = new Point(555, 9);
            labelExit.Name = "labelExit";
            labelExit.Size = new Size(73, 22);
            labelExit.TabIndex = 13;
            labelExit.Text = "[выход]";
            // 
            // labelPhrase
            // 
            labelPhrase.AutoSize = true;
            labelPhrase.BackColor = Color.Transparent;
            labelPhrase.Font = new Font("Alagard-12px-unicode", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelPhrase.Location = new Point(28, 147);
            labelPhrase.Name = "labelPhrase";
            labelPhrase.Size = new Size(51, 22);
            labelPhrase.TabIndex = 14;
            labelPhrase.Text = "label1";
            // 
            // FormTrader
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(640, 384);
            Controls.Add(labelPhrase);
            Controls.Add(labelExit);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormTrader";
            Text = "FormTrader";
            VisibleChanged += FormTrader_VisibleChanged;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelExit;
        private Label labelPhrase;
    }
}