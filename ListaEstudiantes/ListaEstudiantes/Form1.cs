using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ListaEstudiantes
{
    public partial class Form1 : Form
    {
        List<Estudiante> listaEstudiantes = new List<Estudiante>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatricula.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtCarrera.Text))
            {
                MessageBox.Show("Debe completar todos los campos.");
                return;
            }

            Estudiante nuevo = new Estudiante()
            {
                Matricula = txtMatricula.Text,
                Nombre = txtNombre.Text,
                Carrera = txtCarrera.Text
            };

            listaEstudiantes.Add(nuevo);
            ActualizarLista();
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Estudiantes.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un estudiante para eliminar.");
                return;
            }

            int indice = Estudiantes.SelectedIndex;
            listaEstudiantes.RemoveAt(indice);
            ActualizarLista();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string matricula = txtMatricula.Text;
            Estudiante encontrado = listaEstudiantes.Find(est => est.Matricula == matricula);

            if (encontrado != null)
            {
                MessageBox.Show($"Estudiante encontrado:\n\nNombre: {encontrado.Nombre}\nCarrera: {encontrado.Carrera}");
            }
            else
            {
                MessageBox.Show("No se encontró un estudiante con esa matrícula.");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (Estudiantes.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un estudiante para editar.");
                return;
            }

            Estudiante seleccionado = Estudiantes.SelectedItem as Estudiante;
            if (seleccionado == null) return;

            txtMatricula.Text = seleccionado.Matricula;
            txtNombre.Text = seleccionado.Nombre;
            txtCarrera.Text = seleccionado.Carrera;

            int indice = Estudiantes.SelectedIndex;
            listaEstudiantes.RemoveAt(indice);
            ActualizarLista();
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            OrdenarPorNombre();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarEnArchivo();
        }

        private void ActualizarLista()
        {
            Estudiantes.Items.Clear();
            foreach (Estudiante est in listaEstudiantes)
            {
                Estudiantes.Items.Add(est);
            }
            lblTotal.Text = $"Total: {listaEstudiantes.Count}";
        }

        private void LimpiarCampos()
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtCarrera.Clear();
        }

        private void OrdenarPorNombre()
        {
            listaEstudiantes.Sort((x, y) => x.Nombre.CompareTo(y.Nombre));
            ActualizarLista();
        }

        private void GuardarEnArchivo()
        {
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter("estudiantes.txt"))
            {
                foreach (Estudiante est in listaEstudiantes)
                {
                    writer.WriteLine($"{est.Matricula},{est.Nombre},{est.Carrera}");
                }
            }
            MessageBox.Show("Lista guardada en 'estudiantes.txt'");
        }
    }
}