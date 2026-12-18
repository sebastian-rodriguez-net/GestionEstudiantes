const REGISTROS_POR_PAGINA = 5;
const SEXOS = { F: "Femenino", M: "Masculino", O: "Otro" };

const MENSAJES = {
    exito: "Listo",
    error: "No se pudo completar",
    revisar: "Revise los datos ingresados",
    sinConexion: "No fue posible comunicarse con el servidor",
    confirmar: "Sí, eliminar",
    cancelar: "Cancelar"
};

// Mensajes
function mostrarMensaje(titulo, texto, icono) {
    Swal.fire({ title: titulo, text: texto, icon: icono });
}

function mostrarExito(texto) {
    mostrarMensaje(MENSAJES.exito, texto, "success");
}

function mostrarError(texto) {
    mostrarMensaje(MENSAJES.error, texto, "error");
}

function mostrarPendientes(mensajes) {
    Swal.fire({ title: MENSAJES.revisar, html: mensajes, icon: "warning" });
}

async function confirmarEliminacion(titulo, texto) {
    const respuesta = await Swal.fire({
        title: titulo,
        text: texto,
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: MENSAJES.confirmar,
        cancelButtonText: MENSAJES.cancelar,
        confirmButtonColor: "#dc3545"
    });

    return respuesta.isConfirmed;
}

// Llama al controlador sin recargar la página
async function enviarPeticion(url, metodo, datos) {
    try {
        const respuesta = await fetch(url, { method: metodo, body: datos });
        const resultado = await respuesta.json();

        if (!respuesta.ok) {
            mostrarError(resultado.Mensaje);
            return null;
        }

        return resultado;
    } catch {
        mostrarError(MENSAJES.sinConexion);
        return null;
    }
}

// Muestra lo que escribió el usuario como texto, no como código
function escapar(texto) {
    const elemento = document.createElement("div");
    elemento.textContent = texto;
    return elemento.innerHTML;
}

// Paginación
function crearPaginacion(contenedor, paginaActual, totalPaginas) {
    let anterior = "";
    let siguiente = "";
    if (paginaActual === 1) anterior = "disabled";
    if (paginaActual === totalPaginas) siguiente = "disabled";

    let botones = `
        <li class="page-item ${anterior}">
            <button type="button" class="page-link" onclick="mostrarPagina(${paginaActual - 1})" ${anterior}>Anterior</button>
        </li>`;

    for (let numero = 1; numero <= totalPaginas; numero++) {
        let activo = "";
        if (numero === paginaActual) activo = "active";

        botones += `
            <li class="page-item ${activo}">
                <button type="button" class="page-link" onclick="mostrarPagina(${numero})">${numero}</button>
            </li>`;
    }

    botones += `
        <li class="page-item ${siguiente}">
            <button type="button" class="page-link" onclick="mostrarPagina(${paginaActual + 1})" ${siguiente}>Siguiente</button>
        </li>`;

    contenedor.innerHTML = botones;
}

// Pasa a minúsculas y quita las tildes para comparar
function normalizar(texto) {
    return String(texto).toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "");
}