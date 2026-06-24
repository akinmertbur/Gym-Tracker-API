FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/GymTracker.API/GymTracker.API.csproj", "src/GymTracker.API/"]
COPY ["src/GymTracker.Infrastructure/GymTracker.Infrastructure.csproj", "src/GymTracker.Infrastructure/"]
COPY ["src/GymTracker.Domain/GymTracker.Domain.csproj", "src/GymTracker.Domain/"]
RUN dotnet restore "src/GymTracker.API/GymTracker.API.csproj"
COPY . .
WORKDIR "/src/src/GymTracker.API"
RUN dotnet build "GymTracker.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "GymTracker.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GymTracker.API.dll"]
