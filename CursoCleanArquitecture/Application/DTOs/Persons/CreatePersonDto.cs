using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Persons
{
    //En sistemas robustos, la informacion de un formulario por ejemplo, puede ser diferente a la entidad, y pueden haber campos extras
    //Entonces usamos un Data Transfer Object para poder usar esos objetos
    public class CreatePersonDto
    {
        //Un DTO no tiene nada mas que campos, ademas como no es lógica de negocío se pone en la capa application

        //NO es incorrecto modificar la entidad principal si la logica evoluciona
        public string Code { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber {  get; set; } = string.Empty;

    }
}
