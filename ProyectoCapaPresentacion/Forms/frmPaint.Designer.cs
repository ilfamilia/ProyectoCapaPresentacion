namespace ProyectoCapaPresentacion.Forms
{
    partial class frmPaint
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
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.flpColores = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRojo = new System.Windows.Forms.Button();
            this.btnAzul = new System.Windows.Forms.Button();
            this.btnVerde = new System.Windows.Forms.Button();
            this.btnAmarillo = new System.Windows.Forms.Button();
            this.btnBlanco = new System.Windows.Forms.Button();
            this.btnNegro = new System.Windows.Forms.Button();
            this.btnSeleccionarColor = new System.Windows.Forms.Button();
            this.pnlLienzo = new System.Windows.Forms.Panel();
            this.cdgColor = new System.Windows.Forms.ColorDialog();
            this.tlpPrincipal.SuspendLayout();
            this.flpColores.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 1;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Controls.Add(this.lblTitulo, 0, 0);
            this.tlpPrincipal.Controls.Add(this.flpColores, 0, 1);
            this.tlpPrincipal.Controls.Add(this.pnlLienzo, 0, 2);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.RowCount = 3;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Size = new System.Drawing.Size(926, 657);
            this.tlpPrincipal.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(3, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(920, 60);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Paint con paleta de colores";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpColores
            // 
            this.flpColores.AutoSize = true;
            this.flpColores.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpColores.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flpColores.Controls.Add(this.btnRojo);
            this.flpColores.Controls.Add(this.btnAzul);
            this.flpColores.Controls.Add(this.btnVerde);
            this.flpColores.Controls.Add(this.btnAmarillo);
            this.flpColores.Controls.Add(this.btnBlanco);
            this.flpColores.Controls.Add(this.btnNegro);
            this.flpColores.Controls.Add(this.btnSeleccionarColor);
            this.flpColores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpColores.Location = new System.Drawing.Point(3, 63);
            this.flpColores.Name = "flpColores";
            this.flpColores.Padding = new System.Windows.Forms.Padding(10);
            this.flpColores.Size = new System.Drawing.Size(920, 61);
            this.flpColores.TabIndex = 1;
            // 
            // btnRojo
            // 
            this.btnRojo.Location = new System.Drawing.Point(13, 13);
            this.btnRojo.Name = "btnRojo";
            this.btnRojo.Size = new System.Drawing.Size(120, 35);
            this.btnRojo.TabIndex = 0;
            this.btnRojo.Text = "Rojo";
            this.btnRojo.UseVisualStyleBackColor = true;
            this.btnRojo.Click += new System.EventHandler(this.btnRojo_Click);
            // 
            // btnAzul
            // 
            this.btnAzul.Location = new System.Drawing.Point(139, 13);
            this.btnAzul.Name = "btnAzul";
            this.btnAzul.Size = new System.Drawing.Size(120, 35);
            this.btnAzul.TabIndex = 1;
            this.btnAzul.Text = "Azul";
            this.btnAzul.UseVisualStyleBackColor = true;
            this.btnAzul.Click += new System.EventHandler(this.btnAzul_Click);
            // 
            // btnVerde
            // 
            this.btnVerde.Location = new System.Drawing.Point(265, 13);
            this.btnVerde.Name = "btnVerde";
            this.btnVerde.Size = new System.Drawing.Size(120, 35);
            this.btnVerde.TabIndex = 2;
            this.btnVerde.Text = "Verde";
            this.btnVerde.UseVisualStyleBackColor = true;
            this.btnVerde.Click += new System.EventHandler(this.btnVerde_Click);
            // 
            // btnAmarillo
            // 
            this.btnAmarillo.Location = new System.Drawing.Point(391, 13);
            this.btnAmarillo.Name = "btnAmarillo";
            this.btnAmarillo.Size = new System.Drawing.Size(120, 35);
            this.btnAmarillo.TabIndex = 3;
            this.btnAmarillo.Text = "Amarillo";
            this.btnAmarillo.UseVisualStyleBackColor = true;
            this.btnAmarillo.Click += new System.EventHandler(this.btnAmarillo_Click);
            // 
            // btnBlanco
            // 
            this.btnBlanco.Location = new System.Drawing.Point(517, 13);
            this.btnBlanco.Name = "btnBlanco";
            this.btnBlanco.Size = new System.Drawing.Size(120, 35);
            this.btnBlanco.TabIndex = 4;
            this.btnBlanco.Text = "Blanco";
            this.btnBlanco.UseVisualStyleBackColor = true;
            this.btnBlanco.Click += new System.EventHandler(this.btnBlanco_Click);
            // 
            // btnNegro
            // 
            this.btnNegro.Location = new System.Drawing.Point(643, 13);
            this.btnNegro.Name = "btnNegro";
            this.btnNegro.Size = new System.Drawing.Size(120, 35);
            this.btnNegro.TabIndex = 5;
            this.btnNegro.Text = "Negro";
            this.btnNegro.UseVisualStyleBackColor = true;
            this.btnNegro.Click += new System.EventHandler(this.btnNegro_Click);
            // 
            // btnSeleccionarColor
            // 
            this.btnSeleccionarColor.Location = new System.Drawing.Point(769, 13);
            this.btnSeleccionarColor.Name = "btnSeleccionarColor";
            this.btnSeleccionarColor.Size = new System.Drawing.Size(120, 35);
            this.btnSeleccionarColor.TabIndex = 6;
            this.btnSeleccionarColor.Text = "Más colores...";
            this.btnSeleccionarColor.UseVisualStyleBackColor = true;
            this.btnSeleccionarColor.Click += new System.EventHandler(this.btnSeleccionarColor_Click);
            // 
            // pnlLienzo
            // 
            this.pnlLienzo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLienzo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLienzo.Location = new System.Drawing.Point(3, 130);
            this.pnlLienzo.Name = "pnlLienzo";
            this.pnlLienzo.Size = new System.Drawing.Size(920, 524);
            this.pnlLienzo.TabIndex = 2;
            // 
            // cdgColor
            // 
            this.cdgColor.AnyColor = true;
            this.cdgColor.Color = System.Drawing.Color.White;
            this.cdgColor.FullOpen = true;
            // 
            // frmPaint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(22F, 54F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(926, 657);
            this.Controls.Add(this.tlpPrincipal);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(921, 682);
            this.Name = "frmPaint";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Paint";
            this.tlpPrincipal.ResumeLayout(false);
            this.tlpPrincipal.PerformLayout();
            this.flpColores.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.FlowLayoutPanel flpColores;
        private System.Windows.Forms.Button btnRojo;
        private System.Windows.Forms.Button btnAzul;
        private System.Windows.Forms.Button btnVerde;
        private System.Windows.Forms.Button btnAmarillo;
        private System.Windows.Forms.Button btnBlanco;
        private System.Windows.Forms.Button btnNegro;
        private System.Windows.Forms.Button btnSeleccionarColor;
        private System.Windows.Forms.Panel pnlLienzo;
        private System.Windows.Forms.ColorDialog cdgColor;
    }
}