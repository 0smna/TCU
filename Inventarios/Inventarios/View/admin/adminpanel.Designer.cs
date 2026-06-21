namespace Inventarios.View.admin
{
    partial class adminpanel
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
            this.bttnAdminPanel = new System.Windows.Forms.Button();
            this.bttnAdminForm = new System.Windows.Forms.Button();
            this.buttonCerrar = new System.Windows.Forms.Button();
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // bttnAdminPanel
            // 
            this.bttnAdminPanel.Location = new System.Drawing.Point(274, 147);
            this.bttnAdminPanel.Name = "bttnAdminPanel";
            this.bttnAdminPanel.Size = new System.Drawing.Size(207, 51);
            this.bttnAdminPanel.TabIndex = 0;
            this.bttnAdminPanel.Text = "Admin Form";
            this.bttnAdminPanel.UseVisualStyleBackColor = true;
            this.bttnAdminPanel.Click += new System.EventHandler(this.bttnAdminPanel_Click);
            // 
            // bttnAdminForm
            // 
            this.bttnAdminForm.Location = new System.Drawing.Point(274, 205);
            this.bttnAdminForm.Name = "bttnAdminForm";
            this.bttnAdminForm.Size = new System.Drawing.Size(207, 51);
            this.bttnAdminForm.TabIndex = 1;
            this.bttnAdminForm.Text = "AdminPanel";
            this.bttnAdminForm.UseVisualStyleBackColor = true;
            this.bttnAdminForm.Click += new System.EventHandler(this.bttnAdminForm_Click);
            // 
            // buttonCerrar
            // 
            this.buttonCerrar.BackColor = System.Drawing.Color.Brown;
            this.buttonCerrar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonCerrar.Location = new System.Drawing.Point(274, 318);
            this.buttonCerrar.Name = "buttonCerrar";
            this.buttonCerrar.Size = new System.Drawing.Size(207, 51);
            this.buttonCerrar.TabIndex = 2;
            this.buttonCerrar.Text = "Cerrar";
            this.buttonCerrar.UseVisualStyleBackColor = false;
            this.buttonCerrar.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.Location = new System.Drawing.Point(274, 261);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(207, 51);
            this.btnUsuarios.TabIndex = 3;
            this.btnUsuarios.Text = "Usuarios";
            this.btnUsuarios.UseVisualStyleBackColor = true;
            this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
            // 
            // adminpanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnUsuarios);
            this.Controls.Add(this.buttonCerrar);
            this.Controls.Add(this.bttnAdminForm);
            this.Controls.Add(this.bttnAdminPanel);
            this.Name = "adminpanel";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button bttnAdminPanel;
        private System.Windows.Forms.Button bttnAdminForm;
        private System.Windows.Forms.Button buttonCerrar;
        private System.Windows.Forms.Button btnUsuarios;
    }
}