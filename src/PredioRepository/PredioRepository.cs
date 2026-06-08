using System;
using System.Collections.Generic;
using System.IO;

namespace BusquedaPredios
{
    public class PredioRepository
    {
        public List<Predio> Predios { get; private set; }

        public PredioRepository(string filePath)
        {
            Predios = new List<Predio>();
            LoadPrediosFromFile(filePath);
        }

        private void LoadPrediosFromFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("El archivo no existe.");
                }

                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines.Skip(1)) // Saltar encabezado
                {
                    var parts = line.Split(',');
                    if (parts.Length >= 4)
                    {
                        Predios.Add(new Predio(
                            parts[0].Trim(),
                            parts[1].Trim(),
                            parts[2].Trim(),
                            parts[3].Trim()
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al cargar el archivo: {ex.Message}");
            }
        }
    }
}