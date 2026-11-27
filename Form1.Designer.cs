namespace Practica
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtEstudiante = new TextBox();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            rdbVespertina = new RadioButton();
            rdbMatutina = new RadioButton();
            groupBox2 = new GroupBox();
            btnRegistrar = new Button();
            chkAsistencia = new CheckBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            cmbAsignatura = new ComboBox();
            label4 = new Label();
            label1 = new Label();
            groupBox3 = new GroupBox();
            lstBoletin = new ListView();
            groupBox4 = new GroupBox();
            label14 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            lblPromedioGeneral = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            btnResumen = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(66, 25);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(170, 23);
            txtEstudiante.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 62);
            label2.Name = "label2";
            label2.Size = new Size(41, 15);
            label2.TabIndex = 2;
            label2.Text = "Tanda:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 8.25F);
            label3.Location = new Point(6, 28);
            label3.Name = "label3";
            label3.Size = new Size(47, 13);
            label3.TabIndex = 3;
            label3.Text = "Nombre:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdbVespertina);
            groupBox1.Controls.Add(rdbMatutina);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtEstudiante);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 16);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(252, 97);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos de estudiantes";
            // 
            // rdbVespertina
            // 
            rdbVespertina.AutoSize = true;
            rdbVespertina.Font = new Font("Segoe UI", 9F);
            rdbVespertina.Location = new Point(131, 60);
            rdbVespertina.Name = "rdbVespertina";
            rdbVespertina.Size = new Size(79, 19);
            rdbVespertina.TabIndex = 7;
            rdbVespertina.TabStop = true;
            rdbVespertina.Text = "Vespertina";
            rdbVespertina.UseVisualStyleBackColor = true;
            // 
            // rdbMatutina
            // 
            rdbMatutina.AutoSize = true;
            rdbMatutina.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbMatutina.Location = new Point(53, 60);
            rdbMatutina.Name = "rdbMatutina";
            rdbMatutina.Size = new Size(73, 19);
            rdbMatutina.TabIndex = 6;
            rdbMatutina.TabStop = true;
            rdbMatutina.Text = "Matutina";
            rdbMatutina.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnRegistrar);
            groupBox2.Controls.Add(chkAsistencia);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(cmbAsignatura);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label1);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(12, 119);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(252, 220);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Registro de asignatura";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(19, 182);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.RightToLeft = RightToLeft.No;
            btnRegistrar.Size = new Size(194, 25);
            btnRegistrar.TabIndex = 18;
            btnRegistrar.Text = "Registrar Asignatura";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // chkAsistencia
            // 
            chkAsistencia.AutoSize = true;
            chkAsistencia.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkAsistencia.Location = new Point(18, 157);
            chkAsistencia.Name = "chkAsistencia";
            chkAsistencia.Size = new Size(211, 19);
            chkAsistencia.TabIndex = 17;
            chkAsistencia.Text = "Cumple la asistencia minima (80%)";
            chkAsistencia.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(180, 97);
            label8.Name = "label8";
            label8.Size = new Size(20, 15);
            label8.TabIndex = 16;
            label8.Text = "P4";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(131, 97);
            label7.Name = "label7";
            label7.Size = new Size(20, 15);
            label7.TabIndex = 15;
            label7.Text = "P3";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(79, 97);
            label6.Name = "label6";
            label6.Size = new Size(20, 15);
            label6.TabIndex = 14;
            label6.Text = "P2";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(27, 97);
            label5.Name = "label5";
            label5.Size = new Size(20, 15);
            label5.TabIndex = 13;
            label5.Text = "P1";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(172, 115);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(41, 23);
            textBox4.TabIndex = 12;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(71, 115);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(41, 23);
            textBox3.TabIndex = 11;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(121, 115);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(41, 23);
            textBox2.TabIndex = 10;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(19, 115);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(41, 23);
            textBox1.TabIndex = 9;
            // 
            // cmbAsignatura
            // 
            cmbAsignatura.FormattingEnabled = true;
            cmbAsignatura.Items.AddRange(new object[] { "Matematica", "Ingles", "Sociales", "Lengua Espanola", "Fisica", "Artistica" });
            cmbAsignatura.Location = new Point(79, 27);
            cmbAsignatura.Name = "cmbAsignatura";
            cmbAsignatura.Size = new Size(121, 23);
            cmbAsignatura.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 75);
            label4.Name = "label4";
            label4.Size = new Size(195, 15);
            label4.TabIndex = 7;
            label4.Text = "Calificaciones por periodo (0 a 100):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 30);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 6;
            label1.Text = "Asignatura:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lstBoletin);
            groupBox3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(307, 26);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(389, 143);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Boletin de Estudiante";
            // 
            // lstBoletin
            // 
            lstBoletin.Location = new Point(8, 20);
            lstBoletin.Name = "lstBoletin";
            lstBoletin.Size = new Size(375, 117);
            lstBoletin.TabIndex = 0;
            lstBoletin.UseCompatibleStateImageBehavior = false;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(label17);
            groupBox4.Controls.Add(label16);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(lblPromedioGeneral);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(label9);
            groupBox4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(307, 178);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(258, 161);
            groupBox4.TabIndex = 7;
            groupBox4.TabStop = false;
            groupBox4.Text = "Resumen";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(76, 133);
            label14.Name = "label14";
            label14.Size = new Size(22, 15);
            label14.TabIndex = 11;
            label14.Text = "     ";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9F);
            label17.Location = new Point(227, 102);
            label17.Name = "label17";
            label17.Size = new Size(22, 15);
            label17.TabIndex = 8;
            label17.Text = "     ";
            label17.Click += label17_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 9F);
            label16.Location = new Point(227, 77);
            label16.Name = "label16";
            label16.Size = new Size(22, 15);
            label16.TabIndex = 7;
            label16.Text = "     ";
            label16.Click += label16_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9F);
            label15.Location = new Point(230, 51);
            label15.Name = "label15";
            label15.Size = new Size(19, 15);
            label15.TabIndex = 6;
            label15.Text = "    ";
            label15.Click += label15_Click;
            // 
            // lblPromedioGeneral
            // 
            lblPromedioGeneral.AutoSize = true;
            lblPromedioGeneral.Font = new Font("Segoe UI", 9F);
            lblPromedioGeneral.Location = new Point(230, 26);
            lblPromedioGeneral.Name = "lblPromedioGeneral";
            lblPromedioGeneral.Size = new Size(22, 15);
            lblPromedioGeneral.TabIndex = 5;
            lblPromedioGeneral.Text = "     ";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F);
            label13.Location = new Point(11, 131);
            label13.Name = "label13";
            label13.Size = new Size(59, 15);
            label13.TabIndex = 4;
            label13.Text = "Situacion:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F);
            label12.Location = new Point(11, 104);
            label12.Name = "label12";
            label12.Size = new Size(72, 15);
            label12.TabIndex = 3;
            label12.Text = "Reprobadas:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F);
            label11.Location = new Point(11, 77);
            label11.Name = "label11";
            label11.Size = new Size(95, 15);
            label11.TabIndex = 2;
            label11.Text = "En recuperacion:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F);
            label10.Location = new Point(10, 51);
            label10.Name = "label10";
            label10.Size = new Size(67, 15);
            label10.TabIndex = 1;
            label10.Text = "Aprobadas:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(12, 26);
            label9.Name = "label9";
            label9.Size = new Size(105, 15);
            label9.TabIndex = 0;
            label9.Text = "Promedio General:";
            // 
            // btnResumen
            // 
            btnResumen.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResumen.Location = new Point(27, 355);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(122, 28);
            btnResumen.TabIndex = 8;
            btnResumen.Text = "Mostrar Resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(160, 355);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(122, 28);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(291, 355);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(122, 28);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(738, 396);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnResumen);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtEstudiante;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private CheckBox chkVespertina;
        private CheckBox chkMatutina;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private GroupBox groupBox2;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private ComboBox cmbAsignatura;
        private Label label4;
        private Label label1;
        private Button btnRegistrar;
        private CheckBox chkAsistencia;
        private GroupBox groupBox3;
        private ListView lstBoletin;
        private GroupBox groupBox4;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label lblPromedioGeneral;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Button btnResumen;
        private Button btnLimpiar;
        private Button btnSalir;
        private RadioButton rdbVespertina;
        private RadioButton rdbMatutina;
        private Label label14;
    }
}
