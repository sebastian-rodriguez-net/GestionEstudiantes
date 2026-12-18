const NOTA_MINIMA = 5;
const FORMATO_PERIODO = /^20[0-9]{2}-[1-4]$/;

const TEXTOS = {
    nuevo: "Nueva calificación",
    editar: "Editar calificación",
    confirmar: "¿Eliminar calificación?",
    advertencia: "La nota se eliminará de forma permanente. El estudiante no se modifica.",
    seleccione: "Seleccione...",
    sinResultados: "No se encontraron resultados.",
    faltaEstudiante: "Falta seleccionar el estudiante.<br>",
    faltaMateria: "Falta seleccionar la materia.<br>",
    faltaPeriodo: "Falta ingresar el periodo.<br>",
    periodoInvalido: "El periodo debe ser como 2026-1.<br>",
    faltaNota: "Falta ingresar la nota.<br>",
    notaInvalida: "La nota debe estar entre 0 y 10.<br>"
};

const urls = document.getElementById("paginaCalificaciones").dataset;
const tabla = document.getElementById("tablaCalificaciones");
const modal = new bootstrap.Modal(document.getElementById("modalCalificacion"), { focus: false });
const modalNotaMinima = new bootstrap.Modal(document.getElementById("modalNotaMinima"));

let calificaciones = [];
let filtradas = [];
let paginaActual = 1;

async function cargarCalificaciones() {
    const resultado = await enviarPeticion(urls.urlListar, "GET");

    if (resultado) {
        calificaciones = resultado.Datos;
        filtrar(paginaActual);
    }
}

async function cargarListaEstudiantes() {
    const resultado = await enviarPeticion(urls.urlEstudiantes, "GET");

    if (resultado) {
        let opciones = `<option value="">${TEXTOS.seleccione}</option>`;

        for (const estudiante of resultado.Datos) {
            opciones += `<option value="${estudiante.EstudianteId}">${escapar(estudiante.Nombres)} ${escapar(estudiante.Apellidos)}</option>`;
        }

        document.getElementById("EstudianteId").innerHTML = opciones;
    }
}

async function cargarListaMaterias() {
    const resultado = await enviarPeticion(urls.urlMaterias, "GET");

    if (resultado) {
        let opciones = `<option value="">${TEXTOS.seleccione}</option>`;

        for (const materia of resultado.Datos) {
            opciones += `<option value="${materia.MateriaId}">${escapar(materia.Nombre)}</option>`;
        }

        document.getElementById("MateriaId").innerHTML = opciones;
    }
}

// Deja en filtradas las que contienen el texto en la columna elegida
function filtrar(pagina) {
    const campo = document.getElementById("campoFiltro").value;
    const texto = normalizar(document.getElementById("textoFiltro").value);
    filtradas = [];

    for (const calificacion of calificaciones) {
        const columnas = {
            estudiante: calificacion.Nombres + " " + calificacion.Apellidos,
            materia: calificacion.Materia,
            periodo: calificacion.Periodo,
            nota: calificacion.Nota
        };

        if (normalizar(columnas[campo]).includes(texto)) {
            filtradas.push(calificacion);
        }
    }

    mostrarPagina(pagina);
}

