# ---------- Stage 1: Build the Blazor WASM app ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-ui
WORKDIR /src
 
# Copy solution layers and UI csproj for efficient caching
COPY CPPA.Domain/CPPA.Domain.csproj CPPA.Domain/
COPY CPPA.Persistence/CPPA.Persistence.csproj CPPA.Persistence/
COPY CPPA.Infrastructure/CPPA.Infrastructure.csproj CPPA.Infrastructure/
COPY CPPA.Application/CPPA.Application.csproj CPPA.Application/
COPY CPPA.CrossCuttingConcerns/CPPA.CrossCuttingConcerns.csproj CPPA.CrossCuttingConcerns/
COPY CPPA.SharedKernel/CPPA.SharedKernel.csproj CPPA.SharedKernel/
COPY CPPA.DROP.Admin.UI/CPPA.DROP.Admin.UI.csproj CPPA.DROP.Admin.UI/
 
# Restore UI project (pulls in referenced layers)
WORKDIR /src/CPPA.DROP.Admin.UI
RUN dotnet restore "CPPA.DROP.Admin.UI.csproj"
 
# Copy all source files
COPY . .
WORKDIR /src/CPPA.DROP.Admin.UI
 
# Publish static Blazor wwwroot
RUN dotnet publish "CPPA.DROP.Admin.UI.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false
 
# ---------- Stage 2: Serve static files with Nginx ----------
FROM nginx:alpine AS runtime-ui
 
# Remove default nginx content and add published wwwroot
RUN rm -rf /usr/share/nginx/html/*
COPY --from=build-ui /app/publish/wwwroot /usr/share/nginx/html
 
# Optional SPA fallback (uncomment if needed)
# COPY nginx.conf /etc/nginx/nginx.conf
 
EXPOSE 8080
CMD ["nginx", "-g", "daemon off;"]
