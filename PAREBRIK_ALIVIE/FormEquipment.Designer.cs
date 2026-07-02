namespace PAREBRIK_ALIVIE
{
    partial class FormEquipment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEquipment));
            panelTip = new Panel();
            labelTip = new Label();
            buttonAccessories = new Button();
            buttonWeapon = new Button();
            buttonArmor = new Button();
            labelExit = new Label();
            panelTip.SuspendLayout();
            SuspendLayout();
            // 
            // panelTip
            // 
            panelTip.BackColor = Color.Transparent;
            panelTip.BackgroundImage = (Image)resources.GetObject("panelTip.BackgroundImage");
            panelTip.BackgroundImageLayout = ImageLayout.Stretch;
            panelTip.Controls.Add(labelTip);
            panelTip.Font = new Font("Alagard-12px-unicode", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            panelTip.Location = new Point(23, 22);
            panelTip.Name = "panelTip";
            panelTip.Size = new Size(320, 160);
            panelTip.TabIndex = 19;
            panelTip.Visible = false;
            // 
            // labelTip
            // 
            labelTip.AutoSize = true;
            labelTip.Font = new Font("Alagard-12px-unicode", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelTip.Location = new Point(31, 13);
            labelTip.Name = "labelTip";
            labelTip.Size = new Size(0, 15);
            labelTip.TabIndex = 12;
            labelTip.Visible = false;
            // 
            // buttonAccessories
            // 
            buttonAccessories.BackColor = Color.Transparent;
            buttonAccessories.BackgroundImage = (Image)resources.GetObject("buttonAccessories.BackgroundImage");
            buttonAccessories.BackgroundImageLayout = ImageLayout.Stretch;
            buttonAccessories.FlatAppearance.BorderSize = 0;
            buttonAccessories.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonAccessories.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonAccessories.FlatStyle = FlatStyle.Flat;
            buttonAccessories.Font = new Font("Alagard-12px-unicode", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonAccessories.Location = new Point(452, 282);
            buttonAccessories.Name = "buttonAccessories";
            buttonAccessories.Size = new Size(64, 72);
            buttonAccessories.TabIndex = 17;
            buttonAccessories.TabStop = false;
            buttonAccessories.TextAlign = ContentAlignment.BottomRight;
            buttonAccessories.UseVisualStyleBackColor = false;
            buttonAccessories.Click += buttonAccessories_Click;
            // 
            // buttonWeapon
            // 
            buttonWeapon.BackColor = Color.Transparent;
            buttonWeapon.BackgroundImage = (Image)resources.GetObject("buttonWeapon.BackgroundImage");
            buttonWeapon.BackgroundImageLayout = ImageLayout.Stretch;
            buttonWeapon.FlatAppearance.BorderSize = 0;
            buttonWeapon.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonWeapon.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonWeapon.FlatStyle = FlatStyle.Flat;
            buttonWeapon.Font = new Font("Alagard-12px-unicode", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonWeapon.Location = new Point(288, 281);
            buttonWeapon.Name = "buttonWeapon";
            buttonWeapon.Size = new Size(64, 72);
            buttonWeapon.TabIndex = 16;
            buttonWeapon.TabStop = false;
            buttonWeapon.TextAlign = ContentAlignment.BottomRight;
            buttonWeapon.UseVisualStyleBackColor = false;
            buttonWeapon.Click += buttonWeapon_Click;
            // 
            // buttonArmor
            // 
            buttonArmor.BackColor = Color.Transparent;
            buttonArmor.BackgroundImage = (Image)resources.GetObject("buttonArmor.BackgroundImage");
            buttonArmor.BackgroundImageLayout = ImageLayout.Stretch;
            buttonArmor.FlatAppearance.BorderSize = 0;
            buttonArmor.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonArmor.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonArmor.FlatStyle = FlatStyle.Flat;
            buttonArmor.Font = new Font("Alagard-12px-unicode", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonArmor.Location = new Point(124, 282);
            buttonArmor.Name = "buttonArmor";
            buttonArmor.Size = new Size(64, 72);
            buttonArmor.TabIndex = 15;
            buttonArmor.TabStop = false;
            buttonArmor.TextAlign = ContentAlignment.BottomRight;
            buttonArmor.UseVisualStyleBackColor = false;
            buttonArmor.Click += buttonArmor_Click;
            // 
            // labelExit
            // 
            labelExit.AutoSize = true;
            labelExit.BackColor = Color.Transparent;
            labelExit.Font = new Font("Alagard-12px-unicode", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelExit.ForeColor = Color.Moccasin;
            labelExit.Location = new Point(566, 9);
            labelExit.Name = "labelExit";
            labelExit.Size = new Size(73, 22);
            labelExit.TabIndex = 20;
            labelExit.Text = "[выход]";
            labelExit.Click += labelExit_Click;
            // 
            // FormEquipment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(640, 384);
            Controls.Add(labelExit);
            Controls.Add(buttonAccessories);
            Controls.Add(panelTip);
            Controls.Add(buttonWeapon);
            Controls.Add(buttonArmor);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormEquipment";
            Text = "FormEquipment";
            Load += FormEquipment_Load;
            KeyDown += FormEquipment_KeyDown;
            panelTip.ResumeLayout(false);
            panelTip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTip;
        private Label labelTip;
        private Button buttonAccessories;
        private Button buttonWeapon;
        private Button buttonArmor;
        private Label labelExit;
    }
}