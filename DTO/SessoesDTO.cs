namespace API_CINESENAI.DTO
{
    namespace API_CINESENAI.DTO
    {
        public class SessoesDTO
        {
            public Guid FilmeId { get; set; }

            public Guid SalaId { get; set; }

            public DateTime Inicio { get; set; }

            public DateTime Fim { get; set; }

            public decimal Preco { get; set; }
        }
    }
}
