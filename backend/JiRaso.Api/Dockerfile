# Build context is the repository root:
#   docker build -f backend/JiRaso.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY backend/JiRaso.Domain/JiRaso.Domain.csproj backend/JiRaso.Domain/
COPY backend/JiRaso.Application/JiRaso.Application.csproj backend/JiRaso.Application/
COPY backend/JiRaso.Infrastructure/JiRaso.Infrastructure.csproj backend/JiRaso.Infrastructure/
COPY backend/JiRaso.Api/JiRaso.Api.csproj backend/JiRaso.Api/
RUN dotnet restore backend/JiRaso.Api/JiRaso.Api.csproj

COPY backend/ backend/
RUN dotnet publish backend/JiRaso.Api/JiRaso.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "JiRaso.Api.dll"]
