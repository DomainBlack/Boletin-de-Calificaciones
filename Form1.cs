namespace Practica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double sumaPromedios = 0;
        int totalRegistros = 0;
        int aprobadas = 0;
        int enRecuperacion = 0;
        int reprobadas = 0;

        private void btnCalcular_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string nombre = txtEstudiante.Text;
            string matutina = rdbMatutina.Text;
            string vespertina = rdbVespertina.Text;
            string asignatura = cmbAsignatura.Text;
            int p1 = Convert.ToInt32(textBox1.Text);
            int p2 = Convert.ToInt32(textBox2.Text);
            int p3 = Convert.ToInt32(textBox3.Text);
            int p4 = Convert.ToInt32(textBox4.Text);
            string asistencia = chkAsistencia.Text;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Escribe el nombre del estudiante");
                return;
            }

            if (rdbMatutina.Checked == false && rdbVespertina.Checked == false)
            {
                MessageBox.Show("Selecciona una tanda");
                return;
            }

            if (string.IsNullOrWhiteSpace(asignatura))
            {
                MessageBox.Show("Selecciona una asignatura");
                return;
            }


            if (p1 < 0 || p1 > 100 || p2 < 0 || p2 > 100 || p3 < 0 || p3 > 100 || p4 < 0 || p4 > 100)
            {
                MessageBox.Show("Las notas deben estar entre 0 y 100");
                return;
            }

            double promedio = (p1 + p2 + p3 + p4) / 4;
            string estado = "";

            if (chkAsistencia.Checked == false)
            {
                estado = "Reprobada por asistencia";
                reprobadas = reprobadas + 1;
            }
            else if (promedio >= 70)
            {
                estado = "Aprobada";
                aprobadas = aprobadas + 1;
            }
            else if (promedio >= 60)
            {
                estado = "En recuperación";
                enRecuperacion = enRecuperacion + 1;
            }
            else
            {
                estado = "Reprobada";
                reprobadas = reprobadas + 1;
            }

            sumaPromedios = sumaPromedios + promedio;
            totalRegistros = totalRegistros + 1;

            lstBoletin.Items.Add(asignatura + " - " + promedio + " - " + estado);

            cmbAsignatura.Text = "";
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            chkAsistencia.Checked = false;




        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (totalRegistros == 0)
            {
                MessageBox.Show("No hay asignaturas registradas");
                return;
            }

            double promedioGeneral = sumaPromedios / totalRegistros;

            lblPromedioGeneral.Text = Convert.ToString(promedioGeneral);
            label15.Text = Convert.ToString(aprobadas);
            label16.Text = Convert.ToString(enRecuperacion);
            label17.Text = Convert.ToString(reprobadas);

            if (reprobadas > 0)
            {
                label14.Text = "Tiene asignaturas reprobadas";
            }
            else if (enRecuperacion > 0)
            {
                label14.Text = "Tiene asignaturas en recuperación";
            }
            else
            {
                label14.Text = "Aprobó todas las asignaturas";
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEstudiante.Text = "";
            rdbMatutina.Checked = false;
            rdbVespertina.Checked = false;

            cmbAsignatura.Text = "";
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            chkAsistencia.Checked = false;

            lstBoletin.Items.Clear();

            lblPromedioGeneral.Text = "";
            label15.Text = "";
            label16.Text = "";
            label17.Text = "";
            label14.Text = "";

            sumaPromedios = 0;
            totalRegistros = 0;
            aprobadas = 0;
            enRecuperacion = 0;
            reprobadas = 0;
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }
    }
}

