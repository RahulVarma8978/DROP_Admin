# Stage 1: Base image for runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
# Expose HTTP port 80 for Azure
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
 
# Stage 2: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
 
# Copy only project files first for layer caching
#### COPY CPPA.DROP.Admin.UI/CPPA.DROP.Admin.UI.csproj CPPA.DROP.Admin.UI/
COPY CPPA.Domain/CPPA.Domain.csproj CPPA.Domain/
# COPY CPPA.Persistence/CPPA.Persistence.csproj CPPA.Persistence/
# COPY CPPA.Infrastructure/CPPA.Infrastructure.csproj CPPA.Infrastructure/
# COPY CPPA.Application/CPPA.Application.csproj CPPA.Application/
# COPY CPPA.CrossCuttingConcerns/CPPA.CrossCuttingConcerns.csproj CPPA.CrossCuttingConcerns/
COPY CPPA.SharedKernel/CPPA.SharedKernel.csproj CPPA.SharedKernel/
COPY CPPA.DROP.Admin.UI/CPPA.DROP.Admin.UI.csproj CPPA.DROP.Admin.UI/
 
# Restore dependencies only for Admin UI (which pulls in all referenced layers)
WORKDIR /src/CPPA.DROP.Admin.UI
# RUN dotnet restore "CPPA.DROP.Admin.UI.csproj"
 
# Copy full source tree
COPY . .
WORKDIR /src/CPPA.DROP.Admin.UI
 RUN dotnet build "CPPA.DROP.Admin.UI.csproj" -c $BUILD_CONFIGURATION -o /app/build
# Publish with optimized static content
# RUN dotnet publish "CPPA.DROP.Admin.UI.csproj" \
#     -c $BUILD_CONFIGURATION \
#     -o /app/publish \
#     -p:PublishProfile=FolderProfile
#     /p:UseAppHost=false


# RUN dotnet publish -v d "CPPA.DROP.Admin.UI.csproj" -c $BUILD_CONFIGURATION -o /app/publish -p:PublishProfile=FolderProfile

RUN dotnet publish -v d "CPPA.DROP.Admin.UI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Stage 3: Final runtime image
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
 
# Entry point for Blazor WASM Hosted UI
ENTRYPOINT ["dotnet", "CPPA.DROP.Admin.UI.dll"]
