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
New-Item -Path "$PublishFolder/manual" -ItemType "directory"

Copy-Item "ToCopy/ProfiConfigSettings.json" -Destination "$PublishFolder"
Copy-Item "ToCopy/configdata/*" -Destination "$PublishFolder/configdata"
Copy-Item "ToCopy/Hs4A10_Tps1UartGateway.hex" -Destination "$PublishFolder/gateway"
Copy-Item "ToCopy/IPPNIO_smart_control.xml" -Destination "$PublishFolder/testing"
Copy-Item "ToCopy/PROFINET_Smart_Control_V.1.7.1.15.msi" -Destination "$PublishFolder/tools"
Copy-Item "ToCopy/*.msi" -Destination "$PublishFolder/tools"
Copy-Item "ToCopy/79-0024-0113-00-PRA-DEX-01.pdf" -Destination "$PublishFolder/manual"

Write-Output "version_3.0.x" > "$PublishFolder/version_3.0.x.txt"

Write-Output "---  Done! Closing ... ---"
Start-Sleep -Seconds 1
