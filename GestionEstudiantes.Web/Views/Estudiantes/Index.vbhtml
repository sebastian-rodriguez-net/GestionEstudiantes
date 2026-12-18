@Code
    ViewData("Title") = "Estudiantes"
End Code

<div id="paginaEstudiantes"
     data-url-listar="@Url.Action("Listar")"
     data-url-crear="@Url.Action("Crear")"
     data-url-actualizar="@Url.Action("Actualizar")"
     data-url-eliminar="@Url.Action("Eliminar")">

    <div class="card shadow border-0 text-bg-primary mb-4 encabezado">
        <div class="card-body d-flex flex-wrap justify-content-between align-items-center gap-3 p-4">
            <div>
                <h1 class="h3 mb-1"><i class="bi bi-people-fill me-2"></i>Estudiantes</h1>
                <p class="mb-0 opacity-75">Registra, consulta y actualiza la información de los estudiantes.</p>
            </div>
            <button type="button" class="btn btn-light fw-semibold shadow-sm" onclick="nuevo()"><i class="bi bi-person-plus-fill me-1"></i>Nuevo estudiante</button>
        </div>
    </div>

    <div class="card shadow border-0 mb-4">
        <div class="card-body row g-3 px-4">
            <div class="col-md-4">
                <label for="campoFiltro" class="form-label">Filtrar por</label>
                <select class="form-select" id="campoFiltro" onchange="filtrar(1)">
                    <option value="estudiante">Estudiante</option>
                    <option value="documento">Documento</option>
                    <option value="edad">Edad</option>
                    <option value="sexo">Sexo</option>
                    <option value="curso">Curso</option>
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
            <span id="totalEstudiantes" class="badge rounded-pill text-bg-primary"></span>
        </div>
        <div class="table-responsive">
            <table class="table table-hover align-middle mb-0">
                <thead class="table-light">
                    <tr>
                        <th class="ps-4">Estudiante</th>
                        <th>Documento</th>
                        <th>Edad</th>
                        <th>Sexo</th>
                        <th>Curso</th>
                        <th class="text-end pe-4">Acciones</th>
                    </tr>
                </thead>
                <tbody id="tablaEstudiantes"></tbody>
            </table>
        </div>
        <div class="card-footer bg-white d-flex justify-content-center py-3">
            <nav aria-label="Paginación de estudiantes">
                <ul class="pagination mb-0" id="paginacion"></ul>
            </nav>
        </div>
    </div>
</div>

<div class="modal fade" id="modalEstudiante" tabindex="-1" aria-labelledby="tituloModal" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content border-0 shadow-lg">
            <form id="formEstudiante" novalidate>
                @Html.AntiForgeryToken()
                <input type="hidden" id="EstudianteId" name="EstudianteId" />

                <div class="modal-header text-bg-primary encabezado">
                    <h5 class="modal-title" id="tituloModal">Estudiante</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>

                <div class="modal-body row g-3">
                    <div class="col-md-4">
                        <label for="Documento" class="form-label">Documento</label>
                        <input type="text" class="form-control" id="Documento" name="Documento" maxlength="20" required />
                    </div>
                    <div class="col-md-4">
                        <label for="Nombres" class="form-label">Nombres</label>
                        <input type="text" class="form-control" id="Nombres" name="Nombres" maxlength="80" required />
                    </div>
                    <div class="col-md-4">
                        <label for="Apellidos" class="form-label">Apellidos</label>
                        <input type="text" class="form-control" id="Apellidos" name="Apellidos" maxlength="80" required />
                    </div>
                    <div class="col-md-4">
                        <label for="Edad" class="form-label">Edad</label>
                        <input type="number" class="form-control" id="Edad" name="Edad" min="3" max="100" required />
                    </div>
                    <div class="col-md-4">
                        <label for="Sexo" class="form-label">Sexo</label>
                        <select class="form-select" id="Sexo" name="Sexo" required>
                            <option value="">Seleccione...</option>
                            <option value="F">Femenino</option>
                            <option value="M">Masculino</option>
                            <option value="O">Otro</option>
                        </select>
                    </div>
                    <div class="col-md-4">
                        <label for="Curso" class="form-label">Curso</label>
                        <input type="text" class="form-control" id="Curso" name="Curso" maxlength="20" required />
                    </div>
                    <div class="col-12">
                        <label for="Correo" class="form-label">Correo (opcional)</label>
                        <input type="email" class="form-control" id="Correo" name="Correo" maxlength="120" />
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

@Section scripts
    <script src="~/Scripts/app/estudiantes.js"></script>
End Section
