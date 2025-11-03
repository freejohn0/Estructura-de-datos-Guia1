using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaEstudiantes
{
    public class Estudiante
    {
        public string Matricula { get; set; }
        public string Nombre { get; set; }
        public string Carrera { get; set; }
        public override string ToString()
        {
            return $"{Matricula} - {Nombre} ({Carrera})";
        }
    }
}