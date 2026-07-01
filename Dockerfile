# Usa a imagem oficial do .NET 8 SDK para compilar
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copia os arquivos do projeto e restaura dependências
COPY *.csproj ./
RUN dotnet restore

# Copia todo o código fonte e faz a publicação
COPY . ./
RUN dotnet publish -c Release -o out

# Usa a imagem enxuta do Runtime para rodar o app
FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app/out .

# Define o comando de entrada para rodar o worker
ENTRYPOINT ["dotnet", "ZettaCloudWorker.dll"]