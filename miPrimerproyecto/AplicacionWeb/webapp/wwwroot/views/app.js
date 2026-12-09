var formActivo = "";
document.addEventListener("DOMContentLoaded", e => {
    mnxAcademica.addEventListener("click", event => {
        event.preventDefault();
        const enlace = event.target.closest("[data-form]");
        if (enlace) abrirVentana(enlace.dataset.form);
    });
});

function abrirVentana(form) {
    if (!form) return;
    if (form === "busqueda_matricula") { abrirConsultaMatricula(); return; }
    if (form === "periodo" || form === "matricula") { abrirModuloAcademico(form); return; }
    let $ventana = $(`#${form}`); //#alumno, #materia, #docente, etc.
    if ($ventana.find("form").length > 0) {
        $ventana.show();
    } else {
        let url = `/views/${form}.html`;
        fetch(url).then(resp => resp.text()).then(vista => {
            $ventana.html(vista).draggable();
            cerrarVentana();
        });
    }
}
function cerrarVentana(){
    $('.btn-close').click(e => {
        console.log(e.target.dataset.form, e.target.dataset);
        $(`#${e.target.dataset.form}`).hide();
    });
}

async function obtenerDatos(buscar = '', form='Alumnos') {
    const respuesta = await fetch(`/api/${form}/buscar?buscar=${buscar}`, {
        method: "GET",
        header: { "Content-Type": "application/json" }
    }),
        datos = await respuesta.json();
    return datos;
}
async function apiAcademica(url, method = "GET", datos) {
    const respuesta = await fetch(url, {method, headers: {"Content-Type":"application/json"}, ...(datos ? {body: JSON.stringify(datos)} : {})});
    if (!respuesta.ok) throw new Error(await respuesta.text() || "Error " + respuesta.status);
    if (respuesta.status === 204) return null;
    return respuesta.json();
}

async function abrirModuloAcademico(tipo) {
    const host = document.getElementById(tipo);
    if (!host) return;
    if (host.dataset.loading === "1") return;
    if (host._actualizar) {
        host.hidden = false;
        $(host).show();
        await host._actualizar();
        return;
    }
    host.dataset.loading = "1";
    try {
        const respuesta = await fetch("/views/" + tipo + ".html");
        if (!respuesta.ok) throw new Error("No se pudo abrir el formulario");
        host.innerHTML = await respuesta.text();
        host.hidden = false;
        $(host).show();
        if ($.fn.draggable) $(host).draggable({handle:".card-header"});
        configurarModuloAcademico(host, tipo);
        await host._actualizar();
    } catch (e) {
        host.textContent = e.message;
        host.hidden = false;
        $(host).show();
    } finally { delete host.dataset.loading; }
}

