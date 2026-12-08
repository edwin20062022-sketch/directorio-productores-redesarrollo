# Directorio de Productores: modelo actual

El sitio usa ASP.NET Core 8, Razor Pages, Entity Framework Core y SQL Server. No hay panel administrativo; SQL Server es la fuente de datos del directorio.

## Datos

El Excel de la Secretaría contiene una fila por registro de producto o marca. La base separa esos datos en tres tablas:

- `DirectoryProducers`: una persona por nombre completo normalizado.
- `DirectoryCategories`: las doce categorías recibidas; los slugs técnicos vinculan cada categoría con su imagen y ruta pública.
- `DirectoryOfferings`: una fila por registro del Excel, con producto, marca, descripción, categoría y datos de contacto propios de esa fila.

Si una persona aparece varias veces, se conserva una sola persona y todos sus registros de producto. Los teléfonos y demás contactos permanecen en el registro correspondiente. Un campo opcional vacío se almacena como `NULL`. El Excel no contiene municipio ni fotografías y el modelo no inventa esos datos.

El directorio general muestra cada persona una vez. Las páginas de categoría muestran los registros de producto que pertenecen a esa categoría. La ficha de productor reúne sus registros y marcas.

## Instalación y carga

1. Crear una base SQL Server y configurar `ConnectionStrings:DefaultConnection`.
2. Ejecutar `sql/new_directory_schema.sql` en esa base.
3. Ejecutar `tools/Import-DirectoryExcel.ps1 -WorkbookPath <ruta-al-Excel> -ConnectionString <cadena-de-conexion>` en Windows con Microsoft Excel instalado. El importador carga las doce categorías de `Hoja1` y las 86 filas de `Respuestas de formulario 1` en una transacción. Rechaza una segunda carga sobre tablas ya pobladas.
4. Verificar los conteos y abrir `/`, `/proveedores`, `/categorias/bebidas-artesanales` y una ficha `/productores/p-{id}`.

Los correos que no cumplen el formato básico se guardan como `NULL` y sus números de fila se reportan al terminar. Las respuestas `No`, `No tengo`, `Sin página` y equivalentes deben quedar vacías en el Excel normalizado. No se crean enlaces para datos ausentes ni para textos que no sean una URL válida.

La base local de desarrollo fue reconstruida con este modelo. `sql/remove_legacy_schema.sql` documenta la eliminación transaccional de las tablas antiguas, condicionada a los conteos verificados de la nueva carga. No ejecutar ese script en una instalación nueva.

## Despliegue

El despliegue del código no copia la base local. En otro servidor deben crearse las tablas nuevas, importar el Excel y configurar la cadena de conexión antes de publicar o activar la versión nueva del sitio. No se debe ejecutar el importador CSV ni las migraciones del modelo anterior.
