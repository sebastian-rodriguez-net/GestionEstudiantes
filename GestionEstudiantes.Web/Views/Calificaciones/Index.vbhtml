@Code
    ViewData("Title") = "Calificaciones"
End Code

<div id="paginaCalificaciones"
     data-url-listar="@Url.Action("Listar")"
     data-url-crear="@Url.Action("Crear")"
     data-url-actualizar="@Url.Action("Actualizar")"
     data-url-eliminar="@Url.Action("Eliminar")"
     data-url-materias="@Url.Action("ListarMaterias")"
     data-url-nota-minima="@Url.Action("ListarConNotaMinima")"
     data-url-estudiantes="@Url.Action("Listar", "Estudiantes")">

    <div class="card shadow border-0 text-bg-primary mb-4 encabezado">
        <div class="card-body d-flex flex-wrap justify-content-between align-items-center gap-3 p-4">
            <div>
                <h1 class="h3 mb-1"><i class="bi bi-journal-check me-2"></i>Calificaciones</h1>
                <p class="mb-0 opacity-75">Registra, consulta y actualiza las notas de los estudiantes.</p>
            </div>
            <div class="d-flex flex-wrap gap-2">
                <button type="button" class="btn btn-outline-light fw-semibold" onclick="consultarNotaMinima()" data-bs-toggle="tooltip" title="Consulta los estudiantes con notas iguales o superiores a 5"><i class="bi bi-funnel-fill me-1"></i>Notas desde 5</button>
                <button type="button" class="btn btn-light fw-semibold shadow-sm" onclick="nuevo()"><i class="bi bi-plus-circle-fill me-1"></i>Nueva calificación</button>
            </div>
        </div>
    </div>

    <div class="card shadow border-0 mb-4">
        <div class="card-body row g-3 px-4">
            <div class="col-md-4">
                <label for="campoFiltro" class="form-label">Filtrar por</label>
                <select class="form-select" id="campoFiltro" onchange="filtrar(1)">
                    <option value="estudiante">Estudiante</option>
                    <option value="materia">Materia</option>
                    <option value="periodo">Periodo</option>
                    <option value="nota">Nota</option>
                </select>
            </div>
            <div class="col-md-8">
                <label for="textoFiltro" class="form-label">Valor</label>
                <input type="search" class="form-control" id="textoFiltro" placeholder="Escriba para filtrar..." oninput="filtrar(1)" />
            </div>
        </div>
    </div>

    <div class="card shadow border-0">
        <div class="card-header bg-white d-flex justify-content-between align-items-center py-3 px-4">
            <h2 class="h5 mb-0"><i class="bi bi-list-ul me-2"></i>Listado</h2>
            <span id="totalCalificaciones" class="badge rounded-pill text-bg-primary"></span>
        </div>
        <div class="table-responsive">
            <table class="table table-hover align-middle mb-0">
                <thead class="table-light">
                    <tr>
                        <th class="ps-4">Estudiante</th>
                        <th>Materia</th>
                        <th>Periodo</th>
                        <th>Nota</th>
                        <th class="text-end pe-4">Acciones</th>
                    </tr>
                </thead>
                <tbody id="tablaCalificaciones"></tbody>
            </table>
        </div>
        <div class="card-footer bg-white d-flex justify-content-center py-3">
            <nav aria-label="Paginación de calificaciones">
                <ul class="pagination mb-0" id="paginacion"></ul>
            </nav>
        </div>
    </div>
</div>

<div class="modal fade" id="modalCalificacion" tabindex="-1" aria-labelledby="tituloModal" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content border-0 shadow-lg">
            <form id="formCalificacion" novalidate>
                @Html.AntiForgeryToken()
                <input type="hidden" id="CalificacionId" name="CalificacionId" />

                <div class="modal-header text-bg-primary encabezado">
                    <h5 class="modal-title" id="tituloModal">Calificación</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>

                <div class="modal-body row g-3">
                    <div class="col-md-6">
                        <label for="EstudianteId" class="form-label">Estudiante</label>
                        <select class="form-select" id="EstudianteId" name="EstudianteId" required></select>
                    </div>
                    <div class="col-md-6">
                        <label for="MateriaId" class="form-label">Materia</label>
                        <select class="form-select" id="MateriaId" name="MateriaId" required></select>
                    </div>
                    <div class="col-md-6">
                        <label for="Periodo" class="form-label">Periodo</label>
                        <input type="text" class="form-control" id="Periodo" name="Periodo" maxlength="6" placeholder="2026-1" required />
                    </div>
                    <div class="col-md-6">
                        <label for="Nota" class="form-label">Nota (0 a 10)</label>
                        <input type="number" class="form-control" id="Nota" name="Nota" min="0" max="10" step="0.01" required />
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal"><i class="bi bi-x-lg me-1"></i>Cancelar</button>
                    <button type="button" class="btn btn-primary" onclick="guardar()"><i class="bi bi-check-lg me-1"></i>Guardar</button>
                </div>
            </form>
        </div>
    </div>
</div>

<div class="modal fade" id="modalNotaMinima" tabindex="-1" aria-labelledby="tituloNotaMinima" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable modal-xl">
        <div class="modal-content border-0 shadow-lg">
            <div class="modal-header text-bg-primary encabezado">
                <h5 class="modal-title" id="tituloNotaMinima">Notas mayores o iguales a 5</h5>
                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Cerrar"></button>
            </div>

            <div class="modal-body table-responsive">
                <table class="table table-hover align-middle mb-0">
                    <thead class="table-light">
                        <tr>
                            <th>Documento</th>
                            <th>Estudiante</th>
                            <th>Edad</th>
                            <th>Sexo</th>
                            <th>Curso</th>
                            <th>Materia</th>
                            <th>Periodo</th>
                            <th>Nota</th>
                        </tr>
                    </thead>
                    <tbody id="tablaNotaMinima"></tbody>
                </table>
            </div>
        </div>
    </div>
</div>

@Section scripts
    <script src="~/Scripts/app/Calificaciones.js"></script>
End Section