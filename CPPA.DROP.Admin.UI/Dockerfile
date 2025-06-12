FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
 
# Copy only .csproj files for layer‐caching
COPY CPPA.Domain/CPPA.Domain.csproj               CPPA.Domain/
COPY CPPA.Persistence/CPPA.Persistence.csproj     CPPA.Persistence/
COPY CPPA.Infrastructure/CPPA.Infrastructure.csproj CPPA.Infrastructure/
COPY CPPA.Application/CPPA.Application.csproj     CPPA.Application/
COPY CPPA.CrossCuttingConcerns/CPPA.CrossCuttingConcerns.csproj CPPA.CrossCuttingConcerns/
COPY CPPA.SharedKernel/CPPA.SharedKernel.csproj   CPPA.SharedKernel/
COPY CPPA.DROP.Admin.UI/CPPA.DROP.Admin.UI.csproj CPPA.DROP.Admin.UI/
 
# Restore just the UI project (pulls in all layers via ProjectReference)
WORKDIR /src/CPPA.DROP.Admin.UI
RUN dotnet restore "CPPA.DROP.Admin.UI.csproj"
 
# Copy full source and publish to /app/publish
COPY . .
RUN dotnet publish "CPPA.DROP.Admin.UI.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false
 
# ---------- Stage 2: Serve static files with Nginx on port 8080 ----------
FROM nginx:alpine AS runtime
WORKDIR /app
 
# Remove default nginx content
RUN rm -rf /usr/share/nginx/html/*
 
# Copy custom nginx config to listen on 8080
COPY nginx.conf /etc/nginx/conf.d/default.conf
 
# Copy published wwwroot into nginx
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
 
# Expose the container port
EXPOSE 8080
 
# Start Nginx
CMD ["nginx", "-g", "daemon off;"]
