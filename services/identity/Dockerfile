# building
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copying only the project file here, so Docker can reuse the downloaded packages when only your code changes
COPY Identity.Api/Identity.Api.csproj Identity.Api/
RUN dotnet restore Identity.Api/Identity.Api.csproj

# Copying code and compiling it for release
COPY . .
RUN dotnet publish Identity.Api/Identity.Api.csproj -c Release -o /app --no-restore

# running
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
WORKDIR /app
COPY --from=build /app .

# run as a limited user and not root - to reduce damage from an attack
USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "Identity.Api.dll"]
