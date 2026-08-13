FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src
COPY ["Biblioteca.API.csproj", "."]
RUN dotnet restore "./Biblioteca.API.csproj"
COPY . .
RUN dotnet build "./Biblioteca.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "./Biblioteca.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Biblioteca.API.dll"]