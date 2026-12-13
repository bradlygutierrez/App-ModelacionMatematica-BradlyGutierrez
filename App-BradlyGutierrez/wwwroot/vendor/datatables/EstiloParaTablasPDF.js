function estilizarTablaPDF(doc, opciones = {}) {
    const {
        widths = [],              // Array de anchos de columna (ej. ['25%', '25%', '25%', '25%'])
        columnasCentradas = [],   // Índices de columnas que deben centrarse
        estilo = {                // Estilo por defecto para celdas
            alignment: 'center',
            fontSize: 9
        }
    } = opciones;

    const tabla = doc.content.find(c => c.table);
    if (!tabla || !Array.isArray(tabla.table.body)) return;

    // Validar que todas las filas tengan el número correcto de columnas
    const columnasEsperadas = widths.length;
    const cuerpo = tabla.table.body;

    const filasValidas = cuerpo.every(row => Array.isArray(row) && row.length === columnasEsperadas);
    if (!filasValidas) {
        console.warn('La tabla tiene filas con número incorrecto de columnas');
        return;
    }

    // Aplicar anchos
    tabla.table.widths = widths;

    // Aplicar estilos a celdas específicas (excepto encabezado en fila 0)
    for (let i = 1; i < cuerpo.length; i++) {
        const fila = cuerpo[i];
        columnasCentradas.forEach(index => {
            if (fila[index]) {
                if (typeof fila[index] === 'string') {
                    fila[index] = { text: fila[index], ...estilo };
                } else if (typeof fila[index] === 'object') {
                    Object.assign(fila[index], estilo);
                }
            }
        });
    }
}