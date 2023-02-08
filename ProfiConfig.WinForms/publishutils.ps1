function GetVersionFromCsproj {

    param (
        $Path
    )

    [xml]$CsprojContent = Get-Content -Path $Path
    $VersionPrefix = $CsprojContent.Project.PropertyGroup.VersionPrefix
    $VersionSuffix = $CsprojContent.Project.PropertyGroup.VersionSuffix

    if ([string]::IsNullOrEmpty($VersionSuffix) -and [string]::IsNullOrEmpty($VersionPrefix)) {
        return "not_specified"
    }
    if ([string]::IsNullOrEmpty($VersionSuffix)) {
        return $VersionPrefix
    }
    if ([string]::IsNullOrEmpty($VersionPrefix)) {
        return $VersionSuffix
    }
    return $VersionPrefix + "-" + $VersionSuffix
}

function WriteUtf8NoBom {
    param (
        $Path,
        $Content
    )

    $Utf8NoBomEncoding = New-Object System.Text.UTF8Encoding $False
    [System.IO.File]::WriteAllLines($Path, $Content, $Utf8NoBomEncoding)
}

function GetReferencedProjects {
    param(
        $MainProjectFile
    )

    [xml]$CsprojContent = Get-Content -Path $MainProjectFile
    $list = New-Object Collections.Generic.List[string]
    foreach ($ItemGroup in $CsprojContent.Project.ItemGroup) {
        foreach ($ProjectReference in $ItemGroup.ProjectReference) {
            $list.Add($ProjectReference.Include)
        }
    }
    return $list
}

function WriteNugetInfo {
    param(
        $OutDir,
        $Project
    )
    # Using https://www.nuget.org/packages/dotnet-project-licenses/2.5.0
    dotnet-project-licenses.exe -o -t -md -e -c -l Warning -f $OutDir -i $Project
}

function CompileNugetInfo{
    param(
        $targetDir,
        $mainProject
    )
    $fullTargetDir = "$targetDir/nuget"
    New-Item -Path $fullTargetDir -ItemType "directory" > $null
    WriteNugetInfo "$fullTargetDir\$mainProject" $mainProject

    foreach ($project in GetReferencedProjects $mainProject) {
        $projectShort = $project.split("\")[-1]
        WriteNugetInfo "$fullTargetDir\$projectShort" $project
    }
}

function WriteVersionFile {
    param(
        $targetDir,
        $mainProject
    )

    $mainFullVersion = GetVersionFromCsproj $mainProject
    
    $versionFile = "## Version of main project (= the one in the file name)" + [System.Environment]::NewLine
    $versionFile += "- $mainProject : ``$mainFullVersion``" + [System.Environment]::NewLine
    $versionFile += [System.Environment]::NewLine
    $versionFile += "## Versions of referenced projects" + [System.Environment]::NewLine

    foreach ($project in GetReferencedProjects $mainProject) {
        $version = GetVersionFromCsproj $project
        $projectShort = $project.split("\")[-1]
        $versionFile = $versionFile + "- $projectShort : ``$version``" + [System.Environment]::NewLine
    }

    WriteUtf8NoBom "$targetDir/ReleaseVersion_$mainFullVersion.md" $versionFile
}

function CopyDotnetLicense {
    param(
        $targetDir
    )
    $fullTargetDir = "$targetDir/dotnet"
    New-Item -Path $fullTargetDir -ItemType "directory" > $null
    $dotnetInstallDir = (Get-Command dotnet).Path | Split-Path
    Copy-Item -Path "$dotnetInstallDir\LICENSE.txt" -Destination $fullTargetDir
    Copy-Item -Path "$dotnetInstallDir\ThirdPartyNotices.txt" -Destination $fullTargetDir
}