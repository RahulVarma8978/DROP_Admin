# Stage 1: Build UI (Client + optional server)
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-ui
WORKDIR /src
 
# Copy project files for layer caching
COPY CPPA.Domain/CPPA.Domain.csproj CPPA.Domain/
COPY CPPA.Persistence/CPPA.Persistence.csproj CPPA.Persistence/
COPY CPPA.Infrastructure/CPPA.Infrastructure.csproj CPPA.Infrastructure/
COPY CPPA.Application/CPPA.Application.csproj CPPA.Application/
COPY CPPA.CrossCuttingConcerns/CPPA.CrossCuttingConcerns.csproj CPPA.CrossCuttingConcerns/
COPY CPPA.SharedKernel/CPPA.SharedKernel.csproj CPPA.SharedKernel/
COPY CPPA.DROP.Admin.UI/CPPA.DROP.Admin.UI.csproj CPPA.DROP.Admin.UI/
 
# Restore the Admin UI project (pulls in referenced layers)
WORKDIR /src/CPPA.DROP.Admin.UI
RUN dotnet restore "CPPA.DROP.Admin.UI.csproj"
 
# Copy full source tree
COPY . .
WORKDIR /src/CPPA.DROP.Admin.UI
 
# Publish the Blazor Admin UI
RUN dotnet publish "CPPA.DROP.Admin.UI.csproj" -c Release -o /app/publish /p:UseAppHost=false
 
# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime-ui
WORKDIR /app
COPY --from=build-ui /app/publish ./
 
# Expose the HTTP port
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
 
ENTRYPOINT ["dotnet", "CPPA.DROP.Admin.UI.dll"]
