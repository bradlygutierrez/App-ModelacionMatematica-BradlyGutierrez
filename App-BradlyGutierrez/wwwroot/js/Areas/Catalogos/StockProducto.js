let stockTabla;
let stockFila;
let stockUltimoId = localStorage.getItem("stockUltimoId");

$(function () {
    stockTabla = $("#tbdata").DataTable({
        ajax: {
            url: "/Catalogos/StockProducto/Lista",
            dataSrc: json => {
                const data = json.data || [];
                if (stockUltimoId) {
                    data.sort((a, b) => String(a.idStockProducto) === String(stockUltimoId) ? -1 : String(b.idStockProducto) === String(stockUltimoId) ? 1 : 0);
                }
                return data;
            },
            error: xhr => console.error("StockProducto/Lista:", xhr.responseText || xhr.statusText)
        },
        order: [],
        columns: [
            { data: "idStockProducto" }, { data: "nombreProducto" }, { data: "nombreEstante" },
            { data: "nombreProyecto" }, { data: "nombreFuente" }, { data: "stockInicial" },
            { data: "stockActual" }, { data: "costoPromedio", render: data => Number(data || 0).toFixed(2) },
            { defaultContent: '<button class="btn btn-primary btn-editar btn-sm"><i class="fas fa-pencil-alt"></i></button>', orderable: false, searchable: false }
        ]
    });
    cargarStockCombos();
});

async function cargarStockCombo(selector, url, seleccionado = "") {
    const response = await fetch(url);
    if (!response.ok) return;
    const result = await response.json();
    const combo = $(selector).empty().append('<option value="">Seleccione...</option>');
    (result.data || []).forEach(item => combo.append($('<option>', { value: item.codigo, text: item.descripcion, selected: String(item.codigo) === String(seleccionado) })));
}

async function cargarStockCombos(modelo = {}) {
    await Promise.all([
        cargarStockCombo("#cboProducto", "/Catalogos/StockProducto/ListaDeProductos", modelo.codProducto),
        cargarStockCombo("#cboEstante", "/Catalogos/StockProducto/ListaDeEstantes", modelo.codEstante),
        cargarStockCombo("#cboProyecto", "/Catalogos/StockProducto/ListaDeProyectos", modelo.codProyecto),
        cargarStockCombo("#cboFuente", "/Catalogos/StockProducto/ListaDeFuentes", modelo.codFuente)
    ]);
}

async function mostrarModalStock(modelo = {}) {
    $("#txtId").val(modelo.idStockProducto || "");
    $("#txtStockInicial").val(modelo.stockInicial ?? 0);
    $("#txtStockActual").val(modelo.stockActual ?? 0);
    $("#txtCostoPromedio").val(modelo.costoPromedio ?? 0);
    await cargarStockCombos(modelo);
    $("#modalData").modal({ backdrop: "static", keyboard: false });
}

$("#btnNuevo").on("click", () => mostrarModalStock());
$("#tbdata tbody").on("click", ".btn-editar", function () {
    stockFila = stockTabla.row($(this).closest("tr")).data();
    mostrarModalStock(stockFila);
});

$("#btnGuardar").on("click", async function () {
    const modelo = {
        idStockProducto: $("#txtId").val(), codProducto: $("#cboProducto").val(), nombreProducto: $("#cboProducto option:selected").text(),
        codEstante: $("#cboEstante").val(), nombreEstante: $("#cboEstante option:selected").text(), codProyecto: Number($("#cboProyecto").val()),
        nombreProyecto: $("#cboProyecto option:selected").text(), codFuente: Number($("#cboFuente").val()), nombreFuente: $("#cboFuente option:selected").text(),
        stockInicial: Number($("#txtStockInicial").val()), stockActual: Number($("#txtStockActual").val()), costoPromedio: Number($("#txtCostoPromedio").val())
    };
    if (!modelo.codProducto || !modelo.codEstante || !modelo.codProyecto || !modelo.codFuente) return Swal.fire("Aviso", "Complete los campos obligatorios.", "warning");
    const editar = Boolean(modelo.idStockProducto);
    if (!modelo.idStockProducto) {
        modelo.idStockProducto = `${modelo.codProducto}-${modelo.codEstante}-${String(modelo.codProyecto).padStart(2, "0")}-${String(modelo.codFuente).padStart(2, "0")}`;
    }
    const response = await fetch(`/Catalogos/StockProducto/${editar ? "Editar" : "Registrar"}`, { method: editar ? "PUT" : "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(modelo) });
    const result = await response.json();
    if (!response.ok) return Swal.fire("Error", result.msg || "No fue posible guardar el stock.", "error");
    stockUltimoId = modelo.idStockProducto;
    localStorage.setItem("stockUltimoId", stockUltimoId);
    $("#modalData").modal("hide"); stockTabla.ajax.reload(null, false);
    Swal.fire("Listo", result.msg || "Stock guardado correctamente.", "success");
});
