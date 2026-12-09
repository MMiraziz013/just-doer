FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
# The app writes Serilog files to /app/logs and runs as a non-root user,
# so the folder has to exist and belong to that user before switching to it
RUN mkdir -p /app/logs && chown $APP_UID /app/logs
USER $APP_UID
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["JustDoItAPI/JustDoItAPI.csproj", "JustDoItAPI/"]
COPY ["ApplicationLayer/ApplicationLayer.csproj", "ApplicationLayer/"]
COPY ["DomainLayer/DomainLayer.csproj", "DomainLayer/"]
COPY ["InfrastructureLayer/InfrastructureLayer.csproj", "InfrastructureLayer/"]
RUN dotnet restore "JustDoItAPI/JustDoItAPI.csproj"
COPY . .
WORKDIR "/src/JustDoItAPI"
RUN dotnet build "./JustDoItAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./JustDoItAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "JustDoItAPI.dll"]
