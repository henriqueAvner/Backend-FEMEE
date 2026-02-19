# Build stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY FEMEE-BACKEND.sln ./
COPY FEMEE-BACKEND/ FEMEE-BACKEND/
COPY FEMEE-BACKEND.Test/ FEMEE-BACKEND.Test/
RUN dotnet restore FEMEE-BACKEND.sln
WORKDIR /src/FEMEE-BACKEND
RUN dotnet publish -c Release -o /app/publish

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FEMEE-BACKEND.dll"]
