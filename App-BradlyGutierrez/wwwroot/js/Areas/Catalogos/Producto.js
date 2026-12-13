const MODELO_BASE = {
    codProducto: "",
    descripcionProd: "",
    codUm: 0,
    descripcionUm: "",
    codReglon: 0,
    nombreRenglon: "",
    stockMin: 0,
    stockMax: 0,
    estado: 1
}

let tablaData; 

//El evento para cargar la tabla de productos
$(document).ready(function () {
    tablaData = $('#tbdata').DataTable({
        responsive: true,
        "ajax": {
            "url": '/Catalogos/Producto/Lista',
            "type": "GET",
            "datatype": "json",
            "error": function (xhr) {
                let message = 'No fue posible cargar los productos.';

                if (xhr.responseJSON && xhr.responseJSON.msg) {
                    message = xhr.responseJSON.msg;
                }

                console.error('Error al cargar productos:', message);
                if (typeof toastr !== 'undefined') {
                    toastr.error(message);
                }
            }
        },
        "columns": [
            { "data": "codProducto" },  //, "visible": false, "searchable": false
            //{
            //    "data": "urlImagen", render: function (data) {
            //        return `<img style="height:60px" src=${data} class="rounded mx-auto d-block"/>`
            //    }
            //},
            { "data": "descripcionProd" },
            { "data": "descripcionUm" },
            { "data": "nombreRenglon" },
            { "data": "stockMin" },
            { "data": "stockMax" },
            {
                "data": "estado", render: function (data) {
                    if (data == 1) {
                        return '<span class="badge badge-info">Activo</span>';
                    } else {
                        return '<span class="badge badge-danger">Inactivo</span>';
                    }
                }
            },
            {
                "defaultContent": '<button class="btn btn-primary btn-editar btn-sm mr-2"><i class="fas fa-pencil-alt"></i></button>', //+
                //'<button class="btn btn-danger btn-eliminar btn-sm"><i class="fas fa-trash-alt"></i></button>',
                "orderable": false,
                "searchable": false,
                "width": "80px"
            }
        ],
        order: [[0, "desc"]],
        dom: "Bfrtip",
        buttons: [
            {
                text: 'Exportar Excel',
                extend: 'excelHtml5',
                title: '',
                filename: 'Reporte Productos - ' + new Date().toISOString().slice(0, 10),
                exportOptions: {
                    columns: ':not(:last-child)'
                }
            },
            {
                text: 'Exportar PDF',
                extend: 'pdfHtml5',
                title: '',
                filename: 'Reporte Productos - ' + new Date().toISOString().slice(0, 10),
                orientation: 'portrait',       // ← orientación vertical
                pageSize: 'LETTER',            // ← tamaño carta
                exportOptions: {
                    columns: ':not(:last-child)'
                },
                customize: function (doc) {
                    // Márgenes reducidos para aprovechar el ancho
                    doc.pageMargins = [20, 40, 20, 30]; // ← margen superior aumentado para dar espacio al encabezado
                    doc.styles.tableHeader.fillColor = '#2196f3';
                    doc.defaultStyle.fontSize = 9;

                    // Encabezado
                    doc.header = function (currentPage, pageCount, pageSize) {
                        return {
                            columns: [
                                {
                                    text: 'Listado de Productos',
                                    alignment: 'center',
                                    fontSize: 10,
                                    margin: [0, 10, 0, 0]
                                }
                            ]
                        };
                    };

                    // Pie de página
                    doc.footer = function (currentPage, pageCount) {
                        return {
                            columns: [
                                { text: 'Generado por Bodega', alignment: 'left', margin: [20, 0, 0, 0] },
                                { text: 'Página ' + currentPage.toString() + ' de ' + pageCount, alignment: 'right', margin: [0, 0, 20, 0] }
                            ],
                            fontSize: 8
                        };
                    };

                    // Buscar el contenido que tiene la tabla
                    // Aplicar estilos a la tabla
                    estilizarTablaPDF(doc, {
                        widths: ['8%', '25%', '15%', '25%', '10%', '10%', '7%'],
                        columnasCentradas: [0, 2, 4, 5, 6]
                    });
                }
            }, 'pageLength'
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json"
        },
    });
});
//Fin del evento para cargar la tabla de productos

