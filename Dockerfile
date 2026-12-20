FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY AyoraStyleHub.csproj ./
RUN dotnet restore AyoraStyleHub.csproj

COPY . ./
RUN dotnet publish AyoraStyleHub.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "AyoraStyleHub.dll"]