namespace Ejercicio1_PlanillaTurnos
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblTurnoMayor = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txbM1 = new System.Windows.Forms.TextBox();
            this.txbM2 = new System.Windows.Forms.TextBox();
            this.txbM3 = new System.Windows.Forms.TextBox();
            this.txbT1 = new System.Windows.Forms.TextBox();
            this.txbT2 = new System.Windows.Forms.TextBox();
            this.txbN1 = new System.Windows.Forms.TextBox();
            this.txbN2 = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnlimpiar = new System.Windows.Forms.Button();
            this.btnDatosPrueba = new System.Windows.Forms.Button();
            this.lstResultados = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(213, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ejercicio 1. Planilla por turnos";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(34, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "El Ejercicio debe hallar";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txbM3);
            this.groupBox1.Controls.Add(this.txbM2);
            this.groupBox1.Controls.Add(this.txbM1);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(27, 81);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(184, 160);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Turno Mañana";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txbT2);
            this.groupBox2.Controls.Add(this.txbT1);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Location = new System.Drawing.Point(282, 81);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(184, 160);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Turno Tarde";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter_1);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txbN2);
            this.groupBox3.Controls.Add(this.txbN1);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Location = new System.Drawing.Point(538, 81);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(184, 160);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Turno Noche";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Sueldo 1 : S/";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 76);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Sueldo 2 : S/";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 116);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Sueldo 3 : S/";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 40);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Sueldo 1 : S/";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 76);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Sueldo 2 : S/";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 40);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 13);
            this.label10.TabIndex = 0;
            this.label10.Text = "Sueldo 1 : S/";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(6, 76);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(70, 13);
            this.label11.TabIndex = 1;
            this.label11.Text = "Sueldo 2 : S/";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // lblTurnoMayor
            // 
            this.lblTurnoMayor.AutoSize = true;
            this.lblTurnoMayor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTurnoMayor.Location = new System.Drawing.Point(544, 256);
            this.lblTurnoMayor.Name = "lblTurnoMayor";
            this.lblTurnoMayor.Size = new System.Drawing.Size(210, 18);
            this.lblTurnoMayor.TabIndex = 6;
            this.lblTurnoMayor.Text = "Turno con mayor gasto : - ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(24, 295);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(93, 18);
            this.label8.TabIndex = 7;
            this.label8.Text = "Resultados";
            this.label8.Click += new System.EventHandler(this.label8_Click_1);
            // 
            // txbM1
            // 
            this.txbM1.Location = new System.Drawing.Point(84, 37);
            this.txbM1.Name = "txbM1";
            this.txbM1.Size = new System.Drawing.Size(94, 20);
            this.txbM1.TabIndex = 3;
            this.txbM1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txbM2
            // 
            this.txbM2.Location = new System.Drawing.Point(84, 73);
            this.txbM2.Name = "txbM2";
            this.txbM2.Size = new System.Drawing.Size(94, 20);
            this.txbM2.TabIndex = 4;
            this.txbM2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txbM3
            // 
            this.txbM3.Location = new System.Drawing.Point(84, 113);
            this.txbM3.Name = "txbM3";
            this.txbM3.Size = new System.Drawing.Size(94, 20);
            this.txbM3.TabIndex = 5;
            this.txbM3.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txbT1
            // 
            this.txbT1.Location = new System.Drawing.Point(85, 37);
            this.txbT1.Name = "txbT1";
            this.txbT1.Size = new System.Drawing.Size(94, 20);
            this.txbT1.TabIndex = 4;
            this.txbT1.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // txbT2
            // 
            this.txbT2.Location = new System.Drawing.Point(85, 73);
            this.txbT2.Name = "txbT2";
            this.txbT2.Size = new System.Drawing.Size(94, 20);
            this.txbT2.TabIndex = 5;
            this.txbT2.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // txbN1
            // 
            this.txbN1.Location = new System.Drawing.Point(82, 37);
            this.txbN1.Name = "txbN1";
            this.txbN1.Size = new System.Drawing.Size(94, 20);
            this.txbN1.TabIndex = 4;
            this.txbN1.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // txbN2
            // 
            this.txbN2.Location = new System.Drawing.Point(82, 73);
            this.txbN2.Name = "txbN2";
            this.txbN2.Size = new System.Drawing.Size(94, 20);
            this.txbN2.TabIndex = 5;
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.LightSalmon;
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(12, 256);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(166, 36);
            this.btnCalcular.TabIndex = 8;
            this.btnCalcular.Text = "Calcular y ordenar";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnlimpiar
            // 
            this.btnlimpiar.BackColor = System.Drawing.Color.LightSalmon;
            this.btnlimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlimpiar.Location = new System.Drawing.Point(204, 256);
            this.btnlimpiar.Name = "btnlimpiar";
            this.btnlimpiar.Size = new System.Drawing.Size(141, 36);
            this.btnlimpiar.TabIndex = 9;
            this.btnlimpiar.Text = "Limpiar";
            this.btnlimpiar.UseVisualStyleBackColor = false;
            this.btnlimpiar.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnDatosPrueba
            // 
            this.btnDatosPrueba.BackColor = System.Drawing.Color.LightSalmon;
            this.btnDatosPrueba.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDatosPrueba.Location = new System.Drawing.Point(366, 256);
            this.btnDatosPrueba.Name = "btnDatosPrueba";
            this.btnDatosPrueba.Size = new System.Drawing.Size(141, 36);
            this.btnDatosPrueba.TabIndex = 10;
            this.btnDatosPrueba.Text = "Datos de prueba";
            this.btnDatosPrueba.UseVisualStyleBackColor = false;
            this.btnDatosPrueba.Click += new System.EventHandler(this.button3_Click);
            // 
            // lstResultados
            // 
            this.lstResultados.FormattingEnabled = true;
            this.lstResultados.Location = new System.Drawing.Point(16, 317);
            this.lstResultados.Name = "lstResultados";
            this.lstResultados.Size = new System.Drawing.Size(889, 108);
            this.lstResultados.TabIndex = 11;
            this.lstResultados.SelectedIndexChanged += new System.EventHandler(this.lstResultados_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(917, 450);
            this.Controls.Add(this.lstResultados);
            this.Controls.Add(this.btnDatosPrueba);
            this.Controls.Add(this.btnlimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblTurnoMayor);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Ejercicio 1. Planilla por turnos";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblTurnoMayor;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txbM1;
        private System.Windows.Forms.TextBox txbM2;
        private System.Windows.Forms.TextBox txbM3;
        private System.Windows.Forms.TextBox txbT1;
        private System.Windows.Forms.TextBox txbT2;
        private System.Windows.Forms.TextBox txbN1;
        private System.Windows.Forms.TextBox txbN2;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnlimpiar;
        private System.Windows.Forms.Button btnDatosPrueba;
        private System.Windows.Forms.ListBox lstResultados;
    }
}

