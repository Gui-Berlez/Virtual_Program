

namespace Virtual_Program.Models
{
    public class Produto
    {

        public int Id { get; set; }
        public required string Nome { get; set; } // required quer dize que Nome não pode ser nulo
        public int Quantidade { get; set; }
        public decimal Preco {  get; set; } // decimal é mais preciso do que double, é mais utilizado em valores monetários.


        public Produto() 
        {
            
        }
        public Produto(int id, string nome, int quantidade, decimal preco)
        {
            Id = id;
            Nome = nome;
            Quantidade = quantidade;
            Preco = preco;
        }

    }
}
