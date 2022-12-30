$PublishFolder = "bin/publish"

Remove-Item -Recurse -Force $PublishFolder 2> $null # Folder may not exist yet
Write-Output "--- Removed folder $PublishFolder ---"
Start-Sleep -Seconds 1

Write-Output "--- Start build ---"
Start-Sleep -Seconds 1
dotnet publish --output $PublishFolder --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true

Write-Output "--- Copy files ---"
Start-Sleep -Seconds 1

New-Item -Path "$PublishFolder" -ItemType "directory" 2> $null # Folder should already exist
New-Item -Path "$PublishFolder/configdata" -ItemType "directory"
New-Item -Path "$PublishFolder/gateway" -ItemType "directory"
New-Item -Path "$PublishFolder/testing" -ItemType "directory"
New-Item -Path "$PublishFolder/tools" -ItemType "directory"

Copy-Item "ToCopy/ProfiConfigSettings.json" -Destination "$PublishFolder"
Copy-Item "ToCopy/configdata/*" -Destination "$PublishFolder/configdata"
Copy-Item "ToCopy/Hs4A10_Tps1UartGateway.hex" -Destination "$PublishFolder/gateway"
Copy-Item "ToCopy/IPPNIO_smart_control.xml" -Destination "$PublishFolder/testing"
Copy-Item "ToCopy/PROFINET_Smart_Control_V.1.7.1.15.msi" -Destination "$PublishFolder/tools"
Copy-Item "ToCopy/*.msi" -Destination "$PublishFolder/tools"

function GetVersionFromCsproj {

    param (
        $Path
    )

    [xml]$CsprojContent = Get-Content -Path $Path
    $VersionPrefix = $CsprojContent.Project.PropertyGroup.VersionPrefix
    $VersionSuffix = $CsprojContent.Project.PropertyGroup.VersionSuffix

    if ([string]::IsNullOrEmpty($versionSuffix)) {
        $FullVersion = $VersionPrefix
    }
    else {
        $FullVersion = $VersionPrefix + "-" + $VersionSuffix
    }

    $FullVersion
}

$ProfiConfigCommonFullVersion = GetVersionFromCsproj "..\ProfiConfig.Common\ProfiConfig.Common.csproj"
$ProfiConfigUtilsFullVersion = GetVersionFromCsproj "..\ProfiConfig.Utils\ProfiConfig.Utils.csproj"
$ProfiConfigWinFormsFullVersion = GetVersionFromCsproj "ProfiConfig.WinForms.csproj"

$VersionFile = "Main assembly (= version in file name):" + [System.Environment]::NewLine
$VersionFile += "ProfiConfigWinFormsFullVersion = $ProfiConfigWinFormsFullVersion" + [System.Environment]::NewLine
$VersionFile += [System.Environment]::NewLine
$VersionFile += "Library assemblies:" + [System.Environment]::NewLine
$VersionFile += "ProfiConfigCommonFullVersion = $ProfiConfigCommonFullVersion" + [System.Environment]::NewLine
$VersionFile += "ProfiConfigUtilsFullVersion = $ProfiConfigUtilsFullVersion" 

Write-Output $VersionFile > "$PublishFolder/ReleaseVersion_$ProfiConfigWinFormsFullVersion.txt"

Write-Output "---  Done! Closing ... ---"
Start-Sleep -Seconds 1
