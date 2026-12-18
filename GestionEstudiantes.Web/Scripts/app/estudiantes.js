const TEXTOS = {
    nuevo: "Nuevo estudiante",
    editar: "Editar estudiante",
    confirmar: "¿Eliminar estudiante?",
    advertencia: "se eliminará de forma permanente. Si tiene calificaciones, no se podrá eliminar.",
    sinResultados: "No se encontraron resultados.",
    faltaDocumento: "Falta ingresar el documento.<br>",
    faltaNombres: "Falta ingresar los nombres.<br>",
    faltaApellidos: "Falta ingresar los apellidos.<br>",
    faltaEdad: "Falta ingresar la edad.<br>",
    edadInvalida: "La edad debe ser un número entero entre 3 y 100.<br>",
    faltaSexo: "Falta seleccionar el sexo.<br>",
    faltaCurso: "Falta ingresar el curso.<br>",
    correoInvalido: "El correo no es válido.<br>"
};

// Las direcciones vienen de los atributos data-url de la vista
const urls = document.getElementById("paginaEstudiantes").dataset;
const tabla = document.getElementById("tablaEstudiantes");
const modal = new bootstrap.Modal(document.getElementById("modalEstudiante"), { focus: false });

let estudiantes = [];
let filtrados = [];
let paginaActual = 1;

async function cargarEstudiantes() {
    const resultado = await enviarPeticion(urls.urlListar, "GET");

    if (resultado) {
        estudiantes = resultado.Datos;
        filtrar(paginaActual);
    }
}

// Deja en filtrados los que contienen el texto en la columna elegida
function filtrar(pagina) {
    const campo = document.getElementById("campoFiltro").value;
    const texto = normalizar(document.getElementById("textoFiltro").value);
    filtrados = [];

    for (const estudiante of estudiantes) {
        const columnas = {
            estudiante: estudiante.Nombres + " " + estudiante.Apellidos,
            documento: estudiante.Documento,
            edad: estudiante.Edad,
            sexo: SEXOS[estudiante.Sexo],
            curso: estudiante.Curso
        };

        if (normalizar(columnas[campo]).includes(texto)) {
            filtrados.push(estudiante);
        }
    }

    mostrarPagina(pagina);
}

function mostrarPagina(pagina) {
    let totalPaginas = Math.ceil(filtrados.length / REGISTROS_POR_PAGINA);
    if (totalPaginas === 0) totalPaginas = 1;
    if (pagina > totalPaginas) pagina = totalPaginas;
    paginaActual = pagina;

    const inicio = (pagina - 1) * REGISTROS_POR_PAGINA;
    let filas = "";

    for (let i = inicio; i < inicio + REGISTROS_POR_PAGINA && i < filtrados.length; i++) {
        const estudiante = filtrados[i];
        const iniciales = estudiante.Nombres.charAt(0) + estudiante.Apellidos.charAt(0);

        let correo = estudiante.Correo;
        if (correo === null) correo = "Sin correo";

        filas += `
            <tr>
                <td class="ps-4">
                    <div class="d-flex align-items-center gap-3">
                        <span class="avatar">${escapar(iniciales)}</span>
                        <div>
                            <div class="fw-semibold">${escapar(estudiante.Nombres)} ${escapar(estudiante.Apellidos)}</div>
                            <small class="text-muted">${escapar(correo)}</small>
                        </div>
                    </div>
                </td>
                <td>${escapar(estudiante.Documento)}</td>
                <td>${estudiante.Edad}</td>
                <td>${SEXOS[estudiante.Sexo]}</td>
                <td><span class="badge text-bg-light border">${escapar(estudiante.Curso)}</span></td>
                <td class="text-end pe-4">
                    <button type="button" class="btn btn-sm btn-outline-primary" onclick="editar(${i})"
                            data-bs-toggle="tooltip" title="Editar" aria-label="Editar">
                        <i class="bi bi-pencil-square"></i>
                    </button>
                    <button type="button" class="btn btn-sm btn-outline-danger" onclick="eliminar(${i})"
                            data-bs-toggle="tooltip" title="Eliminar" aria-label="Eliminar">
                        <i class="bi bi-trash"></i>
                    </button>
                </td>
            </tr>`;
    }

    if (filtrados.length === 0) {
        filas = `<tr><td colspan="6" class="text-center text-muted py-4">${TEXTOS.sinResultados}</td></tr>`;
    }

    let total = estudiantes.length + " registrados";
    if (filtrados.length < estudiantes.length) total = filtrados.length + " de " + total;

    tabla.innerHTML = filas;
    document.getElementById("totalEstudiantes").textContent = total;
    crearPaginacion(document.getElementById("paginacion"), paginaActual, totalPaginas);
}

