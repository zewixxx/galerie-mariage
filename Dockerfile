FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MariagePhotos.csproj", "."]
RUN dotnet restore "./MariagePhotos.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "MariagePhotos.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MariagePhotos.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MariagePhotos.dll"]