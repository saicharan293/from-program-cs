
# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file
COPY ProblemLibrary.Api.csproj ./

# Restore NuGet packages
RUN dotnet restore ProblemLibrary.Api.csproj

# Copy source code
COPY . .

# Publish application
RUN dotnet publish ProblemLibrary.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Stage 2: Run the application
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

# Default port for local Docker testing
ENV ASPNETCORE_HTTP_PORTS=10000

EXPOSE 10000

# Use Render's PORT when available; otherwise use 10000
ENTRYPOINT ["sh", "-c", "dotnet ProblemLibrary.Api.dll --urls http://0.0.0.0:${PORT:-10000}"]
