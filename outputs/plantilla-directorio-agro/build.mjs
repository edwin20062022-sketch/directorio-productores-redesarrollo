import fs from 'node:fs/promises';
import path from 'node:path';
import { Workbook, SpreadsheetFile } from '@oai/artifact-tool';

const outDir = path.dirname(new URL(import.meta.url).pathname).replace(/^\/(?=[A-Za-z]:)/, '');
const wb = Workbook.create();
const guide = wb.worksheets.add('Guia');
const producers = wb.worksheets.add('Productores');
const products = wb.worksheets.add('Productos');
const links = wb.worksheets.add('Enlaces');
const images = wb.worksheets.add('Imagenes');
const categories = wb.worksheets.add('Categorias');
const navy = '#104B8B', blue = '#0B63B5', pale = '#EAF3FC', ink = '#203247', amber = '#FFF3D6';
const categoryNames = [
  'BEBIDAS ARTESANALES', 'CÁRNICOS Y EMBUTIDOS', 'LÁCTEOS Y DERIVADOS',
  'FRUTOS SECOS, NUECES Y DERIVADOS', 'MIEL Y PRODUCTOS DE COLMENA',
  'CONSERVAS, ENVASADOS Y DULCERÍA REGIONAL', 'PANADERÍA Y REPOSTERÍA',
  'SALSAS Y CONDIMENTOS', 'PRODUCTOS NATURALES Y DE BELLEZA',
  'ARTESANÍAS Y ACCESORIOS REGIONALES', 'HARINAS, POLVOS Y GRANOS',
  'OTROS PRODUCTOS Y SERVICIOS'
];
const categorySlugs = [
  'bebidas-artesanales','carnicos-embutidos','lacteos-derivados',
  'frutos-secos-nueces','miel-colmena','conservas-dulceria',
  'panaderia-reposteria','salsas-condimentos','productos-naturales-belleza',
  'artesanias-accesorios','harinas-polvos-granos','otros-productos-servicios'
];

function base(sheet, lastCol, title, note) {
  sheet.showGridLines = false;
  sheet.getRange(`A1:${lastCol}205`).format.font = { name: 'Arial', size: 10, color: ink };
  sheet.getRange(`A1:${lastCol}1`).format.rowHeight = 32;
  sheet.getRange('A1').values = [[title]];
  sheet.getRange('A1').format.font = { name: 'Arial', size: 15, bold: true, color: navy };
  sheet.getRange('A2').values = [[note]];
  sheet.getRange('A2').format.font = { name: 'Arial', size: 10, italic: true, color: '#546579' };
  sheet.getRange('A4').format.rowHeight = 38;
  sheet.getRange(`A4:${lastCol}4`).format = { fill: navy, font: { name: 'Arial', size: 10, bold: true, color: '#FFFFFF' }, wrapText: true, verticalAlignment: 'center' };
  sheet.freezePanes.freezeRows(4);
}
function columns(sheet, widths) {
  widths.forEach((width, i) => sheet.getRangeByIndexes(0, i, 205, 1).format.columnWidth = width);
}
function inputArea(sheet, lastCol) {
  sheet.getRange(`A5:${lastCol}204`).format.rowHeight = 23;
  sheet.getRange(`A5:${lastCol}204`).format.verticalAlignment = 'center';
  sheet.getRange(`A5:${lastCol}204`).format.fill = '#FFFDF8';
  sheet.getRange(`A5:${lastCol}204`).format.borders = { insideHorizontal: { style: 'thin', color: '#E7EDF2' } };
}

guide.showGridLines = false;
guide.getRange('A1:H22').format.font = { name: 'Arial', size: 11, color: ink };
guide.getRange('A:A').format.columnWidth = 25;
guide.getRange('B:B').format.columnWidth = 92;
guide.getRange('A1').values = [['Plantilla del Directorio Agroindustrial']];
guide.getRange('A1').format.font = { name: 'Arial', size: 16, bold: true, color: navy };
guide.getRange('A3:B3').values = [['Hoja','Cómo llenarla']];
guide.getRange('A3:B3').format = { fill: navy, font: { name: 'Arial', size: 11, bold: true, color: '#FFFFFF' } };
guide.getRange('A4:B8').values = [
  ['Productores','Una sola fila por productor o negocio. Asigne un ID único y estable (ejemplo: P001).'],
  ['Productos','Una fila por producto y categoría. Repita el ID del productor, no sus datos de contacto.'],
  ['Enlaces','Opcional. Una fila por red social o página adicional; use el ID del productor.'],
  ['Imagenes','Opcional. Una fila por archivo o URL de imagen; vincule con el ID del producto.'],
  ['Categorias','Seleccione exactamente una de las 12 categorías vigentes para cada producto.']
];
guide.getRange('A10').values = [['Campos obligatorios']];
guide.getRange('A10').format.font = { name: 'Arial', size: 12, bold: true, color: navy };
guide.getRange('A11:B14').values = [
  ['Productores','ID productor, nombre completo o nombre comercial, municipio y al menos teléfono o correo.'],
  ['Productos','ID producto, ID productor, nombre del producto, categoría y descripción breve.'],
  ['IDs','No reutilice un ID para personas o productos distintos. No cambie los IDs en entregas futuras.'],
  ['Imágenes','Entregue los archivos aparte con los mismos nombres anotados en la hoja Imagenes.']
];
guide.getRange('A16:B19').values = [
  ['Ejemplo de relación','Productores: P001 | Ana Pérez | Dulces Ana'],
  ['','Productos: PR001 | P001 | Mermelada de manzana | CONSERVAS, ENVASADOS Y DULCERÍA REGIONAL'],
  ['','Productos: PR002 | P001 | Galletas de nuez | PANADERÍA Y REPOSTERÍA'],
  ['Importante','No agrupe varios productos en una celda. Si un producto pertenece a dos categorías, use dos filas.']
];
guide.getRange('A3:B19').format.rowHeight = 27;
guide.getRange('B4:B19').format.wrapText = true;
guide.getRange('A21').values = [['Datos de contacto e imágenes: solo información autorizada para publicarse en el directorio.']];
guide.getRange('A21').format.font = { name: 'Arial', size: 10, italic: true, color: '#7A5B15' };
guide.tabColor = '#7D8FA3';

