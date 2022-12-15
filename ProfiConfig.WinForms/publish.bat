rmdir bin /s /q
dotnet publish --output  bin/publish --configuration  Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true
mkdir bin
mkdir bin\publish
echo "version_2.0.x" > bin\publish\version_2.0.x.txt