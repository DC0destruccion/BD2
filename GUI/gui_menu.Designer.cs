namespace BD2.GUI
{
    partial class gui_menu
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
            this.btt_serrar = new System.Windows.Forms.Button();
            this.btt_respaldar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btt_serrar
            // 
            this.btt_serrar.Location = new System.Drawing.Point(657, 401);
            this.btt_serrar.Name = "btt_serrar";
            this.btt_serrar.Size = new System.Drawing.Size(131, 37);
            this.btt_serrar.TabIndex = 0;
            this.btt_serrar.Text = "CERRAR SESION";
            this.btt_serrar.UseVisualStyleBackColor = true;
            this.btt_serrar.Click += new System.EventHandler(this.btt_serrar_Click);
            // 
            // btt_respaldar
            // 
            this.btt_respaldar.Location = new System.Drawing.Point(657, 358);
            this.btt_respaldar.Name = "btt_respaldar";
            this.btt_respaldar.Size = new System.Drawing.Size(131, 37);
            this.btt_respaldar.TabIndex = 1;
            this.btt_respaldar.Text = "RESPALDAR BD";
            this.btt_respaldar.UseVisualStyleBackColor = true;
            this.btt_respaldar.Click += new System.EventHandler(this.btt_respaldar_Click);
            // 
            // gui_menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btt_respaldar);
            this.Controls.Add(this.btt_serrar);
            this.Name = "gui_menu";
            this.Text = "gui_menu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btt_serrar;
        private System.Windows.Forms.Button btt_respaldar;
    }
}