namespace lab23
{
    partial class Form1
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
            txtP = new TextBox();
            btnDraw = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtP
            // 
            txtP.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtP.Location = new Point(169, 38);
            txtP.Name = "txtP";
            txtP.Size = new Size(100, 29);
            txtP.TabIndex = 0;
            txtP.Text = "5";
            // 
            // btnDraw
            // 
            btnDraw.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDraw.Location = new Point(69, 103);
            btnDraw.Name = "btnDraw";
            btnDraw.Size = new Size(171, 39);
            btnDraw.TabIndex = 1;
            btnDraw.Text = "Намалювати";
            btnDraw.UseVisualStyleBackColor = true;
            btnDraw.Click += btnDraw_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 204);
            label1.Location = new Point(46, 40);
            label1.Name = "label1";
            label1.Size = new Size(96, 22);
            label1.TabIndex = 2;
            label1.Text = "Введіть p:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btnDraw);
            Controls.Add(txtP);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtP;
        private Button btnDraw;
        private Label label1;
    }
}