function mostrarPagina(pagina) {
    let totalPaginas = Math.ceil(filtradas.length / REGISTROS_POR_PAGINA);
    if (totalPaginas === 0) totalPaginas = 1;
    if (pagina > totalPaginas) pagina = totalPaginas;
    paginaActual = pagina;

    const inicio = (pagina - 1) * REGISTROS_POR_PAGINA;
    let filas = "";

    for (let i = inicio; i < inicio + REGISTROS_POR_PAGINA && i < filtradas.length; i++) {
        const calificacion = filtradas[i];

        let color = "text-bg-success";
        if (calificacion.Nota < NOTA_MINIMA) color = "text-bg-danger";

        filas += `
            <tr>
                <td class="ps-4 fw-semibold">${escapar(calificacion.Nombres)} ${escapar(calificacion.Apellidos)}</td>
                <td>${escapar(calificacion.Materia)}</td>
                <td>${escapar(calificacion.Periodo)}</td>
                <td><span class="badge ${color}">${calificacion.Nota}</span></td>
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

    if (filtradas.length === 0) {
        filas = `<tr><td colspan="5" class="text-center text-muted py-4">${TEXTOS.sinResultados}</td></tr>`;
    }

    let total = calificaciones.length + " registradas";
    if (filtradas.length < calificaciones.length) total = filtradas.length + " de " + total;

    tabla.innerHTML = filas;
    document.getElementById("totalCalificaciones").textContent = total;
    crearPaginacion(document.getElementById("paginacion"), paginaActual, totalPaginas);
}

function nuevo() {
    document.getElementById("formCalificacion").reset();
    document.getElementById("CalificacionId").value = "";
    document.getElementById("tituloModal").textContent = TEXTOS.nuevo;
    modal.show();
}

function editar(posicion) {
    const calificacion = filtradas[posicion];

    document.getElementById("CalificacionId").value = calificacion.CalificacionId;
    document.getElementById("EstudianteId").value = calificacion.EstudianteId;
    document.getElementById("MateriaId").value = calificacion.MateriaId;
    document.getElementById("Periodo").value = calificacion.Periodo;
    document.getElementById("Nota").value = calificacion.Nota;
    document.getElementById("tituloModal").textContent = TEXTOS.editar;
    modal.show();
}

function validarCalificacion() {
    const estudiante = document.getElementById("EstudianteId").value;
    const materia = document.getElementById("MateriaId").value;
    const periodo = document.getElementById("Periodo").value;
    const nota = document.getElementById("Nota").value;
    let mensajes = "";

    if (estudiante === "") mensajes += TEXTOS.faltaEstudiante;
    if (materia === "") mensajes += TEXTOS.faltaMateria;

    if (periodo === "") {
        mensajes += TEXTOS.faltaPeriodo;
    } else if (!FORMATO_PERIODO.test(periodo)) {
        mensajes += TEXTOS.periodoInvalido;
    }

    if (nota === "") {
        mensajes += TEXTOS.faltaNota;
    } else if (nota < 0 || nota > 10) {
        mensajes += TEXTOS.notaInvalida;
    }

    if (mensajes !== "") {
        mostrarPendientes(mensajes);
        return false;
    }

    return true;
}

async function guardar() {
    if (!validarCalificacion()) {
        return;
    }

    // Sin id es una calificación nueva; con id se actualiza
    let url = urls.urlActualizar;
    let metodo = "PUT";

    if (document.getElementById("CalificacionId").value === "") {
        url = urls.urlCrear;
        metodo = "POST";
    }

    const datos = new FormData(document.getElementById("formCalificacion"));
    const resultado = await enviarPeticion(url, metodo, datos);

    if (resultado) {
        modal.hide();
        mostrarExito(resultado.Mensaje);
        cargarCalificaciones();
    }
}

async function eliminar(posicion) {
    const calificacion = filtradas[posicion];
    const texto = `${calificacion.Nombres} ${calificacion.Apellidos} - ${calificacion.Materia} (${calificacion.Periodo}). ${TEXTOS.advertencia}`;
    const confirmado = await confirmarEliminacion(TEXTOS.confirmar, texto);

    if (!confirmado) {
        return;
    }

    const token = document.querySelector('[name="__RequestVerificationToken"]').value;
    const datos = new FormData();
    datos.append("calificacionId", calificacion.CalificacionId);
    datos.append("__RequestVerificationToken", token);

    const resultado = await enviarPeticion(urls.urlEliminar, "DELETE", datos);

    if (resultado) {
        mostrarExito(resultado.Mensaje);
        cargarCalificaciones();
    }
}

async function consultarNotaMinima() {
    const resultado = await enviarPeticion(urls.urlNotaMinima, "GET");

    if (!resultado) {
        return;
    }

    let filas = "";

    for (const calificacion of resultado.Datos) {
        filas += `
            <tr>
                <td>${escapar(calificacion.Documento)}</td>
                <td>${escapar(calificacion.Nombres)} ${escapar(calificacion.Apellidos)}</td>
                <td>${calificacion.Edad}</td>
                <td>${SEXOS[calificacion.Sexo]}</td>
                <td>${escapar(calificacion.Curso)}</td>
                <td>${escapar(calificacion.Materia)}</td>
                <td>${escapar(calificacion.Periodo)}</td>
                <td>${calificacion.Nota}</td>
            </tr>`;
    }

    document.getElementById("tablaNotaMinima").innerHTML = filas;
    modalNotaMinima.show();
}

cargarCalificaciones();
cargarListaEstudiantes();
cargarListaMaterias();

new bootstrap.Tooltip(document.getElementById("paginaCalificaciones"), { selector: "[data-bs-toggle='tooltip']", trigger: "hover" });