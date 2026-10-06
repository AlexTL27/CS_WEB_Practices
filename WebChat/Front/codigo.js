document.addEventListener('DOMContentLoaded', () => {

    const url = "https://localhost:5238/";
    let UserName = "Anonimo";

    // Abrir modal para poner un nombre
    const modal = document.getElementById("contenedor-modal-nombre");
    const inputNombre = document.getElementById("name-input");
    const btnGuardar = document.getElementById("btn-guardar");

    modal.style.display = "flex";


    btnGuardar.addEventListener("click", (e) => {
        
        if(!inputNombre.value.trim()) return;

        UserName = inputNombre.value.trim().slice(0, 20);
        modal.style.display = "none";
    });




    function crearMensaje(usuario ,texto, tipo){
        const contenedor = document.getElementById('contenedor-chats');
        let template;


        if (tipo === "recibido"){
            template = document.getElementById('tpl-recibido');
        }
        else if (tipo === "enviado"){
            template = document.getElementById('tpl-enviado')
        }
        else{
            return;
        }
        let usermsj = `${usuario}: ${texto}`


        const clon = template.content.cloneNode(true);
        clon.querySelector('.texto-mensaje').textContent = usermsj;

        contenedor.appendChild(clon);
        contenedor.appendChild(document.createElement('br'));
    }



    // Función para recibir los ultimos 50 mensajes y mapearlos
    async function obtenerMensajes() {
        try{
            const respuesta = await fetch(url+"api/EnviarMensajes")
            
            if (!respuesta.ok){
                throw new Error("Ocurrio u error al obtener los datos")
            }

            const datos = await respuesta.json();

            //imprimirlos
           datos.mensajes.forEach((msj) => {
                crearMensaje(msj.usuario,msj.texto, "recibido")
           });

        }
        catch (error){
             console.log("Error:", error);
        }

    }


    const conexion = new signalR.HubConnectionBuilder()
        .withUrl(url+"chat")
        .withAutomaticReconnect()
        .build();

    async function iniciarChat() {
        try{
            await conexion.start();
            console.log("Conectado exitosamente al ChatHub");
        }
        catch (error) {
            console.error("Error al conectar:", error);

        }
    }

    conexion.on("ReceiveMessage", (mensaje) => {
    // Extraer propiedades soportando mayúsculas o minúsculas por serialización JSON
    const usuario = mensaje.usuario || mensaje.Usuario || "Anónimo";
    const texto = mensaje.texto || mensaje.Texto || "";

    if (usuario != UserName) crearMensaje(usuario, texto, "recibido");
});


    async function EnviarMensajes(mensaje) {
        
       try{

            await conexion.invoke("SendMessage", {Usuario: UserName,Texto: mensaje});
            
            // Limpiar el campo del mensaje
            document.getElementById('input-mensaje').value = '';


            //Pintar el mensaje
            crearMensaje(UserName,mensaje,'enviado');
        }
        catch (error) {
        console.error("Error al enviar el mensaje por SignalR:", error);
        }
    }

    document.getElementById("form-mensaje").addEventListener('submit',(e) => {
        e.preventDefault();

        //Obtener el texto del form
        const mensaje = document.getElementById("input-mensaje");

        if (mensaje.value.trim() === "")  return;
        

       EnviarMensajes(mensaje.value);

    });

    //Al iniciar se llama a
    obtenerMensajes();

    //despues de inizializara el chat hub
    iniciarChat();
})

