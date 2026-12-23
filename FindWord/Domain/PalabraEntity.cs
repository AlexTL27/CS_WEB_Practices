namespace Domain
{
    public class PalabraEntity
    {
        public int Id { get; private set; }
        public string Valor { get; private set; } = string.Empty;

        public int? EncontradaPor {  get; private set; }

        //Propiedad de navegación
        public UsuarioEntity? ClaimedByUser { get; set; }

        public PalabraEntity(string valor)
        {
            if (String.IsNullOrEmpty(valor)) 
            {
                throw new ArgumentException("El Código no puede estar vacío", nameof(valor));
            }

            Valor = valor.Trim().ToLowerInvariant();
        }

        //Metodo para registrar que fue encontrada
        public bool RegistrarEncontrada(int userId)
        {
            if(userId <= 0)
            {
                throw new ArgumentException("Id Inválido");
            }

            if (EncontradaPor.HasValue)
            {
                return false;
            }
            EncontradaPor = userId;
            return true;
        }

        public static string Normalizar(string palabra)
        {

            if (string.IsNullOrWhiteSpace(palabra))
            {
                throw new ArgumentException("La palabra no puede estar vacía");
            }
            palabra = palabra.Trim().ToLower();

            if (palabra.Length < 2)
            {
                throw new ArgumentException("No puedes enviar solo una letra");
            }
            return palabra;
        }

    }
}
