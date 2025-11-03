namespace MiArbol
{
    partial class frmArbol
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
            this.lbNodo = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.tbNodo = new System.Windows.Forms.TextBox();
            this.tvNodo = new System.Windows.Forms.TreeView();
            this.SuspendLayout();
            // 
            // lbNodo
            // 
            this.lbNodo.AutoSize = true;
            this.lbNodo.Location = new System.Drawing.Point(59, 62);
            this.lbNodo.Name = "lbNodo";
            this.lbNodo.Size = new System.Drawing.Size(41, 16);
            this.lbNodo.TabIndex = 0;
            this.lbNodo.Text = "Nodo";
            this.lbNodo.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(454, 56);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 44);
            this.btnAgregar.TabIndex = 1;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // tbNodo
            // 
            this.tbNodo.Location = new System.Drawing.Point(133, 56);
            this.tbNodo.Name = "tbNodo";
            this.tbNodo.Size = new System.Drawing.Size(315, 22);
            this.tbNodo.TabIndex = 2;
            // 
            // tvNodo
            // 
            this.tvNodo.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawText;
            this.tvNodo.Location = new System.Drawing.Point(117, 138);
            this.tvNodo.Name = "tvNodo";
            this.tvNodo.Size = new System.Drawing.Size(372, 221);
            this.tvNodo.TabIndex = 3;
            this.tvNodo.DrawNode += new System.Windows.Forms.DrawTreeNodeEventHandler(this.tvNodo_DrawNode);
            // 
            // frmArbol
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tvNodo);
            this.Controls.Add(this.tbNodo);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.lbNodo);
            this.Name = "frmArbol";
            this.Text = "frmArbol";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbNodo;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.TextBox tbNodo;
        private System.Windows.Forms.TreeView tvNodo;
    }
}