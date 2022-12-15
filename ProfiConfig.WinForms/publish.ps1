Remove-Item -Recurse -Force bin/
Write-Output "Removed folder bin/"
Start-Sleep -Seconds 1

dotnet publish --output bin/publish --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true

Write-Output "Done! Closing ..."
Start-Sleep -Seconds 1
