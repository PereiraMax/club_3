namespace Club
{
    public class Socio: Persona
    {
      private int numeroSocio;
    private DateTime fechaIngreso;
    private string categoria;
    public Socio(string nombre, string apellido, string email, string telefono, string direccion, long dni, int numeroSocio, DateTime fechaIngreso, string categoria) : base(nombre, apellido, email, telefono, direccion, dni)
    {
        this.NumeroSocio = numeroSocio;
        this.FechaIngreso = fechaIngreso;
        this.Categoria = categoria;
    }
    public Socio()
        {
            this.NumeroSocio = 0;
            this.FechaIngreso = DateTime.Now;
            this.Categoria = "";
        }
        public int NumeroSocio { get => numeroSocio; set => numeroSocio = value; }
    public DateTime FechaIngreso { get => fechaIngreso; set => fechaIngreso = value; }
    public string Categoria { get => categoria; set => categoria = value; }
    }
}
