FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["GadgetHub.API/GadgetHub.API.csproj", "GadgetHub.API/"]
COPY ["GadgetHub.Application/GadgetHub.Application.csproj", "GadgetHub.Application/"]
COPY ["GadgetHub.Core/GadgetHub.Core.csproj", "GadgetHub.Core/"]
COPY ["GadgetHub.Infrastructure/GadgetHub.Infrastructure.csproj", "GadgetHub.Infrastructure/"]
RUN dotnet restore "GadgetHub.API/GadgetHub.API.csproj"
COPY . .
WORKDIR "/src/GadgetHub.API"
RUN dotnet build "GadgetHub.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "GadgetHub.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
Expose 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GadgetHub.API.dll"]
