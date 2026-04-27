namespace task1Lab1
{
    partial class Form1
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
            this.btnStOp = new System.Windows.Forms.Button();
            this.btnCourOp = new System.Windows.Forms.Button();
            this.btnRegOp = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnStOp
            // 
            this.btnStOp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnStOp.Location = new System.Drawing.Point(194, 73);
            this.btnStOp.Name = "btnStOp";
            this.btnStOp.Size = new System.Drawing.Size(146, 122);
            this.btnStOp.TabIndex = 0;
            this.btnStOp.Text = "Student Operations";
            this.btnStOp.UseVisualStyleBackColor = true;
            this.btnStOp.Click += new System.EventHandler(this.btnStOp_Click);
            // 
            // btnCourOp
            // 
            this.btnCourOp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCourOp.Location = new System.Drawing.Point(408, 73);
            this.btnCourOp.Name = "btnCourOp";
            this.btnCourOp.Size = new System.Drawing.Size(146, 122);
            this.btnCourOp.TabIndex = 1;
            this.btnCourOp.Text = "Courses Operation";
            this.btnCourOp.UseVisualStyleBackColor = true;
            this.btnCourOp.Click += new System.EventHandler(this.btnCourOp_Click);
            // 
            // btnRegOp
            // 
            this.btnRegOp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRegOp.Location = new System.Drawing.Point(303, 225);
            this.btnRegOp.Name = "btnRegOp";
            this.btnRegOp.Size = new System.Drawing.Size(146, 122);
            this.btnRegOp.TabIndex = 2;
            this.btnRegOp.Text = "Register / UnRegister Course";
            this.btnRegOp.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRegOp);
            this.Controls.Add(this.btnCourOp);
            this.Controls.Add(this.btnStOp);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnStOp;
        private System.Windows.Forms.Button btnCourOp;
        private System.Windows.Forms.Button btnRegOp;
    }
}

