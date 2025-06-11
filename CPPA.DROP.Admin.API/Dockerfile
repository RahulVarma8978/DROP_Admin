### Dockerfile for Admin API (CPPA.DROP.Admin.API)
# Base runtime for debugging or production
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
# Set user (defined by your environment)
USER $APP_UID
WORKDIR /app
 
# Expose debug and HTTP ports
EXPOSE 8080 8081
ENV ASPNETCORE_URLS=http://+:8080
 
# Stage: Build all layers
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
 
# Copy solution and class library projects
#COPY CPPA.sln ./
COPY CPPA.Domain/CPPA.Domain.csproj CPPA.Domain/
COPY CPPA.Persistence/CPPA.Persistence.csproj CPPA.Persistence/
COPY CPPA.Infrastructure/CPPA.Infrastructure.csproj CPPA.Infrastructure/
COPY CPPA.Application/CPPA.Application.csproj CPPA.Application/
COPY CPPA.CrossCuttingConcerns/CPPA.CrossCuttingConcerns.csproj CPPA.CrossCuttingConcerns/
COPY CPPA.SharedKernel/CPPA.SharedKernel.csproj CPPA.SharedKernel/
 
# Copy Admin API project
COPY CPPA.DROP.Admin.API/CPPA.DROP.Admin.API.csproj CPPA.DROP.Admin.API/
 
# Restore all projects
# RUN dotnet restore CPPA.sln
 
# Copy full source and build
COPY . .
WORKDIR /src/CPPA.DROP.Admin.API
RUN dotnet build "CPPA.DROP.Admin.API.csproj" -c $BUILD_CONFIGURATION -o /app/build
 
# Publish without a platform-specific app host
RUN dotnet publish "CPPA.DROP.Admin.API.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false
 
# Stage: Final runtime
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
 
ENTRYPOINT ["dotnet", "CPPA.DROP.Admin.API.dll"]
