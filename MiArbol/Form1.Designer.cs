namespace MiArbol
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAgregarArbol = new System.Windows.Forms.Button();
            this.tvArbol = new System.Windows.Forms.TreeView();
            this.btnCrearPeronalizado = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAgregarArbol
            // 
            this.btnAgregarArbol.AllowDrop = true;
            this.btnAgregarArbol.Location = new System.Drawing.Point(43, 56);
            this.btnAgregarArbol.Name = "btnAgregarArbol";
            this.btnAgregarArbol.Size = new System.Drawing.Size(123, 68);
            this.btnAgregarArbol.TabIndex = 0;
            this.btnAgregarArbol.Text = "Crear Arbol";
            this.btnAgregarArbol.UseVisualStyleBackColor = true;
            this.btnAgregarArbol.Click += new System.EventHandler(this.btnAgregarArbol_Click);
            // 
            // tvArbol
            // 
            this.tvArbol.Location = new System.Drawing.Point(169, 158);
            this.tvArbol.Name = "tvArbol";
            this.tvArbol.Size = new System.Drawing.Size(450, 280);
            this.tvArbol.TabIndex = 1;
            // 
            // btnCrearPeronalizado
            // 
            this.btnCrearPeronalizado.AllowDrop = true;
            this.btnCrearPeronalizado.Location = new System.Drawing.Point(276, 56);
            this.btnCrearPeronalizado.Name = "btnCrearPeronalizado";
            this.btnCrearPeronalizado.Size = new System.Drawing.Size(123, 68);
            this.btnCrearPeronalizado.TabIndex = 2;
            this.btnCrearPeronalizado.Text = "Crear personalizado";
            this.btnCrearPeronalizado.UseVisualStyleBackColor = true;
            this.btnCrearPeronalizado.Click += new System.EventHandler(this.btnCrearPeronalizado_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCrearPeronalizado);
            this.Controls.Add(this.tvArbol);
            this.Controls.Add(this.btnAgregarArbol);
            this.Name = "Form1";
            this.Text = "Mi Arbol";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnAgregarArbol;
        private System.Windows.Forms.TreeView tvArbol;
        private System.Windows.Forms.Button btnCrearPeronalizado;
    }
}

