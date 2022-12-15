$PublishFolder = "bin/publish"

Remove-Item -Recurse -Force bin/
Write-Output "Removed folder bin/"
Start-Sleep -Seconds 1

dotnet publish --output $PublishFolder --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true

New-Item -Path "$PublishFolder" -ItemType "directory" 2> $null # Folder should already exist
New-Item -Path "$PublishFolder/configdata" -ItemType "directory"
New-Item -Path "$PublishFolder/gateway" -ItemType "directory"
New-Item -Path "$PublishFolder/testing" -ItemType "directory"

Copy-Item "ToCopy/ProfiConfigSettings.json" -Destination "$PublishFolder"
Copy-Item "ToCopy/configdata/*" -Destination "$PublishFolder/configdata"
Copy-Item "ToCopy/Hs4A10_Tps1UartGateway.hex" -Destination "$PublishFolder/gateway"
Copy-Item "ToCopy/IPPNIO_smart_control.xml" -Destination "$PublishFolder/testing"

Write-Output "Done! Closing ..."
Start-Sleep -Seconds 1
