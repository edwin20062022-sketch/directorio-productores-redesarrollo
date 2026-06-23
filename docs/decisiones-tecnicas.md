# Decisiones técnicas del redesarrollo

Fecha: 2026-06-23  
Proyecto: Directorio de Productores  
Estado: decisiones iniciales confirmadas para preparar la solución base

## Propósito

Este documento registra las decisiones técnicas confirmadas para la siguiente fase del redesarrollo del Directorio de Productores. Debe usarse como referencia antes de crear la solución base en ASP.NET Core y durante la implementación inicial del modelo de datos, Entity Framework Core y estructura del proyecto.

## Stack aprobado

- El nuevo sistema se desarrollará con ASP.NET Core usando .NET 8 o superior.
- El sitio público usará Razor Pages como solución principal.
- La base de datos será Microsoft SQL Server 2022.
- Entity Framework Core será la capa de acceso a datos.
- El despliegue objetivo será Windows Server con IIS.

## Arquitectura pública

- El sistema será un sitio público compuesto principalmente por páginas:
  - Inicio.
  - Directorio general.
  - Páginas de categorías.
  - Fichas individuales de productores.
- Razor Pages es la opción principal porque el producto no requiere en esta etapa una interfaz compleja tipo aplicación ni un panel administrativo.
- No se debe replicar la arquitectura de WordPress, Divi, shortcodes o plugins.

## Administración de datos

- No habrá panel administrativo en esta etapa.
- Las altas, bajas y modificaciones se realizarán directamente en SQL Server.
- Los cambios de productores, categorías, imágenes, datos de contacto y redes sociales deberán hacerse mediante scripts, consultas o herramientas autorizadas por la Secretaría.
- La implementación deberá considerar que SQL Server será la fuente de verdad del sistema.

## Identidad heredada de productores

- El campo `id` del CSV actual debe conservarse como `LegacyId` en la nueva base de datos.
- `LegacyId` será necesario para conservar compatibilidad con enlaces existentes y para ubicar productores migrados.
- No se deberán deduplicar productores automáticamente.
- Si dos registros comparten teléfono, correo, productor o marca, deberán conservarse como registros independientes salvo validación humana o instrucción explícita de negocio.

## Rutas públicas

La ruta heredada actual debe seguir funcionando:

```text
/productor/?id=prod-001
```

La ruta canónica nueva para fichas públicas será:

```text
/productores/{legacyId}
```

Ejemplo:

```text
/productores/prod-001
```

La ruta heredada `/productor/?id=...` deberá resolver usando `LegacyId`. Los enlaces internos nuevos deberán apuntar preferentemente a la ruta canónica `/productores/{legacyId}`.

## Categorías y aliases

- Los slugs heredados de categorías deberán resolverse mediante una tabla de aliases.
- No se deben hardcodear equivalencias entre slugs heredados y categorías nuevas.
- La tabla de aliases permitirá conservar URLs anteriores de WordPress y mapearlas hacia las categorías correctas del nuevo sistema.
- Esta decisión aplica especialmente a casos donde el slug público heredado no coincide exactamente con el slug de datos del CSV.

## Subfiltros visuales

- Los chips o botones de subfiltro observados en las páginas heredadas serán tratados por ahora como elementos visuales.
- No deberán implementarse como filtros funcionales en la solución base.
- Solo deberán convertirse en filtros reales si posteriormente se agregan datos estructurados de subcategorías, etiquetas o especialidades.

## Calidad de datos antes de importación final

- Antes de la importación final debe corregirse el dato inválido detectado en `prod-004`.
- El problema específico es un correo con carácter no ASCII en el dominio.
- La importación debe validar correos, teléfonos, WhatsApp, URLs, categorías, estado activo, orden y existencia local de assets.

## Assets y medios

- Las imágenes, banners, íconos y assets deberán copiarse a una ruta propia del nuevo proyecto.
- La ruta objetivo sugerida es:

```text
/wwwroot/media
```

- El nuevo sistema no debe depender de rutas de WordPress como:

```text
/wp-content/uploads/
```

- Las referencias heredadas a `X.png` deberán ignorarse porque se decidió eliminar ese recurso.

## Dependencias excluidas de producción

WordPress, Divi, PHP, shortcodes, plugins de WordPress y Google Sheets deberán usarse únicamente como referencia funcional y visual.

El nuevo sistema no debe depender en producción de:

- WordPress.
- Divi.
- PHP.
- Google Sheets.
- Shortcodes.
- Plugins de WordPress.
- Rutas de medios bajo `/wp-content/uploads/`.

## Alcance de la siguiente fase técnica

La siguiente fase deberá preparar la base técnica del proyecto, sin crear todavía vistas finales ni diseño visual completo.

Debe quedar lista la estructura inicial para:

- Solución base en ASP.NET Core .NET 8 o superior.
- Razor Pages para el sitio público.
- Separación por capas.
- Modelo de datos inicial.
- Configuración de Entity Framework Core.
- Configuración para SQL Server 2022.
- Preparación para migración inicial desde CSV hacia SQL Server.
- Compatibilidad de rutas heredadas y rutas canónicas nuevas.

## Criterio de implementación

La implementación deberá reconstruir el producto correctamente sobre ASP.NET Core, SQL Server y Entity Framework Core. No deberá convertir WordPress a .NET línea por línea ni replicar la estructura de Divi.
