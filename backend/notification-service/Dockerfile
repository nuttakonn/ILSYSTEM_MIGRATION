FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["backend/notification-service/Notification.API.csproj", "backend/notification-service/"]
COPY ["backend/building-blocks/BuildingBlocks.csproj", "backend/building-blocks/"]
COPY ["backend/shared-kernel/SharedKernel.csproj", "backend/shared-kernel/"]
COPY ["backend/shared/common/Shared.Common.csproj", "backend/shared/common/"]
COPY ["backend/shared/contracts/Shared.Contracts.csproj", "backend/shared/contracts/"]

RUN dotnet restore "backend/notification-service/Notification.API.csproj"
COPY . .
WORKDIR "/src/backend/notification-service"
RUN dotnet build "Notification.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Notification.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Notification.API.dll"]
