namespace PR7Shumeyko.View
{
    partial class CaptchForm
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
            this.components = new System.ComponentModel.Container();
            this.labelCapch = new System.Windows.Forms.Label();
            this.buttonUpdateCapch = new System.Windows.Forms.Button();
            this.textBoxCapch = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // labelCapch
            // 
            this.labelCapch.AutoSize = true;
            this.labelCapch.Font = new System.Drawing.Font("Forte", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCapch.Location = new System.Drawing.Point(121, 116);
            this.labelCapch.Name = "labelCapch";
            this.labelCapch.Size = new System.Drawing.Size(204, 70);
            this.labelCapch.TabIndex = 0;
            this.labelCapch.Text = "label1";
            // 
            // buttonUpdateCapch
            // 
            this.buttonUpdateCapch.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonUpdateCapch.Location = new System.Drawing.Point(152, 226);
            this.buttonUpdateCapch.Name = "buttonUpdateCapch";
            this.buttonUpdateCapch.Size = new System.Drawing.Size(129, 59);
            this.buttonUpdateCapch.TabIndex = 1;
            this.buttonUpdateCapch.Text = "обновить капчу";
            this.buttonUpdateCapch.UseVisualStyleBackColor = true;
            // 
            // textBoxCapch
            // 
            this.textBoxCapch.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxCapch.Location = new System.Drawing.Point(83, 325);
            this.textBoxCapch.Name = "textBoxCapch";
            this.textBoxCapch.Size = new System.Drawing.Size(258, 29);
            this.textBoxCapch.TabIndex = 2;
            this.textBoxCapch.TextChanged += new System.EventHandler(this.textBoxCapch_TextChanged);
            // 
            // timer1
            // 
            this.timer1.Interval = 10000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // CaptchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(456, 431);
            this.Controls.Add(this.textBoxCapch);
            this.Controls.Add(this.buttonUpdateCapch);
            this.Controls.Add(this.labelCapch);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CaptchForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "CaptchForm";
            this.Load += new System.EventHandler(this.CaptchForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCapch;
        private System.Windows.Forms.Button buttonUpdateCapch;
        private System.Windows.Forms.TextBox textBoxCapch;
        private System.Windows.Forms.Timer timer1;
    }
}