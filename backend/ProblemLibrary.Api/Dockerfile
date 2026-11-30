
# ==========================================
# Stage 1: Build React frontend
# ==========================================
FROM node:22-alpine AS frontend-build

WORKDIR /app/frontend

COPY frontend/package*.json ./

RUN npm ci

COPY frontend/ ./

RUN npm run build


# ==========================================
# Stage 2: Build ASP.NET Core backend
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build

WORKDIR /src

COPY backend/ProblemLibrary.Api/ backend/ProblemLibrary.Api/

WORKDIR /src/backend/ProblemLibrary.Api

# Remove any copied Windows build artifacts
RUN rm -rf obj bin

# Restore packages inside Linux
RUN dotnet restore ProblemLibrary.Api.csproj

# Publish using Linux-generated assets
RUN dotnet publish ProblemLibrary.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore


# ==========================================
# Stage 1: Build React frontend
# ==========================================
FROM node:22-alpine AS frontend-build

WORKDIR /app/frontend

COPY frontend/package*.json ./
RUN npm ci

COPY frontend/ ./
RUN npm run build


# ==========================================
# Stage 2: Build ASP.NET Core backend
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build

WORKDIR /src

COPY backend/ProblemLibrary.Api/ backend/ProblemLibrary.Api/

WORKDIR /src/backend/ProblemLibrary.Api

RUN rm -rf obj bin

RUN dotnet restore ProblemLibrary.Api.csproj

RUN dotnet publish ProblemLibrary.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore


# ==========================================
# Stage 3: Final production image
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=backend-build /app/publish .

# Remove default wwwroot contents, if any
RUN rm -rf ./wwwroot

# Copy React production build
COPY --from=frontend-build /app/frontend/dist/ ./wwwroot/

# Render port configuration
ENV ASPNETCORE_HTTP_PORTS=10000

EXPOSE 10000

ENTRYPOINT ["sh", "-c", "dotnet ProblemLibrary.Api.dll --urls http://0.0.0.0:${PORT:-10000}"]
