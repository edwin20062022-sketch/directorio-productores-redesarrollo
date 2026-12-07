import fs from 'node:fs/promises';
import path from 'node:path';
import { Workbook, SpreadsheetFile } from '@oai/artifact-tool';

const outDir = path.dirname(new URL(import.meta.url).pathname).replace(/^\/(?=[A-Za-z]:)/, '');
const wb = Workbook.create();
const sheet = wb.worksheets.add('Directorio');
const headers = [
  'ID productor', 'Nombre(s)', 'Apellido paterno', 'Apellido materno',
  'Nombre comercial / marca', 'Municipio', 'Teléfono público', 'WhatsApp público',
  'Correo público', 'Sitio web (URL)', 'Facebook (URL)', 'Instagram (URL)',
  'Otra red social (URL)', 'ID producto', 'Nombre del producto',
  'Categoría asignada por la SDR', 'Descripción breve del producto',
  'Descripción ampliada (opcional)', 'Imagen principal (archivo o URL)',
  'Imagen adicional 1 (archivo o URL)', 'Imagen adicional 2 (archivo o URL)'
];
const widths = [17, 22, 21, 21, 30, 22, 21, 21, 32, 38, 38, 38, 38, 17, 34, 48, 56, 58, 39, 39, 39];

sheet.showGridLines = false;
sheet.getRange('A1:U205').format.font = { name: 'Arial', size: 10, color: '#233349' };
sheet.getRange('A1').values = [['Directorio de productores y productos']];
sheet.getRange('A1').format.font = { name: 'Arial', size: 15, bold: true, color: '#104B8B' };
sheet.getRange('A1:W1').format.rowHeight = 32;
sheet.getRange('A2').values = [['Una fila por producto. Repita los datos e ID del productor cuando ofrezca más de un producto.']];
sheet.getRange('A3').values = [['Obligatorio: ID productor, nombre o marca, municipio, teléfono o correo, ID producto, producto, categoría definida por la SDR y descripción breve.']];
sheet.getRange('A4').values = [['Use IDs únicos y estables. La SDR define las categorías: escriba una por fila y mantenga exactamente el mismo nombre cuando se repita.']];
sheet.getRange('A2:A4').format.font = { name: 'Arial', size: 10, italic: true, color: '#5D6D80' };
sheet.getRange('A5:U5').values = [headers];
sheet.getRange('A5:U5').format = {
  fill: '#104B8B',
  font: { name: 'Arial', size: 10, bold: true, color: '#FFFFFF' },
  rowHeight: 42,
  wrapText: true,
  verticalAlignment: 'center'
};
widths.forEach((width,i) => sheet.getRangeByIndexes(0,i,205,1).format.columnWidth = width);
sheet.getRange('A6:U205').format.rowHeight = 25;
sheet.getRange('A6:U205').format.verticalAlignment = 'center';
sheet.getRange('A6:U205').format.fill = '#FFFDF9';
sheet.getRange('A6:U205').format.borders = { insideHorizontal: { style: 'thin', color: '#E4EAF1' } };
sheet.getRange('A6:A205').setNumberFormat('@');
sheet.getRange('G6:N205').setNumberFormat('@');
sheet.getRange('S6:U205').setNumberFormat('@');

const table = sheet.tables.add('A5:U205', true, 'DirectorioCaptura');
table.showFilterButton = true;
sheet.freezePanes.freezeRows(5);
sheet.freezePanes.freezeColumns(1);
sheet.tabColor = '#0B63B5';

wb.recalculate();
const preview = await wb.render({ sheetName: 'Directorio', range: 'A1:H8', scale: 1.2, format: 'png' });
await fs.writeFile(path.join(outDir, 'preview-tabla-unica.png'), new Uint8Array(await preview.arrayBuffer()));
const preview2 = await wb.render({ sheetName: 'Directorio', range: 'N4:U8', scale: 1, format: 'png' });
await fs.writeFile(path.join(outDir, 'preview-producto-categorias.png'), new Uint8Array(await preview2.arrayBuffer()));
const check = await wb.inspect({ kind: 'sheet,table', maxChars: 2000 });
console.log(check.ndjson);
const output = await SpreadsheetFile.exportXlsx(wb);
await output.save(path.join(outDir, 'Plantilla_Productores_Productos_Red_Consume_Agro.xlsx'));
console.log('Plantilla de una sola tabla exportada');
