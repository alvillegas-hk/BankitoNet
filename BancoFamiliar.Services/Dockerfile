FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["BancoFamiliar.Services/BancoFamiliar.Services.csproj", "BancoFamiliar.Services/"]
COPY ["BancoFamiliar.Core/BancoFamiliar.Core.csproj", "BancoFamiliar.Core/"]
COPY ["BancoFamiliar.Common/BancoFamiliar.Common.csproj", "BancoFamiliar.Common/"]
RUN dotnet restore "BancoFamiliar.Services/BancoFamiliar.Services.csproj"
COPY . .
WORKDIR "/src/BancoFamiliar.Services"
RUN dotnet build "./BancoFamiliar.Services.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BancoFamiliar.Services.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BancoFamiliar.Services.dll"]
