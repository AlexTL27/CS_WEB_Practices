namespace Domain
{
    public class PalabraEntity
    {
        public int Id { get; private set; }
        public string Valor { get; private set; } = string.Empty;

        public int? EncontradaPor {  get; private set; }

        //Propiedad de navegación
        public bool EstaEncontrada => EncontradaPor.HasValue;

        PalabraEntity(string valor)
        {
            if (String.IsNullOrEmpty(valor)) 
            {
                throw new ArgumentException("El Código no puede estar vacío", nameof(valor));
            }

            Valor = valor.Trim().ToLowerInvariant();
        }

        //Metodo para registrar que fue encontrada
        public void RegistrarEncontrada(int userId)
        {
            if(userId <= 0)
            {
                throw new ArgumentException(nameof(userId));
            }

            if (EncontradaPor.HasValue)
            {
                throw new InvalidOperationException("La palabra ya fue encontrada.");
            }
            EncontradaPor = userId;
        }

    }
}
