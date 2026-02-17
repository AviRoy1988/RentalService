FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["RentalApp.API/RentalApp.API.csproj", "RentalApp.API/"]
RUN dotnet restore "RentalApp.API/RentalApp.API.csproj"
COPY . .
WORKDIR "/src/RentalApp.API"
RUN dotnet build "RentalApp.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "RentalApp.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RentalApp.API.dll"]
