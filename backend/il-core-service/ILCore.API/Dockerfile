FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy main project and shared dependencies
COPY ["backend/il-core-service/ILCore.API/ILCore.API.csproj", "backend/il-core-service/ILCore.API/"]
COPY ["backend/il-core-service/ILCore.Application/ILCore.Application.csproj", "backend/il-core-service/ILCore.Application/"]
COPY ["backend/il-core-service/ILCore.Domain/ILCore.Domain.csproj", "backend/il-core-service/ILCore.Domain/"]
COPY ["backend/il-core-service/ILCore.Infrastructure/ILCore.Infrastructure.csproj", "backend/il-core-service/ILCore.Infrastructure/"]
COPY ["backend/building-blocks/BuildingBlocks.csproj", "backend/building-blocks/"]
COPY ["backend/shared-kernel/SharedKernel.csproj", "backend/shared-kernel/"]
COPY ["backend/shared/common/Shared.Common.csproj", "backend/shared/common/"]
COPY ["backend/shared/contracts/Shared.Contracts.csproj", "backend/shared/contracts/"]

RUN dotnet restore "backend/il-core-service/ILCore.API/ILCore.API.csproj"
COPY . .
WORKDIR "/src/backend/il-core-service/ILCore.API"
RUN dotnet build "ILCore.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "ILCore.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ILCore.API.dll"]