//Función para mostrar el modal de productos
function mostrarModal(modelo = MODELO_BASE) {
    //debugger;
    $("#txtId").val(modelo.codProducto)
    $("#txtDescripcion").val(modelo.descripcionProd)
    //Los combos se carga o se selecciona el valor guardado,
    //cuando se hace clic en los botones nuevo o editar
    $("#txtStockMinimo").val(modelo.stockMin)
    $("#txtStockMaximo").val(modelo.stockMax)
    $("#cboEstado").val(modelo.estado)

    // Mostrar el modal con configuración para evitar cierre accidental
    $("#modalData").modal({
        backdrop: 'static',     //El modal se cierre al hacer clic fuera
        keyboard: false         //El modal se cierre al presionar Esc
    });
}

//Boton para agregar un nuevo producto
$("#btnNuevo").click(function () {
    mostrarModal();
    cargarUnidadMedida();
    cargarRenglon();
})
/*
-------------------------------------------------------------------------------
Funciones para cargar  combo box de unidad de medida y renglón
-------------------------------------------------------------------------------
*/



function cargarUnidadMedida(codUmSeleccionado = 0) {
    const $combo = $("#cboUnidadMedida");

    // Limpiar opciones anteriores
    $combo.empty();

    // Obtener datos desde el servidor
    fetch("/Catalogos/Producto/ListaUM")
        .then(response => response.ok ? response.json() : Promise.reject(response))
        .then(responseJson => {
            if (responseJson.data.length > 0) {
                // Agregar opciones al combo
                responseJson.data.forEach(item => {
                    $combo.append(
                        $("<option>").val(item.codUm).text(item.descripcionUm)
                    );
                });

                // Inicializar Select2 (solo si no ha sido inicializado antes)
                if (!$combo.hasClass("select2-hidden-accessible")) {
                    $combo.select2({
                        dropdownParent: $('#modalData')
                    });
                }

                // Asignar valor seleccionado y actualizar visualmente
                const valor = codUmSeleccionado === 0
                    ? $combo.find("option:first").val()
                    : codUmSeleccionado;

                $combo.val(valor).trigger("change");
            }
        })
        .catch(error => {
            console.error("Error al cargar unidades de medida:", error);
        });
}

function cargarRenglon(codRenglonSeleccionado = 0) {
    const $combo = $("#cboRenglon");

    // Limpiar opciones anteriores
    $combo.empty();

    // Obtener datos desde el servidor
    fetch("/Catalogos/Producto/ListaRenglon")
        .then(response => response.ok ? response.json() : Promise.reject(response))
        .then(responseJson => {
            if (responseJson.data.length > 0) {
                // Agregar opciones al combo
                responseJson.data.forEach(item => {
                    $combo.append(
                        $("<option>").val(item.codReglon).text(item.renglon)
                    );
                });

                // Inicializar Select2 (solo si no ha sido inicializado antes)
                if (!$combo.hasClass("select2-hidden-accessible")) {
                    $combo.select2({
                        dropdownParent: $('#modalData')
                    });
                }

                // Asignar valor seleccionado y actualizar visualmente
                const valor = codRenglonSeleccionado === 0
                    ? $combo.find("option:first").val()
                    : codRenglonSeleccionado;

                $combo.val(valor).trigger("change");
            }
        })
        .catch(error => {
            console.error("Error al cargar unidades de medida:", error);
        });
} 

/*
-------------------------------------------------------------------------------
Funciones para cargar  El registro del productos seleccionado en la tabla,
 se hace una sola vez cuando se hace clic en el botón editar
-------------------------------------------------------------------------------
*/


let filaSeleccionada;

$("#tbdata tbody").on("click", ".btn-editar", function () {

    if ($(this).closest("tr").hasClass("child")) {
        filaSeleccionada = $(this).closest("tr").prev();
    } else {
        filaSeleccionada = $(this).closest("tr");
    }

    const data = tablaData.row(filaSeleccionada).data();
    //console.log(data);
    mostrarModal(data);
    // Cargar combo con el valor que ya está grabado
    cargarUnidadMedida(data.codUm);
    cargarRenglon(data.codReglon);
})

