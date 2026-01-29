dotnet clean ; dotnet build -c Release ; dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true 2>&1

open cmd as admin- run below command twice until the folders are deleted properly
rd /s /q "\\?\D:\LinkedInMigrator\Output"
