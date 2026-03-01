# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy
COPY WongaAssessment.sln ./
COPY backend/ backend/

# Restore dependencies
RUN dotnet restore backend/src/WongaAssessment.API/WongaAssessment.API.csproj

# Build and publish
WORKDIR /src
RUN dotnet publish backend/src/WongaAssessment.API/WongaAssessment.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Stage 2: Run
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy published output
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "WongaAssessment.API.dll"]