/*
-------------------------------------------------------------------------------
Evento para enviar datos al servidor y guardar un registro o actualizarlo
-------------------------------------------------------------------------------
*/
$("#btnGuardar").click(function () {


    const inputs = $("input.input-validar").serializeArray();
    const inputs_sin_valor = inputs.filter((item) => item.value.trim() == "");

    if (inputs_sin_valor.length > 0) {
        const mensaje = `Debe completar el campo : "${inputs_sin_valor[0].name}"`;
        toastr.warning("", mensaje)
        $(`input[name="${inputs_sin_valor[0].name}"]`).focus()
        return;
    }

    //debugger;
    //Clonando el modelo
    const modelo = structuredClone(MODELO_BASE);
    modelo["codProducto"] = $("#txtId").val();
    modelo["descripcionProd"] = $("#txtDescripcion").val();
    modelo["codUm"] = Number($("#cboUnidadMedida").val());
    modelo["descripcionUm"] = $("#cboUnidadMedida option:selected").text();
    modelo["codReglon"] = Number($("#cboRenglon").val());
    modelo["nombreRenglon"] = $("#cboRenglon option:selected").text();
    modelo["stockMin"] = Number($("#txtStockMinimo").val());
    modelo["stockMax"] = Number($("#txtStockMaximo").val());
    modelo["estado"] = Number($("#cboEstado").val());


    $("#modalData").find("div.modal-content").LoadingOverlay("show");

    if (modelo.codProducto == "") {

        fetch("/Catalogos/Producto/Guardar", {
            method: "POST",
            headers: { "Content-Type": "application/json; charset=utf-8" },
            body: JSON.stringify(modelo)

        })
            .then(response => {

                $("#modalData").find("div.modal-content").LoadingOverlay("hide");
                return response.ok ? response.json() : Promise.reject(response);
            })
            .then(responseJson => {
                tablaData.row.add(responseJson.objeto).draw(false);
                $("#modalData").modal("hide");
                Swal.fire({
                    title: "Listo!",
                    text: "Producto registrado correctamente",
                    icon: "success",
                    confirmButtonText: "Aceptar"
                });
            })
            .catch(async response => {
                const error = response instanceof Response
                    ? await response.json().catch(() => ({}))
                    : {};
                Swal.fire({
                    title: "Error",
                    text: error.msg || "No fue posible registrar el producto.",
                    icon: "error",
                    confirmButtonText: "Aceptar"
                });
            });
    } else {
        fetch("/Catalogos/Producto/Editar", {
            method: "PUT",
            headers: { "Content-Type": "application/json; charset=utf-8" },
            body: JSON.stringify(modelo)

        })
            .then(response => {
                $("#modalData").find("div.modal-content").LoadingOverlay("hide");
                return response.ok ? response.json() : Promise.reject(response);
            })
            .then(responseJson => {
                if (responseJson.estado) {
                    tablaData.row(filaSeleccionada).data(responseJson.objeto).draw(false);
                    filaSeleccionada = null;
                    $("#modalData").modal("hide");
                    //swal("Listo!", "Producto Actualizado", "success")
                    Swal.fire({
                        title: "Listo!",
                        text: "Producto Actualizado",
                        icon: "success",
                        confirmButtonText: "Aceptar"
                    });
                } else {
                    //swal("Lo sentimos!", responseJson.msg, "error")
                    Swal.fire({
                        title: "Lo sentimos!",
                        text: responseJson.msg,
                        icon: "error",
                        confirmButtonText: "Aceptar"
                    });
                }
            })
            .catch(async response => {
                const error = response instanceof Response
                    ? await response.json().catch(() => ({}))
                    : {};
                Swal.fire({
                    title: "Error",
                    text: error.msg || "No fue posible actualizar el producto.",
                    icon: "error",
                    confirmButtonText: "Aceptar"
                });
            });
    }

}) 