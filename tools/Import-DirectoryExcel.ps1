param(
    [string] $WorkbookPath = 'C:\Users\edwin\OneDrive\Escritorio\DIRECTORIO_PRODUCTORES_NORMALIZADO_CORREGIDO.xlsx',
    [string] $ConnectionString = 'Server=.\SQLEXPRESS;Database=DirectorioProductores_Development;Integrated Security=True;TrustServerCertificate=True'
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Data

function Get-Text($value) {
    if ($null -eq $value) { return $null }
    $text = [string]$value
    $text = $text.Trim()
    if ($text.Length -eq 0) { return $null }
    return $text
}

function Get-NameKey([string]$name) {
    return (($name.ToUpperInvariant().Normalize([Text.NormalizationForm]::FormD) -replace '\p{Mn}', '') -replace '\s+', ' ').Trim()
}

function Get-OptionalText($value) {
    $text = Get-Text $value
    if ($null -eq $text) { return $null }
    $plain = $text.Normalize([Text.NormalizationForm]::FormD) -replace '\p{Mn}', ''
    if ($plain -match '^(no\b|sin\b|ningun[ao]?\b|n/?a\b)') { return $null }
    return $text
}

$excel = New-Object -ComObject Excel.Application
$excel.Visible = $false
$excel.DisplayAlerts = $false
$workbook = $null
$connection = New-Object System.Data.SqlClient.SqlConnection($ConnectionString)
$transaction = $null
try {
    $workbook = $excel.Workbooks.Open($WorkbookPath, 0, $true)
    $responses = $workbook.Worksheets.Item('Respuestas de formulario 1')
    $categorySheet = $workbook.Worksheets.Item('Hoja1')
    $lastRow = $responses.Cells.Item($responses.Rows.Count, 1).End(-4162).Row
    if ($lastRow -lt 2) { throw 'El Excel no contiene registros de productores.' }
    $slugs = @('bebidas-artesanales', 'carnicos-embutidos', 'lacteos-derivados', 'frutos-secos-nueces', 'miel-colmena', 'conservas-dulceria', 'panaderia-reposteria', 'salsas-condimentos', 'productos-naturales-belleza', 'artesanias-accesorios', 'harinas-polvos-granos', 'otros-productos-servicios')
    $expectedNames = @('Bebidas Artesanales', 'Carnicos y Embutidos', 'Lacteos y Derivados', 'Frutos Seco, Nueces y Derivados', 'Miel y Productos de Colmena', 'Conservas, Envasados y Dulceria Regional', 'Panaderia y Reposteria', 'Salsa y Condimentos', 'Productos Naturales y de Belleza', 'Artesanias y Accesorios Regionales', 'Harinas, Polvos y Granos', 'Otros Productos y Servicios')

    $connection.Open()
    $transaction = $connection.BeginTransaction()
    function Invoke-Scalar([string]$sql, [hashtable]$values) {
        $command = $connection.CreateCommand()
        $command.Transaction = $transaction
        $command.CommandText = $sql
        foreach ($entry in $values.GetEnumerator()) {
            $parameterValue = if ($null -eq $entry.Value) { [DBNull]::Value } else { $entry.Value }
            [void]$command.Parameters.AddWithValue('@' + $entry.Key, $parameterValue)
        }
        try { return $command.ExecuteScalar() } finally { $command.Dispose() }
    }

    if ((Invoke-Scalar 'SELECT COUNT(*) FROM dbo.DirectoryOfferings' @{}) -ne 0) { throw 'Las tablas nuevas ya contienen registros; no se duplicará la carga.' }
    $categories = @{}
    for ($index = 0; $index -lt 12; $index++) {
        $name = Get-Text $categorySheet.Cells.Item($index + 2, 2).Value2
        if ($null -eq $name) { throw "Categoría vacía en Hoja1, fila $($index + 2)." }
        if ((Get-NameKey $name) -ne (Get-NameKey $expectedNames[$index])) { throw "La categoría de Hoja1 en la fila $($index + 2) cambió; revise su slug antes de importar." }
        $id = Invoke-Scalar 'INSERT INTO dbo.DirectoryCategories (Name, Slug) VALUES (@name, @slug); SELECT CAST(SCOPE_IDENTITY() AS int)' @{ name = $name; slug = $slugs[$index] }
        $categories[$name] = [int]$id
    }

    $producers = @{}
    $invalidEmails = @()
    for ($row = 2; $row -le $lastRow; $row++) {
        $given = Get-Text $responses.Cells.Item($row, 1).Value2
        $paternal = Get-Text $responses.Cells.Item($row, 2).Value2
        $maternal = Get-Text $responses.Cells.Item($row, 3).Value2
        $products = Get-Text $responses.Cells.Item($row, 4).Value2
        $brand = Get-Text $responses.Cells.Item($row, 5).Value2
        $description = Get-Text $responses.Cells.Item($row, 6).Value2
        $categoryName = Get-Text $responses.Cells.Item($row, 7).Value2
        $phone = Get-OptionalText $responses.Cells.Item($row, 8).Value2
        $email = Get-OptionalText $responses.Cells.Item($row, 9).Value2
        $socialPage = Get-OptionalText $responses.Cells.Item($row, 10).Value2

        if (!$given -or !$paternal -or !$maternal -or !$products -or !$description -or !$categoryName) { throw "Faltan datos esenciales en la fila $row." }
        if (!$categories.ContainsKey($categoryName)) { throw "Categoría sin correspondencia en la fila $row`: $categoryName" }
        $fullName = "$given $paternal $maternal"
        $nameKey = Get-NameKey $fullName
        if (!$producers.ContainsKey($nameKey)) {
            $id = Invoke-Scalar 'INSERT INTO dbo.DirectoryProducers (GivenName, PaternalSurname, MaternalSurname, FullName, NameKey) VALUES (@given, @paternal, @maternal, @fullName, @nameKey); SELECT CAST(SCOPE_IDENTITY() AS int)' @{ given = $given; paternal = $paternal; maternal = $maternal; fullName = $fullName; nameKey = $nameKey }
            $producers[$nameKey] = [int]$id
        }
        if ($email -and $email -notmatch '^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}$') {
            $invalidEmails += $row
            $email = $null
        }
        [void](Invoke-Scalar 'INSERT INTO dbo.DirectoryOfferings (ProducerId, CategoryId, SourceRow, Products, Brand, ProductDescription, ContactNumber, Email, SocialPage) VALUES (@producer, @category, @row, @products, @brand, @description, @phone, @email, @social); SELECT CAST(SCOPE_IDENTITY() AS int)' @{ producer = $producers[$nameKey]; category = $categories[$categoryName]; row = $row; products = $products; brand = $brand; description = $description; phone = $phone; email = $email; social = $socialPage })
    }

    $counts = Invoke-Scalar 'SELECT COUNT(*) FROM dbo.DirectoryOfferings' @{}
    if ($counts -ne ($lastRow - 1) -or $categories.Count -ne 12) { throw "Conteos inesperados: $counts registros, $($categories.Count) categorías." }
    $transaction.Commit()
    $transaction = $null
    Write-Output "Cargados: $counts registros, $($producers.Count) productores, $($categories.Count) categorías."
    if ($invalidEmails.Count) { Write-Output "Correos incompletos convertidos a NULL en filas: $($invalidEmails -join ', ')." }
} catch {
    if ($transaction -ne $null) { $transaction.Rollback() }
    throw
} finally {
    if ($workbook -ne $null) { $workbook.Close($false) }
    $excel.Quit()
    [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($excel)
    $connection.Dispose()
}
