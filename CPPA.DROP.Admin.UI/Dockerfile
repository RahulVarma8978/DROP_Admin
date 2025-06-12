# Stage 1: Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
# Listen on port 8080 inside the container
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
 
# Stage 2: Build (restore → publish)
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
 
# Copy only project files for layer‐caching
COPY CPPA.Domain/CPPA.Domain.csproj                                    CPPA.Domain/
COPY CPPA.Persistence/CPPA.Persistence.csproj                          CPPA.Persistence/
COPY CPPA.Infrastructure/CPPA.Infrastructure.csproj                    CPPA.Infrastructure/
COPY CPPA.Application/CPPA.Application.csproj                          CPPA.Application/
COPY CPPA.CrossCuttingConcerns/CPPA.CrossCuttingConcerns.csproj        CPPA.CrossCuttingConcerns/
COPY CPPA.SharedKernel/CPPA.SharedKernel.csproj                        CPPA.SharedKernel/
COPY CPPA.DROP.Admin.UI/CPPA.DROP.Admin.UI.csproj                      CPPA.DROP.Admin.UI/
 
# Restore only the Admin UI project (pulls in all referenced layers)
WORKDIR /src/CPPA.DROP.Admin.UI
RUN dotnet restore "CPPA.DROP.Admin.UI.csproj"
 
# Copy everything else and publish
COPY . .
RUN dotnet publish "CPPA.DROP.Admin.UI.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    -v d \
    /p:UseAppHost=false
 
# Stage 3: Final image
FROM base AS final
WORKDIR /app
 
# Copy the published output
COPY --from=build /app/publish ./
 
# Run the Blazor WASM host (if you later migrate to a hosted model)
ENTRYPOINT ["dotnet", "CPPA.DROP.Admin.UI.dll"]
