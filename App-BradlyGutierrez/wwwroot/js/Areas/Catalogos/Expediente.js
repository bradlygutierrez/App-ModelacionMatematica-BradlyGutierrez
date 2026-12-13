let expedienteTabla;
let expedienteFila;

$(function () {
    expedienteTabla = $("#tbdata").DataTable({
        ajax: {
            url: "/Catalogos/Expediente/Lista",
            dataSrc: "data",
            error: xhr => console.error("Expediente/Lista:", xhr.responseText || xhr.statusText)
        },
        order: [[0, "desc"]],
        columns: [
            { data: "idExpediente" }, { data: "noExpediente" }, { data: "nombreContratacion" },
            { data: "montoAdjudicado", render: data => Number(data || 0).toFixed(2) },
            { data: "nombreModalidad" }, { data: "nombreFuente" },
            { data: "estado", render: data => data ? '<span class="badge badge-info">Activo</span>' : '<span class="badge badge-danger">Inactivo</span>' },
            { defaultContent: '<button class="btn btn-primary btn-editar btn-sm"><i class="fas fa-pencil-alt"></i></button>', orderable: false, searchable: false }
        ]
    });
    cargarCombo("#cboModalidad", "/Catalogos/Expediente/ListaModalidades");
    cargarCombo("#cboFuente", "/Catalogos/Expediente/ListaFuentes");
});

async function cargarCombo(selector, url, seleccionado = "") {
    const response = await fetch(url);
    if (!response.ok) return;
    const result = await response.json();
    const combo = $(selector).empty().append('<option value="">Seleccione...</option>');
    (result.data || []).forEach(item => combo.append($('<option>', { value: item.codigo, text: item.descripcion, selected: String(item.codigo) === String(seleccionado) })));
}

async function mostrarModalExpediente(modelo = {}) {
    $("#txtId").val(modelo.idExpediente || "");
    $("#txtNoExpediente").val(modelo.noExpediente || "");
    $("#txtNombreContratacion").val(modelo.nombreContratacion || "");
    $("#txtMontoAdjudicado").val(modelo.montoAdjudicado || 0);
    $("#cboEstado").val(String(modelo.estado ?? true));
    await cargarCombo("#cboModalidad", "/Catalogos/Expediente/ListaModalidades", modelo.idModalidaProc);
    await cargarCombo("#cboFuente", "/Catalogos/Expediente/ListaFuentes", modelo.codFuente);
    $("#modalData").modal({ backdrop: "static", keyboard: false });
}

$("#btnNuevo").on("click", () => mostrarModalExpediente());
$("#tbdata tbody").on("click", ".btn-editar", function () {
    expedienteFila = expedienteTabla.row($(this).closest("tr")).data();
    mostrarModalExpediente(expedienteFila);
});

$("#btnGuardar").on("click", async function () {
    const modelo = {
        idExpediente: $("#txtId").val(), noExpediente: $("#txtNoExpediente").val().trim(),
        nombreContratacion: $("#txtNombreContratacion").val().trim(), montoAdjudicado: Number($("#txtMontoAdjudicado").val()),
        idModalidaProc: Number($("#cboModalidad").val()), nombreModalidad: $("#cboModalidad option:selected").text(),
        codFuente: Number($("#cboFuente").val()), nombreFuente: $("#cboFuente option:selected").text(),
        estado: $("#cboEstado").val() === "true"
    };
    if (!modelo.noExpediente || !modelo.nombreContratacion || !modelo.idModalidaProc || !modelo.codFuente) return Swal.fire("Aviso", "Complete los campos obligatorios.", "warning");
    const editar = Boolean(modelo.idExpediente);
    const response = await fetch(`/Catalogos/Expediente/${editar ? "Editar" : "Registrar"}`, { method: editar ? "PUT" : "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(modelo) });
    const result = await response.json();
    if (!response.ok) return Swal.fire("Error", result.msg || "No fue posible guardar el expediente.", "error");
    $("#modalData").modal("hide"); expedienteTabla.ajax.reload(null, false);
    Swal.fire("Listo", result.msg || "Expediente guardado correctamente.", "success");
});