function configurarModuloAcademico(host, tipo) {
    const periodo = tipo === "periodo";
    const ruta = "/api/" + (periodo ? "Periodos" : "Matriculas");
    const form = host.querySelector("form");
    const fecha = host.querySelector('input[type="date"]');
    const mensaje = host.querySelector('[role="status"]');
    const consulta = host.querySelector("[data-consulta]");
    const filtro = host.querySelector("[data-filtro]");
    const filas = host.querySelector("tbody");
    let id = 0, consultaVersion = 0;
    const campo = x => host.querySelector("#" + x);
    function informar(texto, error = false) {
        mensaje.textContent = texto;
        mensaje.className = "mt-2 " + (error ? "text-danger" : "text-success");
    }
    function nuevo() {
        id = 0;
        form.reset();
        fecha.value = new Date().toLocaleDateString("en-CA");
        informar("");
    }
    function opciones(select, datos, clave, texto) {
        const anterior = select.value;
        select.replaceChildren(new Option("Seleccione", ""));
        for (const d of datos) select.add(new Option(texto(d), d[clave]));
        if (Array.from(select.options).some(o => o.value === anterior)) select.value = anterior;
    }
    async function actualizarCombos() {
        if (periodo) return;
        const [alumnos, periodos] = await Promise.all([apiAcademica("/api/Alumnos"), apiAcademica("/api/Periodos")]);
        opciones(campo("matriculaAlumno"), alumnos, "idAlumno", a => a.codigo + " - " + a.nombre);
        opciones(campo("matriculaPeriodo"), periodos, "idPeriodo", p => p.periodo);
    }
    function editar(registro) {
        id = periodo ? registro.idPeriodo : registro.idMatricula;
        if (periodo) campo("periodoNombre").value = registro.periodo;
        else {
            campo("matriculaAlumno").value = registro.idAlumno;
            campo("matriculaPeriodo").value = registro.idPeriodo;
        }
        fecha.value = String(registro.fecha || "").slice(0, 10);
        informar("Editando registro");
    }
    async function listar() {
        const version = ++consultaVersion;
        const registros = await apiAcademica(ruta + "/buscar?buscar=" + encodeURIComponent(filtro.value));
        if (version !== consultaVersion) return;
        filas.replaceChildren();
        for (const r of registros) {
            const tr = filas.insertRow();
            const valores = periodo ? [r.periodo, r.fecha] : [r.alumno?.nombre || "", r.periodo?.periodo || "", r.fecha];
            valores[valores.length - 1] = String(valores[valores.length - 1] || "").slice(0,10);
            for (const v of valores) tr.insertCell().textContent = v;
            const td = tr.insertCell();
            const modificar = document.createElement("button");
            modificar.type = "button"; modificar.className = "btn btn-outline-primary btn-sm"; modificar.textContent = "Modificar";
            modificar.onclick = () => editar(r);
            const eliminar = document.createElement("button");
            eliminar.type = "button"; eliminar.className = "btn btn-outline-danger btn-sm"; eliminar.textContent = "Eliminar";
            eliminar.onclick = async () => {
                if (!confirm("¿Eliminar este registro?")) return;
                try {
                    const clave = periodo ? r.idPeriodo : r.idMatricula;
                    await apiAcademica(ruta + "/" + clave, "DELETE");
                    if (id === clave) nuevo();
                    await listar(); informar("Registro eliminado");
                } catch (e) { informar(e.message, true); }
            };
            td.append(modificar, " ", eliminar);
        }
    }
    const ejecutar = async fn => { try { await fn(); } catch (e) { informar(e.message, true); } };
    host._editar = editar;
    host._actualizar = () => ejecutar(async () => { await actualizarCombos(); if (!consulta.hidden) await listar(); });
    form.addEventListener("submit", e => {
        e.preventDefault();
        ejecutar(async () => {
            const datos = periodo ? {periodo: campo("periodoNombre").value.trim(), fecha: fecha.value} :
                {idAlumno: Number(campo("matriculaAlumno").value), idPeriodo: Number(campo("matriculaPeriodo").value), fecha: fecha.value};
            if (!fecha.value || (periodo ? !datos.periodo : !datos.idAlumno || !datos.idPeriodo)) throw new Error("Complete los campos requeridos.");
            await apiAcademica(ruta + (id ? "/" + id : ""), id ? "PUT" : "POST", datos);
            nuevo(); consulta.hidden = false; await listar(); informar("Registro guardado correctamente");
        });
    });
    host.querySelector("[data-nuevo]").onclick = nuevo;
    host.querySelector("[data-buscar]").onclick = () => ejecutar(async () => { if (!periodo) { await abrirConsultaMatricula(); return; } consulta.hidden = false; await listar(); });
    filtro.addEventListener("input", () => ejecutar(listar));
    host.querySelector(".btn-close").onclick = () => $(host).hide();
    nuevo();
}

async function abrirConsultaMatricula() {
    const host = document.getElementById("busqueda_matricula");
    if (!host) return;
    try {
        if (!host._listar) {
            const respuesta = await fetch("/views/busqueda_matricula.html");
            if (!respuesta.ok) throw new Error("No se pudo abrir la consulta");
            host.innerHTML = await respuesta.text();
            const filtro = host.querySelector("[data-filtro]");
            const estado = host.querySelector('[role="status"]');
            const tbody = host.querySelector("tbody");
            let version = 0;
            host._listar = async () => {
                const v = ++version;
                try {
                    const datos = await apiAcademica("/api/Matriculas/buscar?buscar=" + encodeURIComponent(filtro.value));
                    if (v !== version) return;
                    tbody.replaceChildren();
                    for (const m of datos) {
                        const tr = tbody.insertRow();
                        for (const valor of [m.alumno?.nombre || "", m.periodo?.periodo || "", String(m.fecha || "").slice(0,10)]) tr.insertCell().textContent = valor;
                        const acciones = tr.insertCell();
                        const editar = document.createElement("button");
                        editar.type = "button"; editar.className = "btn btn-outline-primary btn-sm"; editar.textContent = "Modificar";
                        editar.onclick = async () => {
                            await abrirModuloAcademico("matricula");
                            const formulario = document.getElementById("matricula");
                            if (formulario._editar) { formulario._editar(m); $(host).hide(); }
                        };
                        const borrar = document.createElement("button");
                        borrar.type = "button"; borrar.className = "btn btn-outline-danger btn-sm"; borrar.textContent = "Eliminar";
                        borrar.onclick = async () => {
                            if (!confirm("¿Eliminar esta matrícula?")) return;
                            try { await apiAcademica("/api/Matriculas/" + m.idMatricula, "DELETE"); await host._listar(); }
                            catch (e) { estado.textContent = e.message; }
                        };
                        acciones.append(editar, " ", borrar);
                    }
                    estado.textContent = datos.length ? "" : "No hay matrículas para mostrar.";
                } catch (e) { estado.textContent = e.message; }
            };
            filtro.addEventListener("input", host._listar);
            host.querySelector(".btn-close").onclick = () => $(host).hide();
            if ($.fn.draggable) $(host).draggable({handle:".card-header"});
        }
        host.hidden = false;
        $(host).show();
        await host._listar();
    } catch (e) { alert(e.message); }
}