function nuevo() {
    document.getElementById("formEstudiante").reset();
    document.getElementById("EstudianteId").value = "";
    document.getElementById("tituloModal").textContent = TEXTOS.nuevo;
    modal.show();
}

function editar(posicion) {
    const estudiante = filtrados[posicion];

    document.getElementById("EstudianteId").value = estudiante.EstudianteId;
    document.getElementById("Documento").value = estudiante.Documento;
    document.getElementById("Nombres").value = estudiante.Nombres;
    document.getElementById("Apellidos").value = estudiante.Apellidos;
    document.getElementById("Edad").value = estudiante.Edad;
    document.getElementById("Sexo").value = estudiante.Sexo;
    document.getElementById("Curso").value = estudiante.Curso;
    document.getElementById("Correo").value = estudiante.Correo;
    document.getElementById("tituloModal").textContent = TEXTOS.editar;
    modal.show();
}

function validarEstudiante() {
    const documento = document.getElementById("Documento").value.trim();
    const nombres = document.getElementById("Nombres").value.trim();
    const apellidos = document.getElementById("Apellidos").value.trim();
    const edad = document.getElementById("Edad").value;
    const sexo = document.getElementById("Sexo").value;
    const curso = document.getElementById("Curso").value.trim();
    const correoValido = document.getElementById("Correo").checkValidity();
    let mensajes = "";

    if (documento === "") mensajes += TEXTOS.faltaDocumento;
    if (nombres === "") mensajes += TEXTOS.faltaNombres;
    if (apellidos === "") mensajes += TEXTOS.faltaApellidos;

    if (edad === "") {
        mensajes += TEXTOS.faltaEdad;
    } else if (!Number.isInteger(Number(edad)) || edad < 3 || edad > 100) {
        mensajes += TEXTOS.edadInvalida;
    }

    if (sexo === "") mensajes += TEXTOS.faltaSexo;
    if (curso === "") mensajes += TEXTOS.faltaCurso;
    if (!correoValido) mensajes += TEXTOS.correoInvalido;

    if (mensajes !== "") {
        mostrarPendientes(mensajes);
        return false;
    }

    return true;
}

async function guardar() {
    if (!validarEstudiante()) {
        return;
    }

    // Sin id es un estudiante nuevo; con id se actualiza
    let url = urls.urlActualizar;
    let metodo = "PUT";

    if (document.getElementById("EstudianteId").value === "") {
        url = urls.urlCrear;
        metodo = "POST";
    }

    const datos = new FormData(document.getElementById("formEstudiante"));
    const resultado = await enviarPeticion(url, metodo, datos);

    if (resultado) {
        modal.hide();
        mostrarExito(resultado.Mensaje);
        cargarEstudiantes();
    }
}

async function eliminar(posicion) {
    const estudiante = filtrados[posicion];
    const texto = `${estudiante.Nombres} ${estudiante.Apellidos} ${TEXTOS.advertencia}`;
    const confirmado = await confirmarEliminacion(TEXTOS.confirmar, texto);

    if (!confirmado) {
        return;
    }

    const token = document.querySelector('[name="__RequestVerificationToken"]').value;
    const datos = new FormData();
    datos.append("estudianteId", estudiante.EstudianteId);
    datos.append("__RequestVerificationToken", token);

    const resultado = await enviarPeticion(urls.urlEliminar, "DELETE", datos);

    if (resultado) {
        mostrarExito(resultado.Mensaje);
        cargarEstudiantes();
    }
}

cargarEstudiantes();

// Tooltips de los botones de cada fila
new bootstrap.Tooltip(tabla, { selector: "[data-bs-toggle='tooltip']", trigger: "hover" });