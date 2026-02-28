# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]
COPY ["AtlasOfMoments.Api/AtlasOfMoments.Api.csproj", "AtlasOfMoments.Api/"]
COPY ["AtlasOfMoments.Core/AtlasOfMoments.Core.csproj", "AtlasOfMoments.Core/"]
COPY ["AtlasOfMoments.Database/AtlasOfMoments.Database.csproj", "AtlasOfMoments.Database/"]
COPY ["ResultWrapper/ResultWrapper.csproj", "ResultWrapper/"]

# Restore dependencies
RUN dotnet restore "AtlasOfMoments.Api/AtlasOfMoments.Api.csproj"

# Copy all source files
COPY . .

# Build the application
WORKDIR "/src/AtlasOfMoments.Api"
RUN dotnet build "AtlasOfMoments.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "AtlasOfMoments.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Create directory for media uploads
RUN mkdir -p /app/uploads

# Copy published application
COPY --from=publish /app/publish .

# Expose port
EXPOSE 8080
EXPOSE 8081

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Run the application
ENTRYPOINT ["dotnet", "AtlasOfMoments.Api.dll"]

