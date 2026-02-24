namespace Projeto_Aprendizes.Models
{
    public class JovensAprendizes
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Setor { get; set; }
        public bool Disponibilidade { get; set; }
        public enum Turno { Manhã, Tarde }
            
    }
}
