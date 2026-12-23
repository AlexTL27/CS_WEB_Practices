using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace Domain
{
    public class UsuarioEntity
    {
        public int Id { get; private set; }

        public string AccessCode { get; private set; } = string.Empty;

        //Propiedad de navegacion
        public ICollection<PalabraEntity> PalabrasReclamadas {  get; private set; } = new List<PalabraEntity>();

        private UsuarioEntity(){}


        public static UsuarioEntity Create()
        {
            StringBuilder sb = new StringBuilder();
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            
            for (int i = 0; i < 10; i++)
            {
                sb.Append(chars[RandomNumberGenerator.GetInt32(chars.Length)]);
            }
            
            return new UsuarioEntity
            {
                AccessCode = sb.ToString(),
            };
        }
    }


    
}
