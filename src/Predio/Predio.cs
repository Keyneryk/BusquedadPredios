namespace BusquedaPredios
{
    public class Predio
    {
        public string NPN { get; set; }
        public string Municipio { get; set; }
        public string Direccion { get; set; }
        public string Ficha { get; set; }

        public Predio(string npn, string municipio, string direccion, string ficha)
        {
            NPN = npn;
            Municipio = municipio;
            Direccion = direccion;
            Ficha = ficha;
        }

        public override string ToString()
        {
            return $"{NPN}, {Municipio}, {Direccion}, {Ficha}";
        }
    }
}
