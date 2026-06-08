using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace BusquedaPredios
{
    public partial class Form1 : Form
    {
        private List<Predio> predios = new List<Predio>();
        private PredioRepository repository;

        public Form1()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                // Ajusta la ruta según la ubicación de tu archivo CSV
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "predios.csv");
                repository = new PredioRepository(filePath);
                predios = repository.Predios;
                MostrarDatos(predios);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarDatos(List<Predio> datos)
        {
            dataGridView1.DataSource = datos;
            dataGridView1.AutoResizeColumns();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string columna = comboBox1.SelectedItem?.ToString();
            string criterio = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(columna) || string.IsNullOrEmpty(criterio))
            {
                MessageBox.Show("Seleccione una columna e ingrese un criterio de búsqueda.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var stopwatch = Stopwatch.StartNew();

            // Ordenar por la columna seleccionada
            var sortedList = new List<Predio>(predios);
            Func<Predio, IComparable> keySelector = GetKeySelector(columna);
            SortingAlgorithms.HoareQuickSort(sortedList, keySelector);

            // Buscar usando Binary Search
            Func<Predio, string> searchKeySelector = GetSearchKeySelector(columna);
            List<Predio> resultados = SearchAlgorithms.BinarySearch(
                sortedList,
                searchKeySelector,
                criterio,
                String.Compare
            );

            stopwatch.Stop();
            label1.Text = $"Tiempo: {stopwatch.Elapsed:hh\\:mm\\:ss\\.fff}";

            MostrarDatos(resultados);
        }

        private Func<Predio, IComparable> GetKeySelector(string columna)
        {
            return columna switch
            {
                "NPN" => p => p.NPN,
                "Municipio" => p => p.Municipio,
                "Dirección" => p => p.Direccion,
                "Ficha" => p => p.Ficha,
                _ => throw new ArgumentException("Columna no válida.")
            };
        }

        private Func<Predio, string> GetSearchKeySelector(string columna)
        {
            return columna switch
            {
                "NPN" => p => p.NPN,
                "Municipio" => p => p.Municipio,
                "Dirección" => p => p.Direccion,
                "Ficha" => p => p.Ficha,
                _ => throw new ArgumentException("Columna no válida.")
            };
        }
    }
}