FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["GardenShop.csproj", "./"]
RUN dotnet restore "GardenShop.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "GardenShop.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "GardenShop.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GardenShop.dll"] 