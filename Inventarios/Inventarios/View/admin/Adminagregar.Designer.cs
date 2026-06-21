namespace Inventarios.View.admin
{
    partial class Adminagregar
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.txtEstado = new System.Windows.Forms.TextBox();
            this.txtModoAdquiscion = new System.Windows.Forms.TextBox();
            this.cmbMarca = new System.Windows.Forms.ComboBox();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.cmbAdquisicion = new System.Windows.Forms.ComboBox();
            this.btnAddMarca = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnAddModoAdquisicion = new System.Windows.Forms.Button();
            this.btnAddEstado = new System.Windows.Forms.Button();
            this.btnEliminarMarca = new System.Windows.Forms.Button();
            this.bttnElimanarEstado = new System.Windows.Forms.Button();
            this.bttnElimanarModoAdquisicion = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.bttnElimanarModoAdquisicion);
            this.panel1.Controls.Add(this.bttnElimanarEstado);
            this.panel1.Controls.Add(this.btnEliminarMarca);
            this.panel1.Controls.Add(this.btnAddEstado);
            this.panel1.Controls.Add(this.btnAddModoAdquisicion);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.btnAddMarca);
            this.panel1.Controls.Add(this.cmbAdquisicion);
            this.panel1.Controls.Add(this.cmbEstado);
            this.panel1.Controls.Add(this.cmbMarca);
            this.panel1.Controls.Add(this.txtModoAdquiscion);
            this.panel1.Controls.Add(this.txtEstado);
            this.panel1.Controls.Add(this.txtMarca);
            this.panel1.Location = new System.Drawing.Point(116, 52);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1105, 718);
            this.panel1.TabIndex = 0;
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(179, 76);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(248, 26);
            this.txtMarca.TabIndex = 0;
            this.txtMarca.TextChanged += new System.EventHandler(this.txtMarca_TextChanged);
            // 
            // txtEstado
            // 
            this.txtEstado.Location = new System.Drawing.Point(179, 252);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.Size = new System.Drawing.Size(248, 26);
            this.txtEstado.TabIndex = 1;
            this.txtEstado.TextChanged += new System.EventHandler(this.txtEstado_TextChanged);
            // 
            // txtModoAdquiscion
            // 
            this.txtModoAdquiscion.Location = new System.Drawing.Point(191, 391);
            this.txtModoAdquiscion.Name = "txtModoAdquiscion";
            this.txtModoAdquiscion.Size = new System.Drawing.Size(248, 26);
            this.txtModoAdquiscion.TabIndex = 2;
            this.txtModoAdquiscion.TextChanged += new System.EventHandler(this.txtModoAdquiscion_TextChanged);
            // 
            // cmbMarca
            // 
            this.cmbMarca.FormattingEnabled = true;
            this.cmbMarca.Location = new System.Drawing.Point(777, 76);
            this.cmbMarca.Name = "cmbMarca";
            this.cmbMarca.Size = new System.Drawing.Size(248, 28);
            this.cmbMarca.TabIndex = 3;
            this.cmbMarca.SelectedIndexChanged += new System.EventHandler(this.cmbMarca_SelectedIndexChanged);
            // 
            // cmbEstado
            // 
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(777, 253);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(248, 28);
            this.cmbEstado.TabIndex = 4;
            this.cmbEstado.SelectedIndexChanged += new System.EventHandler(this.cmbEstado_SelectedIndexChanged);
            // 
            // cmbAdquisicion
            // 
            this.cmbAdquisicion.FormattingEnabled = true;
            this.cmbAdquisicion.Location = new System.Drawing.Point(777, 386);
            this.cmbAdquisicion.Name = "cmbAdquisicion";
            this.cmbAdquisicion.Size = new System.Drawing.Size(248, 28);
            this.cmbAdquisicion.TabIndex = 5;
            this.cmbAdquisicion.SelectedIndexChanged += new System.EventHandler(this.cmbAdquisicion_SelectedIndexChanged);
            // 
            // btnAddMarca
            // 
            this.btnAddMarca.Location = new System.Drawing.Point(477, 72);
            this.btnAddMarca.Name = "btnAddMarca";
            this.btnAddMarca.Size = new System.Drawing.Size(248, 35);
            this.btnAddMarca.TabIndex = 6;
            this.btnAddMarca.Text = "Agregar Marca";
            this.btnAddMarca.UseVisualStyleBackColor = true;
            this.btnAddMarca.Click += new System.EventHandler(this.btnAddMarca_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(450, 299);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(8, 8);
            this.button2.TabIndex = 7;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // btnAddModoAdquisicion
            // 
            this.btnAddModoAdquisicion.Location = new System.Drawing.Point(477, 382);
            this.btnAddModoAdquisicion.Name = "btnAddModoAdquisicion";
            this.btnAddModoAdquisicion.Size = new System.Drawing.Size(248, 35);
            this.btnAddModoAdquisicion.TabIndex = 8;
            this.btnAddModoAdquisicion.Text = "Agregar Modo Adquisicion";
            this.btnAddModoAdquisicion.UseVisualStyleBackColor = true;
            this.btnAddModoAdquisicion.Click += new System.EventHandler(this.btnAddModoAdquisicion_Click);
            // 
            // btnAddEstado
            // 
            this.btnAddEstado.Location = new System.Drawing.Point(477, 246);
            this.btnAddEstado.Name = "btnAddEstado";
            this.btnAddEstado.Size = new System.Drawing.Size(248, 35);
            this.btnAddEstado.TabIndex = 9;
            this.btnAddEstado.Text = "Agregar Estado";
            this.btnAddEstado.UseVisualStyleBackColor = true;
            this.btnAddEstado.Click += new System.EventHandler(this.btnAddEstado_Click);
            // 
            // btnEliminarMarca
            // 
            this.btnEliminarMarca.Location = new System.Drawing.Point(477, 113);
            this.btnEliminarMarca.Name = "btnEliminarMarca";
            this.btnEliminarMarca.Size = new System.Drawing.Size(248, 35);
            this.btnEliminarMarca.TabIndex = 10;
            this.btnEliminarMarca.Text = "Eliminar Marca";
            this.btnEliminarMarca.UseVisualStyleBackColor = true;
            this.btnEliminarMarca.Click += new System.EventHandler(this.btnEliminarMarca_Click);
            // 
            // bttnElimanarEstado
            // 
            this.bttnElimanarEstado.Location = new System.Drawing.Point(477, 284);
            this.bttnElimanarEstado.Name = "bttnElimanarEstado";
            this.bttnElimanarEstado.Size = new System.Drawing.Size(248, 35);
            this.bttnElimanarEstado.TabIndex = 11;
            this.bttnElimanarEstado.Text = "Elimanar Estado";
            this.bttnElimanarEstado.UseVisualStyleBackColor = true;
            this.bttnElimanarEstado.Click += new System.EventHandler(this.bttnElimanarEstado_Click);
            // 
            // bttnElimanarModoAdquisicion
            // 
            this.bttnElimanarModoAdquisicion.Location = new System.Drawing.Point(477, 423);
            this.bttnElimanarModoAdquisicion.Name = "bttnElimanarModoAdquisicion";
            this.bttnElimanarModoAdquisicion.Size = new System.Drawing.Size(248, 35);
            this.bttnElimanarModoAdquisicion.TabIndex = 12;
            this.bttnElimanarModoAdquisicion.Text = "Elimanar Modo Adquisicion";
            this.bttnElimanarModoAdquisicion.UseVisualStyleBackColor = true;
            this.bttnElimanarModoAdquisicion.Click += new System.EventHandler(this.bttnElimanarModoAdquisicion_Click);
            // 
            // Adminagregar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1374, 822);
            this.Controls.Add(this.panel1);
            this.Name = "Adminagregar";
            this.Text = "Adminagregar";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnAddModoAdquisicion;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnAddMarca;
        private System.Windows.Forms.ComboBox cmbAdquisicion;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.ComboBox cmbMarca;
        private System.Windows.Forms.TextBox txtModoAdquiscion;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Button btnAddEstado;
        private System.Windows.Forms.Button bttnElimanarEstado;
        private System.Windows.Forms.Button btnEliminarMarca;
        private System.Windows.Forms.Button bttnElimanarModoAdquisicion;
    }
}