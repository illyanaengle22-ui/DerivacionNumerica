namespace DerivacionNumerica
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
            this.txtFuncion = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.txtXo = new System.Windows.Forms.TextBox();
            this.txth = new System.Windows.Forms.TextBox();
            this.rdProgresiva = new System.Windows.Forms.RadioButton();
            this.rdCentral = new System.Windows.Forms.RadioButton();
            this.rdRichardson = new System.Windows.Forms.RadioButton();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblF = new System.Windows.Forms.Label();
            this.lblxo = new System.Windows.Forms.Label();
            this.lblH = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.lblResultado = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtFuncion
            // 
            this.txtFuncion.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFuncion.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFuncion.Location = new System.Drawing.Point(113, 142);
            this.txtFuncion.Name = "txtFuncion";
            this.txtFuncion.Size = new System.Drawing.Size(150, 33);
            this.txtFuncion.TabIndex = 0;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(256, 375);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(129, 47);
            this.btnCalcular.TabIndex = 1;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // txtXo
            // 
            this.txtXo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtXo.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtXo.Location = new System.Drawing.Point(336, 142);
            this.txtXo.Name = "txtXo";
            this.txtXo.Size = new System.Drawing.Size(163, 33);
            this.txtXo.TabIndex = 2;
            // 
            // txth
            // 
            this.txth.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txth.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txth.Location = new System.Drawing.Point(554, 142);
            this.txth.Name = "txth";
            this.txth.Size = new System.Drawing.Size(129, 33);
            this.txth.TabIndex = 3;
            // 
            // rdProgresiva
            // 
            this.rdProgresiva.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rdProgresiva.AutoSize = true;
            this.rdProgresiva.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdProgresiva.Location = new System.Drawing.Point(113, 76);
            this.rdProgresiva.Name = "rdProgresiva";
            this.rdProgresiva.Size = new System.Drawing.Size(140, 31);
            this.rdProgresiva.TabIndex = 4;
            this.rdProgresiva.TabStop = true;
            this.rdProgresiva.Text = "Progresiva";
            this.rdProgresiva.UseVisualStyleBackColor = true;
            // 
            // rdCentral
            // 
            this.rdCentral.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rdCentral.AutoSize = true;
            this.rdCentral.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdCentral.Location = new System.Drawing.Point(347, 76);
            this.rdCentral.Name = "rdCentral";
            this.rdCentral.Size = new System.Drawing.Size(105, 31);
            this.rdCentral.TabIndex = 5;
            this.rdCentral.TabStop = true;
            this.rdCentral.Text = "Central";
            this.rdCentral.UseVisualStyleBackColor = true;
            // 
            // rdRichardson
            // 
            this.rdRichardson.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rdRichardson.AutoSize = true;
            this.rdRichardson.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdRichardson.Location = new System.Drawing.Point(511, 76);
            this.rdRichardson.Name = "rdRichardson";
            this.rdRichardson.Size = new System.Drawing.Size(145, 31);
            this.rdRichardson.TabIndex = 6;
            this.rdRichardson.TabStop = true;
            this.rdRichardson.Text = "Richardson";
            this.rdRichardson.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.Location = new System.Drawing.Point(440, 375);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(129, 47);
            this.btnLimpiar.TabIndex = 7;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // lblTitulo
            // 
            this.lblTitulo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(216, 13);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(332, 40);
            this.lblTitulo.TabIndex = 8;
            this.lblTitulo.Text = "Derivación Numérica";
            // 
            // lblF
            // 
            this.lblF.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblF.AutoSize = true;
            this.lblF.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblF.Location = new System.Drawing.Point(53, 148);
            this.lblF.Name = "lblF";
            this.lblF.Size = new System.Drawing.Size(54, 27);
            this.lblF.TabIndex = 9;
            this.lblF.Text = "f(x):";
            // 
            // lblxo
            // 
            this.lblxo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblxo.AutoSize = true;
            this.lblxo.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblxo.Location = new System.Drawing.Point(287, 145);
            this.lblxo.Name = "lblxo";
            this.lblxo.Size = new System.Drawing.Size(43, 27);
            this.lblxo.TabIndex = 10;
            this.lblxo.Text = "xo:";
            // 
            // lblH
            // 
            this.lblH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblH.AutoSize = true;
            this.lblH.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblH.Location = new System.Drawing.Point(517, 142);
            this.lblH.Name = "lblH";
            this.lblH.Size = new System.Drawing.Size(31, 27);
            this.lblH.TabIndex = 11;
            this.lblH.Text = "h:";
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.Controls.Add(this.lblResultado);
            this.panel1.Controls.Add(this.txtResultado);
            this.panel1.Controls.Add(this.lblTitulo);
            this.panel1.Controls.Add(this.btnLimpiar);
            this.panel1.Controls.Add(this.btnCalcular);
            this.panel1.Controls.Add(this.lblH);
            this.panel1.Controls.Add(this.rdRichardson);
            this.panel1.Controls.Add(this.lblxo);
            this.panel1.Controls.Add(this.rdProgresiva);
            this.panel1.Controls.Add(this.lblF);
            this.panel1.Controls.Add(this.rdCentral);
            this.panel1.Controls.Add(this.txth);
            this.panel1.Controls.Add(this.txtFuncion);
            this.panel1.Controls.Add(this.txtXo);
            this.panel1.Location = new System.Drawing.Point(31, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(750, 450);
            this.panel1.TabIndex = 12;
            // 
            // txtResultado
            // 
            this.txtResultado.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtResultado.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResultado.Location = new System.Drawing.Point(398, 270);
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.Size = new System.Drawing.Size(150, 33);
            this.txtResultado.TabIndex = 12;
            // 
            // lblResultado
            // 
            this.lblResultado.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.Location = new System.Drawing.Point(237, 269);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(136, 31);
            this.lblResultado.TabIndex = 13;
            this.lblResultado.Text = "Resultado:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.ClientSize = new System.Drawing.Size(827, 478);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtFuncion;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.TextBox txtXo;
        private System.Windows.Forms.TextBox txth;
        private System.Windows.Forms.RadioButton rdProgresiva;
        private System.Windows.Forms.RadioButton rdCentral;
        private System.Windows.Forms.RadioButton rdRichardson;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblF;
        private System.Windows.Forms.Label lblxo;
        private System.Windows.Forms.Label lblH;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.TextBox txtResultado;
    }
}

