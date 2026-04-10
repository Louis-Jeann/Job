using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public class Cita
        {
            public string ID { get; set; }
            public string Paciente { get; set; }
            public DateTime Fecha { get; set; }
            public string Hora { get; set; }
            public string Especialista { get; set; }
            public string Servicio { get; set; }
            public int Duracion { get; set; }
            public string Terapeuta { get; set; }
            public string Estado { get; set; }
        }
        List<Cita> listaCitas = new List<Cita>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                // ✅ Validar SOLO campos manuales
                if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                    string.IsNullOrWhiteSpace(textBox2.Text) ||
                    string.IsNullOrWhiteSpace(textBox5.Text) ||
                    string.IsNullOrWhiteSpace(textBox6.Text) ||
                    string.IsNullOrWhiteSpace(textBox8.Text))
                {
                    MessageBox.Show("Todos los campos obligatorios deben llenarse");
                    return;
                }

                // Validar ID único
                foreach (var c in listaCitas)
                {
                    if (c.ID == textBox1.Text)
                    {
                        MessageBox.Show("El ID ya existe");
                        return;
                    }
                }

                // Crear cita
                Cita nueva = new Cita();
                nueva.ID = textBox1.Text;
                nueva.Paciente = textBox2.Text;

                // Fecha y hora (convertidas)
                nueva.Fecha = Convert.ToDateTime(textBox3.Text);
                nueva.Hora = textBox4.Text;

                nueva.Especialista = textBox5.Text;
                nueva.Servicio = textBox6.Text;
                nueva.Terapeuta = textBox8.Text;

                // Duración automática
                if (nueva.Servicio == "Masaje")
                    nueva.Duracion = 60;
                else if (nueva.Servicio == "Facial")
                    nueva.Duracion = 45;
                else
                    nueva.Duracion = 30;

                textBox7.Text = nueva.Duracion + " min";

                // Estado automático
                if (nueva.Fecha.Date > DateTime.Now.Date)
                    nueva.Estado = "Vigente";
                else if (nueva.Fecha.Date == DateTime.Now.Date)
                    nueva.Estado = "En proceso";
                else
                    nueva.Estado = "Finalizado";

                textBox10.Text = nueva.Estado;

                // Días restantes
                TimeSpan diferencia = nueva.Fecha - DateTime.Now;
                textBox9.Text = diferencia.Days + " días";

                // Guardar en lista
                listaCitas.Add(nueva);

                // Mostrar en tabla
                dataGridView1.Rows.Add(
                    nueva.ID,
                    nueva.Paciente,
                    nueva.Fecha.ToShortDateString(),
                    nueva.Hora,
                    nueva.Especialista,
                    nueva.Servicio,
                    nueva.Estado
                );

                MessageBox.Show("Cita agregada correctamente");

                // Limpiar campos
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                textBox6.Clear();
                textBox7.Clear();
                textBox8.Clear();
                textBox9.Clear();
                textBox10.Clear();
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            // Validar campo vacío
            if (textBox1.Text == "")
            {
                MessageBox.Show("Ingrese el ID a eliminar");
                return;
            }

            bool encontrado = false;

            for (int i = 0; i < listaCitas.Count; i++)
            {
                if (listaCitas[i].ID == textBox1.Text)
                {
                    listaCitas.RemoveAt(i);
                    dataGridView1.Rows.RemoveAt(i);
                    encontrado = true;
                    break;
                }
            }

            if (encontrado)
            {
                MessageBox.Show("Cita eliminada correctamente");
            }
            else
            {
                MessageBox.Show("El ID no existe");
            }

            // Limpiar campos
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();

            foreach (var c in listaCitas)
            {
                dataGridView1.Rows.Add(
                    c.ID,
                    c.Paciente,
                    c.Fecha.ToShortDateString(),
                    c.Hora,
                    c.Especialista,
                    c.Servicio,
                    c.Estado
                );
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                // Validar SOLO Camp
                if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                    string.IsNullOrWhiteSpace(textBox2.Text) ||
                    string.IsNullOrWhiteSpace(textBox5.Text) ||
                    string.IsNullOrWhiteSpace(textBox6.Text) ||
                    string.IsNullOrWhiteSpace(textBox8.Text))
                {
                    MessageBox.Show("Todos los campos obligatorios deben llenarse");
                    return;
                }

                bool encontrado = false;

                for (int i = 0; i < listaCitas.Count; i++)
                {
                    if (listaCitas[i].ID == textBox1.Text)
                    {
                        // Actualizar datos
                        listaCitas[i].Paciente = textBox2.Text;
                        listaCitas[i].Fecha = Convert.ToDateTime(textBox3.Text);
                        listaCitas[i].Hora = textBox4.Text;
                        listaCitas[i].Especialista = textBox5.Text;
                        listaCitas[i].Servicio = textBox6.Text;
                        listaCitas[i].Terapeuta = textBox8.Text;

                        // Recalcular duración
                        if (listaCitas[i].Servicio == "Masaje")
                            listaCitas[i].Duracion = 60;
                        else if (listaCitas[i].Servicio == "Facial")
                            listaCitas[i].Duracion = 45;
                        else
                            listaCitas[i].Duracion = 30;

                        textBox7.Text = listaCitas[i].Duracion + " min";

                        // Recalcular estado
                        if (listaCitas[i].Fecha.Date > DateTime.Now.Date)
                            listaCitas[i].Estado = "Vigente";
                        else if (listaCitas[i].Fecha.Date == DateTime.Now.Date)
                            listaCitas[i].Estado = "En proceso";
                        else
                            listaCitas[i].Estado = "Finalizado";

                        textBox10.Text = listaCitas[i].Estado;

                        // Días restantes
                        TimeSpan diferencia = listaCitas[i].Fecha - DateTime.Now;
                        textBox9.Text = diferencia.Days + " días";

                        // Actualizar tabla
                        dataGridView1.Rows[i].Cells[0].Value = listaCitas[i].ID;
                        dataGridView1.Rows[i].Cells[1].Value = listaCitas[i].Paciente;
                        dataGridView1.Rows[i].Cells[2].Value = listaCitas[i].Fecha.ToShortDateString();
                        dataGridView1.Rows[i].Cells[3].Value = listaCitas[i].Hora;
                        dataGridView1.Rows[i].Cells[4].Value = listaCitas[i].Especialista;
                        dataGridView1.Rows[i].Cells[5].Value = listaCitas[i].Servicio;
                        dataGridView1.Rows[i].Cells[6].Value = listaCitas[i].Estado;

                        encontrado = true;
                        break;
                    }
                }

                if (encontrado)
                {
                    MessageBox.Show("Cita actualizada correctamente");
                }
                else
                {
                    MessageBox.Show("ID no encontrado");
                }
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (listaCitas.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar");
                return;
            }

            SaveFileDialog guardar = new SaveFileDialog();
            guardar.Filter = "Archivo CSV (*.csv)|*.csv";

            if (guardar.ShowDialog() == DialogResult.OK)
            {
                StreamWriter sw = new StreamWriter(guardar.FileName);

                sw.WriteLine("ID,Paciente,Fecha,Hora,Especialista,Servicio,Estado");

                foreach (var c in listaCitas)
                {
                    sw.WriteLine(
                        c.ID + "," +
                        c.Paciente + "," +
                        c.Fecha.ToShortDateString() + "," +
                        c.Hora + "," +
                        c.Especialista + "," +
                        c.Servicio + "," +
                        c.Estado
                    );
                }

                sw.Close();

                MessageBox.Show("Exportado correctamente");
            }
        }


        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
    }
 
    
    

