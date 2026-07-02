namespace PAREBRIK_ALIVIE
{
    partial class FormQuest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormQuest));
            labelTextOfQuest = new Label();
            labelCancel = new Label();
            labelAccept = new Label();
            labelReward = new Label();
            pictureBoxReward = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxReward).BeginInit();
            SuspendLayout();
            // 
            // labelTextOfQuest
            // 
            labelTextOfQuest.AutoSize = true;
            labelTextOfQuest.BackColor = Color.Transparent;
            labelTextOfQuest.Font = new Font("Alagard-12px-unicode", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelTextOfQuest.Location = new Point(23, 277);
            labelTextOfQuest.Name = "labelTextOfQuest";
            labelTextOfQuest.Size = new Size(51, 22);
            labelTextOfQuest.TabIndex = 0;
            labelTextOfQuest.Text = "label1";
            // 
            // labelCancel
            // 
            labelCancel.AutoSize = true;
            labelCancel.BackColor = Color.Transparent;
            labelCancel.Font = new Font("Alagard-12px-unicode", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelCancel.Location = new Point(25, 339);
            labelCancel.Name = "labelCancel";
            labelCancel.Size = new Size(120, 22);
            labelCancel.TabIndex = 1;
            labelCancel.Text = "[отказаться]";
            labelCancel.Click += labelCancel_Click;
            // 
            // labelAccept
            // 
            labelAccept.AutoSize = true;
            labelAccept.BackColor = Color.Transparent;
            labelAccept.Font = new Font("Alagard-12px-unicode", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelAccept.Location = new Point(521, 338);
            labelAccept.Name = "labelAccept";
            labelAccept.Size = new Size(96, 22);
            labelAccept.TabIndex = 2;
            labelAccept.Text = "[принять]";
            labelAccept.Click += labelAccept_Click;
            // 
            // labelReward
            // 
            labelReward.AutoSize = true;
            labelReward.BackColor = Color.Transparent;
            labelReward.Font = new Font("Alagard-12px-unicode", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelReward.Location = new Point(220, 337);
            labelReward.Name = "labelReward";
            labelReward.RightToLeft = RightToLeft.No;
            labelReward.Size = new Size(123, 33);
            labelReward.TabIndex = 12;
            labelReward.Text = "Награда: ";
            // 
            // pictureBoxReward
            // 
            pictureBoxReward.BackColor = Color.Transparent;
            pictureBoxReward.BackgroundImage = (Image)resources.GetObject("pictureBoxReward.BackgroundImage");
            pictureBoxReward.Location = new Point(382, 338);
            pictureBoxReward.Name = "pictureBoxReward";
            pictureBoxReward.Size = new Size(32, 32);
            pictureBoxReward.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxReward.TabIndex = 11;
            pictureBoxReward.TabStop = false;
            // 
            // FormQuest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(640, 384);
            Controls.Add(labelReward);
            Controls.Add(pictureBoxReward);
            Controls.Add(labelAccept);
            Controls.Add(labelCancel);
            Controls.Add(labelTextOfQuest);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormQuest";
            Text = "FormQuest";
            Load += FormQuest_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxReward).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTextOfQuest;
        private Label labelCancel;
        private Label labelAccept;
        private Label labelReward;
        private PictureBox pictureBoxReward;
    }
}