base(producers,'J','Productores','Una fila por productor. No repita aquí al productor cuando tenga varios productos.');
producers.getRange('A4:J4').values = [[
  'ID productor','Nombre(s)','Apellido paterno','Apellido materno','Nombre comercial / marca',
  'Municipio','Teléfono público','WhatsApp público','Correo público','Sitio web (URL)'
]];
columns(producers,[17,22,21,21,31,23,22,22,34,40]); inputArea(producers,'J');
producers.getRange('A5:A204').setNumberFormat('@');
producers.getRange('G5:J204').setNumberFormat('@');
producers.tabColor = blue;

base(products,'F','Productos','Una fila por producto y categoría. El ID productor debe existir en Productores.');
products.getRange('A4:F4').values = [[
  'ID producto','ID productor','Nombre del producto','Categoría oficial','Descripción breve para el directorio','Descripción ampliada (opcional)'
]];
columns(products,[17,17,34,48,58,64]); inputArea(products,'F');
products.getRange('A5:B204').setNumberFormat('@');
products.getRange('D5:D204').dataValidation = { rule: { type: 'list', formula1: 'INDIRECT("Categorias!$A$5:$A$16")' } };
products.tabColor = '#16A085';

base(links,'D','Enlaces','Opcional: una fila por enlace. Use URL completa cuando exista; no mezcle varias en una celda.');
links.getRange('A4:D4').values = [['ID productor','Plataforma o tipo','URL completa','Usuario o nombre visible (opcional)']];
columns(links,[18,25,65,38]); inputArea(links,'D');
links.getRange('A5:A204').setNumberFormat('@');
links.getRange('B5:B204').dataValidation = { rule: { type: 'list', values: ['Facebook','Instagram','TikTok','YouTube','Otra red','Otro sitio'] } };
links.tabColor = '#6A88AE';

base(images,'D','Imagenes','Opcional: una fila por imagen. Envíe los archivos aparte con el nombre indicado.');
images.getRange('A4:D4').values = [['ID producto','Nombre de archivo o URL','Texto alternativo / qué muestra','Orden (1 = principal)']];
columns(images,[18,58,53,24]); inputArea(images,'D');
images.getRange('A5:B204').setNumberFormat('@');
images.tabColor = '#A678B5';

base(categories,'B','Categorías oficiales','Referencia del sitio actual. Use el nombre exacto en la columna Categoría oficial de Productos.');
categories.getRange('A4:B4').values = [['Categoría oficial','Clave del sitio']];
categories.getRange('A5:B16').values = categoryNames.map((name,i)=>[name,categorySlugs[i]]);
categories.getRange('A:A').format.columnWidth = 53;
categories.getRange('B:B').format.columnWidth = 35;
categories.getRange('A5:B16').format.rowHeight = 26;
categories.getRange('A5:B16').format.fill = pale;
categories.tabColor = '#4C7EA8';

wb.recalculate();
for (const [name, range] of [['Guia','A1:B21'],['Productores','A1:J7'],['Productos','A1:F7'],['Enlaces','A1:D7'],['Imagenes','A1:D7'],['Categorias','A1:B16']]) {
  const preview = await wb.render({ sheetName: name, range, scale: 1.3, format: 'png' });
  await fs.writeFile(path.join(outDir, `preview-${name.toLowerCase()}.png`), new Uint8Array(await preview.arrayBuffer()));
}
const check = await wb.inspect({ kind: 'sheet', include: 'id,name', maxChars: 2000 });
console.log(check.ndjson);
const xlsx = await SpreadsheetFile.exportXlsx(wb);
await xlsx.save(path.join(outDir, 'Plantilla_Productores_Productos_Red_Consume_Agro.xlsx'));
console.log('Exportado');
