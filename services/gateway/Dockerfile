# building
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copying only the project file here, so Docker can reuse the downloaded packages when only your code changes
COPY Gateway/Gateway.csproj Gateway/
RUN dotnet restore Gateway/Gateway.csproj

# Copying code and compiling it for release
COPY . .
RUN dotnet publish Gateway/Gateway.csproj -c Release -o /app --no-restore

# running
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
WORKDIR /app
COPY --from=build /app .

# run as a limited user and not root - to reduce damage from an attack
USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "Gateway.dll"]
