. "$PSScriptRoot/publishutils.ps1"
. "$PSScriptRoot/docx2pdf.ps1"

$PublishFolder = "$PSScriptRoot/bin/publish"
$MainProject = "ProfiConfig.WinForms.csproj"

Write-Host -ForegroundColor Green "Removing (old) folder $PublishFolder"
Remove-Item -Recurse -Force $PublishFolder 2> $null
New-Item -Path $PublishFolder -ItemType Directory > $null

Write-Host -ForegroundColor Green "Start build"
dotnet publish $MainProject --output $PublishFolder --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true

WriteVersionFile $PublishFolder $MainProject

$manual = "79-0024-0113-00-PRA-DEX"
$version = "_03"
$wordFile = $manual + ".docx"
$pdfFile = $manual + $version + ".pdf"
docx2pdf $wordFile $version
Move-Item -Path $pdfFile -Destination "$PublishFolder/$pdfFile"

Write-Host -ForegroundColor green "Copying files"
New-Item -Path "$PublishFolder/configdata" -ItemType "directory" > $null
New-Item -Path "$PublishFolder/gateway" -ItemType "directory" > $null
New-Item -Path "$PublishFolder/testing" -ItemType "directory" > $null
New-Item -Path "$PublishFolder/tools" -ItemType "directory" > $null

Copy-Item "ToCopy/ProfiConfigSettings.json" -Destination "$PublishFolder"
Copy-Item "ToCopy/configdata/*" -Destination "$PublishFolder/configdata"
Copy-Item "ToCopy/Hs4A10_Tps1UartGateway.hex" -Destination "$PublishFolder/gateway"
Copy-Item "ToCopy/IPPNIO_smart_control.xml" -Destination "$PublishFolder/testing"
Copy-Item "ToCopy/PROFINET_Smart_Control_V.1.7.1.15.msi" -Destination "$PublishFolder/tools"
Copy-Item "ToCopy/*.msi" -Destination "$PublishFolder/tools"

Write-Host -ForegroundColor Green "Compiling license information"
$OpenSourceDir = "openSourceInformation"
Write-Host -ForegroundColor Green "... for dotnet"
CopyDotnetLicense "$PublishFolder/$OpenSourceDir"
Write-Host -ForegroundColor Green "... for nuget"
CompileNugetInfo "$PublishFolder/$OpenSourceDir" $MainProject

Write-Host -ForegroundColor green "Done! Closing ..."

