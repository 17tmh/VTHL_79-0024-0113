function docx2pdf() {
    param($file)

    $word = New-Object -ComObject word.application
    $word.visible = $false
    $file = (Resolve-Path $file).Path | Get-item
    $doc = $word.documents.open($file.FullName)
    $FormatPDF = 17
    $outfile = $file.DirectoryName + "/" + $file.BaseName + ".pdf"
    $doc.saveas($outfile, $FormatPDF)
    $doc.close($false) # SaveChanges=false
}