const modalidadBase = { codModalidad: 0, nombreModalidad: "", estado: true };
let modalidadTabla;
let modalidadFila;

$(function () {
    modalidadTabla = $("#tbdata").DataTable({
        ajax: {
            url: "/Catalogos/ModalidadCompra/Lista",
            dataSrc: "data",
            error: xhr => console.error("ModalidadCompra/Lista:", xhr.responseText || xhr.statusText)
        },
        order: [[0, "desc"]],
        columns: [
            { data: "codModalidad" },
            { data: "nombreModalidad" },
            { data: "estado", render: data => data ? '<span class="badge badge-info">Activo</span>' : '<span class="badge badge-danger">Inactivo</span>' },
            { defaultContent: '<button class="btn btn-primary btn-editar btn-sm"><i class="fas fa-pencil-alt"></i></button>', orderable: false, searchable: false }
        ]
    });
});

function mostrarModalModalidad(modelo = modalidadBase) {
    $("#txtId").val(modelo.codModalidad);
    $("#txtNombreModalidad").val(modelo.nombreModalidad);
    $("#cboEstado").val(String(modelo.estado));
    $("#modalData").modal({ backdrop: "static", keyboard: false });
}

$("#btnNuevo").on("click", () => mostrarModalModalidad());
$("#tbdata tbody").on("click", ".btn-editar", function () {
    modalidadFila = modalidadTabla.row($(this).closest("tr")).data();
    mostrarModalModalidad(modalidadFila);
});

$("#btnGuardar").on("click", async function () {
    const modelo = {
        codModalidad: Number($("#txtId").val() || 0),
        nombreModalidad: $("#txtNombreModalidad").val().trim(),
        estado: $("#cboEstado").val() === "true"
    };
    if (!modelo.nombreModalidad) return Swal.fire("Aviso", "La descripción es obligatoria.", "warning");
    const editar = modelo.codModalidad > 0;
    const response = await fetch(`/Catalogos/ModalidadCompra/${editar ? "Editar" : "Guardar"}`, {
        method: editar ? "PUT" : "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(modelo)
    });
    const result = await response.json();
    if (!response.ok) return Swal.fire("Error", result.msg || "No fue posible guardar la modalidad.", "error");
    $("#modalData").modal("hide");
    modalidadTabla.ajax.reload(null, false);
    Swal.fire("Listo", result.msg || "Modalidad guardada correctamente.", "success");
});
