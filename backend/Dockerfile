# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["src/PatriotsSocial.Api/PatriotsSocial.Api.csproj", "PatriotsSocial.Api/"]
COPY ["src/PatriotsSocial.Core/PatriotsSocial.Core.csproj", "PatriotsSocial.Core/"]
COPY ["src/PatriotsSocial.Infrastructure/PatriotsSocial.Infrastructure.csproj", "PatriotsSocial.Infrastructure/"]
RUN dotnet restore "PatriotsSocial.Api/PatriotsSocial.Api.csproj"

# Copy source code and build
COPY src/ .
WORKDIR "/src/PatriotsSocial.Api"
RUN dotnet build "PatriotsSocial.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "PatriotsSocial.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Copy published app
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Create non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

ENTRYPOINT ["dotnet", "PatriotsSocial.Api.dll"]
