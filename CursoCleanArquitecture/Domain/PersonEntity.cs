using System.Text.RegularExpressions;

namespace Domain; // un ; aquí significa que todo lo que esta debajo pertenece al namespace domain, por lo que no hace falta {}

//Estas son entidades, centralizan reglas de negocio que dan figura a la aplicación
    public class PersonEntity
    {
        //las reglas de negocio son politicas que tiene una empresa para tomar decisiones
        
        public Guid Id { get; private set; }
        public string Code { get; private set; } = string.Empty;
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PhoneNumber { get; private set; } = string.Empty;

        //Propiedad de utilidad, le dará formato al nombre
        public string FullName => $"{FirstName} {LastName}";
        
        public PersonEntity(string code, string firstName, string lastName, string email, string phoneNumber)
        {
            ValidateCode(code);
            ValidateFirstName(firstName);
            ValidateLastName(lastName);
            ValidateEmail(email);
            ValidatePhoneNumber(phoneNumber);
            
            
            
            Id = Guid.NewGuid();
            Code = code.Trim().ToUpper();
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Email = email.Trim().ToLower();
            PhoneNumber = phoneNumber.Trim();
        }

        public void UpdatePersonalInfo(string firstName, string lastName, string email, string phoneNumber)
        {
            ValidateFirstName(firstName);
            ValidateLastName(lastName);
            ValidateEmail(email);
            ValidatePhoneNumber(phoneNumber);
            
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Email = email.Trim().ToLower();
            PhoneNumber = phoneNumber.Trim();
        }

        //Estos son ejemplos de reglas de negocio
        private void ValidateCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("El Código no puede estar vacío", nameof(code));
            }

            if (code.Trim().Length < 3 || code.Trim().Length > 20)
            {
                throw new ArgumentException("El código no puede ser menor a 3 ni mayor a 20", nameof(code));
            }
        }

        private void ValidateFirstName(string firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new ArgumentException("EL nombre no puede estar vacío");
            }

            if (firstName.Trim().Length < 2 || firstName.Trim().Length > 50)
            {
                throw new ArgumentException("El nombre no puede ser menor a dos caracteres ni mayor a 50");
            }
        }
        
        private void ValidateLastName(string lastName)
        {
            if (string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException("EL apellido no puede estar vacío");
            }

            if (lastName.Trim().Length < 2 || lastName.Trim().Length > 50)
            {
                throw new ArgumentException("El apellido no puede ser menor a dos caracteres ni mayor a 50");
            }
        }


        private void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("EL correo electrónico no puede estar vacío");
            }
            
            if (email.Trim().Length > 100)
            {
                throw new ArgumentException("El correo no puede ser mayor a 100");
            }

            //es universal este patrón
            //el @ hace que sea una cadena literal sin escapes \
            var emailPattern = @"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$";

            if (!Regex.IsMatch(email, emailPattern))
            {
                throw new ArgumentException("El correo es inválido");
            }
        }
        
        private void ValidatePhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException("EL Teléfono no puede estar vacío");
            }

            if (phone.Trim().Length  > 15)
            {
                throw new ArgumentException("El Teléfono no puede ser mayor a 15");
            }
        }


        
    }

