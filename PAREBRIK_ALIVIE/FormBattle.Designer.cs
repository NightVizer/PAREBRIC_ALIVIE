namespace PAREBRIK_ALIVIE
{
    partial class FormBattle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBattle));
            pictureBoxEnemy = new PictureBox();
            buttonAttack = new Button();
            buttonProtection = new Button();
            buttonAction = new Button();
            labelAction1 = new Label();
            labelAction2 = new Label();
            labelAction3 = new Label();
            labelAction4 = new Label();
            labelAction5 = new Label();
            labelAttack5 = new Label();
            labelAttack4 = new Label();
            labelAttack3 = new Label();
            labelAttack2 = new Label();
            labelAttack1 = new Label();
            labelProtection5 = new Label();
            labelProtection4 = new Label();
            labelProtection3 = new Label();
            labelProtection2 = new Label();
            labelProtection1 = new Label();
            labelBack = new Label();
            panelActivity = new Panel();
            panel1 = new Panel();
            labelText = new Label();
            labelHealth = new Label();
            pictureBoxHealth = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxEnemy).BeginInit();
            panelActivity.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHealth).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxEnemy
            // 
            pictureBoxEnemy.BackColor = Color.Transparent;
            pictureBoxEnemy.Location = new Point(534, 388);
            pictureBoxEnemy.Name = "pictureBoxEnemy";
            pictureBoxEnemy.Size = new Size(128, 128);
            pictureBoxEnemy.TabIndex = 1;
            pictureBoxEnemy.TabStop = false;
            // 
            // buttonAttack
            // 
            buttonAttack.BackColor = Color.Transparent;
            buttonAttack.BackgroundImage = (Image)resources.GetObject("buttonAttack.BackgroundImage");
            buttonAttack.BackgroundImageLayout = ImageLayout.Stretch;
            buttonAttack.FlatAppearance.BorderSize = 0;
            buttonAttack.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonAttack.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonAttack.FlatStyle = FlatStyle.Flat;
            buttonAttack.Font = new Font("Alagard-12px-unicode", 12F);
            buttonAttack.ForeColor = Color.IndianRed;
            buttonAttack.Location = new Point(16, 696);
            buttonAttack.Name = "buttonAttack";
            buttonAttack.Size = new Size(120, 128);
            buttonAttack.TabIndex = 16;
            buttonAttack.TabStop = false;
            buttonAttack.UseVisualStyleBackColor = false;
            // 
            // buttonProtection
            // 
            buttonProtection.BackColor = Color.Transparent;
            buttonProtection.BackgroundImage = (Image)resources.GetObject("buttonProtection.BackgroundImage");
            buttonProtection.BackgroundImageLayout = ImageLayout.Stretch;
            buttonProtection.FlatAppearance.BorderSize = 0;
            buttonProtection.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonProtection.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonProtection.FlatStyle = FlatStyle.Flat;
            buttonProtection.Font = new Font("Alagard-12px-unicode", 12F);
            buttonProtection.ForeColor = Color.IndianRed;
            buttonProtection.Location = new Point(160, 696);
            buttonProtection.Name = "buttonProtection";
            buttonProtection.Size = new Size(120, 128);
            buttonProtection.TabIndex = 17;
            buttonProtection.TabStop = false;
            buttonProtection.UseVisualStyleBackColor = false;
            // 
            // buttonAction
            // 
            buttonAction.BackColor = Color.Transparent;
            buttonAction.BackgroundImage = (Image)resources.GetObject("buttonAction.BackgroundImage");
            buttonAction.BackgroundImageLayout = ImageLayout.Stretch;
            buttonAction.FlatAppearance.BorderSize = 0;
            buttonAction.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonAction.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonAction.FlatStyle = FlatStyle.Flat;
            buttonAction.Font = new Font("Alagard-12px-unicode", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonAction.ForeColor = Color.IndianRed;
            buttonAction.Location = new Point(304, 696);
            buttonAction.Name = "buttonAction";
            buttonAction.Size = new Size(120, 128);
            buttonAction.TabIndex = 18;
            buttonAction.TabStop = false;
            buttonAction.UseVisualStyleBackColor = false;
            // 
            // labelAction1
            // 
            labelAction1.AutoSize = true;
            labelAction1.BackColor = Color.Transparent;
            labelAction1.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelAction1.ForeColor = Color.Firebrick;
            labelAction1.Location = new Point(22, 32);
            labelAction1.Name = "labelAction1";
            labelAction1.RightToLeft = RightToLeft.No;
            labelAction1.Size = new Size(223, 23);
            labelAction1.TabIndex = 21;
            labelAction1.Text = "Подготовиться к удару";
            labelAction1.Visible = false;
            labelAction1.Click += labelAction1_Click;
            // 
            // labelAction2
            // 
            labelAction2.AutoSize = true;
            labelAction2.BackColor = Color.Transparent;
            labelAction2.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelAction2.ForeColor = Color.Gold;
            labelAction2.Location = new Point(22, 71);
            labelAction2.Name = "labelAction2";
            labelAction2.RightToLeft = RightToLeft.No;
            labelAction2.Size = new Size(238, 23);
            labelAction2.TabIndex = 22;
            labelAction2.Text = "Проанализировать врага";
            labelAction2.Visible = false;
            labelAction2.Click += labelAction2_Click;
            // 
            // labelAction3
            // 
            labelAction3.AutoSize = true;
            labelAction3.BackColor = Color.Transparent;
            labelAction3.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelAction3.ForeColor = Color.OliveDrab;
            labelAction3.Location = new Point(22, 116);
            labelAction3.Name = "labelAction3";
            labelAction3.RightToLeft = RightToLeft.No;
            labelAction3.Size = new Size(226, 23);
            labelAction3.TabIndex = 23;
            labelAction3.Text = "Использовать предмет";
            labelAction3.Visible = false;
            labelAction3.Click += labelAction3_Click;
            // 
            // labelAction4
            // 
            labelAction4.AutoSize = true;
            labelAction4.BackColor = Color.Transparent;
            labelAction4.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelAction4.ForeColor = Color.Gray;
            labelAction4.Location = new Point(22, 156);
            labelAction4.Name = "labelAction4";
            labelAction4.RightToLeft = RightToLeft.No;
            labelAction4.Size = new Size(92, 23);
            labelAction4.TabIndex = 24;
            labelAction4.Text = "Сбежать";
            labelAction4.Visible = false;
            labelAction4.Click += labelAction4_Click;
            // 
            // labelAction5
            // 
            labelAction5.AutoSize = true;
            labelAction5.BackColor = Color.Transparent;
            labelAction5.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelAction5.Location = new Point(24, 192);
            labelAction5.Name = "labelAction5";
            labelAction5.RightToLeft = RightToLeft.No;
            labelAction5.Size = new Size(0, 23);
            labelAction5.TabIndex = 25;
            labelAction5.Visible = false;
            // 
            // labelAttack5
            // 
            labelAttack5.AutoSize = true;
            labelAttack5.BackColor = Color.Transparent;
            labelAttack5.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelAttack5.Location = new Point(24, 192);
            labelAttack5.Name = "labelAttack5";
            labelAttack5.RightToLeft = RightToLeft.No;
            labelAttack5.Size = new Size(0, 23);
            labelAttack5.TabIndex = 30;
            labelAttack5.Visible = false;
            // 
            // labelAttack4
            // 
            labelAttack4.AutoSize = true;
            labelAttack4.BackColor = Color.Transparent;
            labelAttack4.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelAttack4.Location = new Point(22, 156);
            labelAttack4.Name = "labelAttack4";
            labelAttack4.RightToLeft = RightToLeft.No;
            labelAttack4.Size = new Size(0, 23);
            labelAttack4.TabIndex = 29;
            labelAttack4.Visible = false;
            // 
            // labelAttack3
            // 
            labelAttack3.AutoSize = true;
            labelAttack3.BackColor = Color.Transparent;
            labelAttack3.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelAttack3.ForeColor = Color.Firebrick;
            labelAttack3.Location = new Point(22, 116);
            labelAttack3.Name = "labelAttack3";
            labelAttack3.RightToLeft = RightToLeft.No;
            labelAttack3.Size = new Size(346, 23);
            labelAttack3.TabIndex = 28;
            labelAttack3.Text = "Особый удар (требуется подготовка)";
            labelAttack3.Visible = false;
            labelAttack3.Click += labelAttack3_Click;
            // 
            // labelAttack2
            // 
            labelAttack2.AutoSize = true;
            labelAttack2.BackColor = Color.Transparent;
            labelAttack2.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelAttack2.ForeColor = Color.Firebrick;
            labelAttack2.Location = new Point(22, 71);
            labelAttack2.Name = "labelAttack2";
            labelAttack2.RightToLeft = RightToLeft.No;
            labelAttack2.Size = new Size(142, 23);
            labelAttack2.TabIndex = 27;
            labelAttack2.Text = "Тяжёлый удар";
            labelAttack2.Visible = false;
            labelAttack2.Click += labelAttack2_Click;
            // 
            // labelAttack1
            // 
            labelAttack1.AutoSize = true;
            labelAttack1.BackColor = Color.Transparent;
            labelAttack1.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelAttack1.ForeColor = Color.Firebrick;
            labelAttack1.Location = new Point(22, 32);
            labelAttack1.Name = "labelAttack1";
            labelAttack1.RightToLeft = RightToLeft.No;
            labelAttack1.Size = new Size(120, 23);
            labelAttack1.TabIndex = 26;
            labelAttack1.Text = "Лёгкий удар";
            labelAttack1.Visible = false;
            labelAttack1.Click += labelAttack1_Click;
            // 
            // labelProtection5
            // 
            labelProtection5.AutoSize = true;
            labelProtection5.BackColor = Color.Transparent;
            labelProtection5.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelProtection5.Location = new Point(24, 192);
            labelProtection5.Name = "labelProtection5";
            labelProtection5.RightToLeft = RightToLeft.No;
            labelProtection5.Size = new Size(0, 23);
            labelProtection5.TabIndex = 35;
            labelProtection5.Visible = false;
            // 
            // labelProtection4
            // 
            labelProtection4.AutoSize = true;
            labelProtection4.BackColor = Color.Transparent;
            labelProtection4.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelProtection4.Location = new Point(22, 156);
            labelProtection4.Name = "labelProtection4";
            labelProtection4.RightToLeft = RightToLeft.No;
            labelProtection4.Size = new Size(0, 23);
            labelProtection4.TabIndex = 34;
            labelProtection4.Visible = false;
            // 
            // labelProtection3
            // 
            labelProtection3.AutoSize = true;
            labelProtection3.BackColor = Color.Transparent;
            labelProtection3.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelProtection3.Location = new Point(22, 116);
            labelProtection3.Name = "labelProtection3";
            labelProtection3.RightToLeft = RightToLeft.No;
            labelProtection3.Size = new Size(0, 23);
            labelProtection3.TabIndex = 33;
            labelProtection3.Visible = false;
            // 
            // labelProtection2
            // 
            labelProtection2.AutoSize = true;
            labelProtection2.BackColor = Color.Transparent;
            labelProtection2.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelProtection2.ForeColor = Color.ForestGreen;
            labelProtection2.Location = new Point(22, 71);
            labelProtection2.Name = "labelProtection2";
            labelProtection2.RightToLeft = RightToLeft.No;
            labelProtection2.Size = new Size(124, 23);
            labelProtection2.TabIndex = 32;
            labelProtection2.Text = "Уклониться";
            labelProtection2.Visible = false;
            labelProtection2.Click += labelProtection2_Click;
            // 
            // labelProtection1
            // 
            labelProtection1.AutoSize = true;
            labelProtection1.BackColor = Color.Transparent;
            labelProtection1.Font = new Font("Alagard-12px-unicode", 12.75F);
            labelProtection1.ForeColor = Color.RoyalBlue;
            labelProtection1.Location = new Point(22, 32);
            labelProtection1.Name = "labelProtection1";
            labelProtection1.RightToLeft = RightToLeft.No;
            labelProtection1.Size = new Size(131, 23);
            labelProtection1.TabIndex = 31;
            labelProtection1.Text = "Блокировать";
            labelProtection1.Visible = false;
            labelProtection1.Click += labelProtection1_Click;
            // 
            // labelBack
            // 
            labelBack.AutoSize = true;
            labelBack.BackColor = Color.Transparent;
            labelBack.Font = new Font("Alagard-12px-unicode", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelBack.ForeColor = Color.Moccasin;
            labelBack.Location = new Point(323, 190);
            labelBack.Name = "labelBack";
            labelBack.Size = new Size(67, 22);
            labelBack.TabIndex = 36;
            labelBack.Text = "[назад]";
            labelBack.Visible = false;
            labelBack.Click += labelBack_Click;
            // 
            // panelActivity
            // 
            panelActivity.BackColor = Color.Transparent;
            panelActivity.BackgroundImage = (Image)resources.GetObject("panelActivity.BackgroundImage");
            panelActivity.BackgroundImageLayout = ImageLayout.Stretch;
            panelActivity.Controls.Add(labelAttack3);
            panelActivity.Controls.Add(labelBack);
            panelActivity.Controls.Add(labelAction1);
            panelActivity.Controls.Add(labelProtection5);
            panelActivity.Controls.Add(labelAction2);
            panelActivity.Controls.Add(labelProtection4);
            panelActivity.Controls.Add(labelAction3);
            panelActivity.Controls.Add(labelProtection3);
            panelActivity.Controls.Add(labelAction4);
            panelActivity.Controls.Add(labelProtection2);
            panelActivity.Controls.Add(labelAction5);
            panelActivity.Controls.Add(labelProtection1);
            panelActivity.Controls.Add(labelAttack1);
            panelActivity.Controls.Add(labelAttack5);
            panelActivity.Controls.Add(labelAttack2);
            panelActivity.Controls.Add(labelAttack4);
            panelActivity.Location = new Point(16, 640);
            panelActivity.Name = "panelActivity";
            panelActivity.Size = new Size(408, 256);
            panelActivity.TabIndex = 37;
            panelActivity.Visible = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(labelText);
            panel1.Location = new Point(464, 640);
            panel1.Name = "panel1";
            panel1.Size = new Size(424, 256);
            panel1.TabIndex = 38;
            // 
            // labelText
            // 
            labelText.AutoSize = true;
            labelText.Font = new Font("Alagard-12px-unicode", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelText.ForeColor = Color.White;
            labelText.Location = new Point(33, 23);
            labelText.Name = "labelText";
            labelText.Size = new Size(0, 18);
            labelText.TabIndex = 0;
            // 
            // labelHealth
            // 
            labelHealth.AutoSize = true;
            labelHealth.BackColor = Color.Transparent;
            labelHealth.Font = new Font("Alagard-12px-unicode", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelHealth.ForeColor = Color.Black;
            labelHealth.Location = new Point(262, 346);
            labelHealth.Name = "labelHealth";
            labelHealth.RightToLeft = RightToLeft.No;
            labelHealth.Size = new Size(27, 33);
            labelHealth.TabIndex = 39;
            labelHealth.Text = "0";
            // 
            // pictureBoxHealth
            // 
            pictureBoxHealth.BackColor = Color.Transparent;
            pictureBoxHealth.BackgroundImage = (Image)resources.GetObject("pictureBoxHealth.BackgroundImage");
            pictureBoxHealth.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxHealth.Location = new Point(360, 349);
            pictureBoxHealth.Name = "pictureBoxHealth";
            pictureBoxHealth.Size = new Size(32, 32);
            pictureBoxHealth.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxHealth.TabIndex = 40;
            pictureBoxHealth.TabStop = false;
            // 
            // FormBattle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(900, 900);
            Controls.Add(pictureBoxHealth);
            Controls.Add(labelHealth);
            Controls.Add(panel1);
            Controls.Add(panelActivity);
            Controls.Add(buttonAction);
            Controls.Add(buttonProtection);
            Controls.Add(buttonAttack);
            Controls.Add(pictureBoxEnemy);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormBattle";
            Text = "FormBattle";
            Load += FormBattle_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxEnemy).EndInit();
            panelActivity.ResumeLayout(false);
            panelActivity.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHealth).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBoxEnemy;
        private Button buttonAttack;
        private Button buttonProtection;
        private Button buttonAction;
        private Label labelAction1;
        private Label labelAction2;
        private Label labelAction3;
        private Label labelAction4;
        private Label labelAction5;
        private Label labelAttack5;
        private Label labelAttack4;
        private Label labelAttack3;
        private Label labelAttack2;
        private Label labelAttack1;
        private Label labelProtection5;
        private Label labelProtection4;
        private Label labelProtection3;
        private Label labelProtection2;
        private Label labelProtection1;
        private Label labelBack;
        private Panel panelActivity;
        private Panel panel1;
        private Label labelText;
        private Label labelHealth;
        private PictureBox pictureBoxHealth;
    }
}