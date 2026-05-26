FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ProcessorHost/ProcessorHost.csproj", "ProcessorHost/"]
COPY ["Gostify.Common.Contracts/Gostify.Common.Contracts.csproj", "Gostify.Common.Contracts/"]
COPY ["Gostify.Common.Utils/Gostify.Common.Utils.csproj", "Gostify.Common.Utils/"]
COPY ["Gostify.Infrastructure.PostgreSql/Gostify.Infrastructure.PostgreSql.csproj", "Gostify.Infrastructure.PostgreSql/"]
COPY ["Gostify.Domain/Gostify.Domain.csproj", "Gostify.Domain/"]
RUN dotnet restore "ProcessorHost/ProcessorHost.csproj"
COPY . .
WORKDIR "/src/ProcessorHost"
RUN dotnet build "./ProcessorHost.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ProcessorHost.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProcessorHost.dll"]
