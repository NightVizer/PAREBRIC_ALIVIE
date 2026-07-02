namespace PAREBRIK_ALIVIE
{
    partial class FormQuestsList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormQuestsList));
            labelQuestText = new Label();
            labelContinue = new Label();
            labelBack = new Label();
            labelReward = new Label();
            pictureBoxReward = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxReward).BeginInit();
            SuspendLayout();
            // 
            // labelQuestText
            // 
            labelQuestText.AutoSize = true;
            labelQuestText.BackColor = Color.Transparent;
            labelQuestText.Font = new Font("Alagard-12px-unicode", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelQuestText.Location = new Point(43, 49);
            labelQuestText.Name = "labelQuestText";
            labelQuestText.Size = new Size(62, 26);
            labelQuestText.TabIndex = 0;
            labelQuestText.Text = "label1";
            // 
            // labelContinue
            // 
            labelContinue.AutoSize = true;
            labelContinue.BackColor = Color.Transparent;
            labelContinue.Font = new Font("Alagard-12px-unicode", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelContinue.Location = new Point(504, 318);
            labelContinue.Name = "labelContinue";
            labelContinue.Size = new Size(97, 26);
            labelContinue.TabIndex = 1;
            labelContinue.Text = "[дальше]";
            labelContinue.Visible = false;
            labelContinue.Click += labelContinue_Click;
            // 
            // labelBack
            // 
            labelBack.AutoSize = true;
            labelBack.BackColor = Color.Transparent;
            labelBack.Font = new Font("Alagard-12px-unicode", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelBack.Location = new Point(54, 318);
            labelBack.Name = "labelBack";
            labelBack.Size = new Size(81, 26);
            labelBack.TabIndex = 2;
            labelBack.Text = "[назад]";
            labelBack.Visible = false;
            labelBack.Click += labelBack_Click;
            // 
            // labelReward
            // 
            labelReward.AutoSize = true;
            labelReward.BackColor = Color.Transparent;
            labelReward.Font = new Font("Alagard-12px-unicode", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelReward.Location = new Point(222, 329);
            labelReward.Name = "labelReward";
            labelReward.RightToLeft = RightToLeft.No;
            labelReward.Size = new Size(123, 33);
            labelReward.TabIndex = 14;
            labelReward.Text = "Награда: ";
            // 
            // pictureBoxReward
            // 
            pictureBoxReward.BackColor = Color.Transparent;
            pictureBoxReward.BackgroundImage = (Image)resources.GetObject("pictureBoxReward.BackgroundImage");
            pictureBoxReward.Location = new Point(379, 330);
            pictureBoxReward.Name = "pictureBoxReward";
            pictureBoxReward.Size = new Size(32, 32);
            pictureBoxReward.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxReward.TabIndex = 13;
            pictureBoxReward.TabStop = false;
            // 
            // FormQuestsList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(640, 384);
            Controls.Add(labelReward);
            Controls.Add(pictureBoxReward);
            Controls.Add(labelBack);
            Controls.Add(labelContinue);
            Controls.Add(labelQuestText);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormQuestsList";
            Text = "FormQuestsList";
            Load += FormQuestsList_Load;
            VisibleChanged += FormQuestsList_VisibleChanged;
            KeyDown += FormQuestsList_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pictureBoxReward).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelQuestText;
        private Label labelContinue;
        private Label labelBack;
        private Label labelReward;
        private PictureBox pictureBoxReward;
    }
}