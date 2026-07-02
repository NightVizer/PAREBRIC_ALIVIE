namespace PAREBRIK_ALIVIE
{
    partial class FormAcceptBuy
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
            labelQuestion = new Label();
            buttonAccept = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // labelQuestion
            // 
            labelQuestion.AutoSize = true;
            labelQuestion.Font = new Font("Alagard-12px-unicode", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelQuestion.Location = new Point(49, 33);
            labelQuestion.Name = "labelQuestion";
            labelQuestion.Size = new Size(293, 22);
            labelQuestion.TabIndex = 0;
            labelQuestion.Text = "Вы уверены что хотите купить?";
            // 
            // buttonAccept
            // 
            buttonAccept.Font = new Font("Alagard-12px-unicode", 12F);
            buttonAccept.Location = new Point(33, 94);
            buttonAccept.Name = "buttonAccept";
            buttonAccept.Size = new Size(120, 38);
            buttonAccept.TabIndex = 1;
            buttonAccept.Text = "Да";
            buttonAccept.UseVisualStyleBackColor = true;
            buttonAccept.Click += buttonAccept_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Alagard-12px-unicode", 12F);
            button1.Location = new Point(231, 94);
            button1.Name = "button1";
            button1.Size = new Size(120, 38);
            button1.TabIndex = 2;
            button1.Text = "Нет";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FormAcceptBuy
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 161);
            Controls.Add(button1);
            Controls.Add(buttonAccept);
            Controls.Add(labelQuestion);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormAcceptBuy";
            Text = "FormAcceptBuy";
            Load += FormAcceptBuy_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelQuestion;
        private Button buttonAccept;
        private Button button1;
    }
}