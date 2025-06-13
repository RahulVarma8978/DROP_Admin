# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
# EXPOSE 8081

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
## Clean previous build output, check if this step is required ?
# RUN dotnet clean
WORKDIR /src
# COPY ["CppaDropDbrkAdmin/CppaDropDbrkAdmin.csproj", "CppaDropDbrkAdmin/"]
# COPY ["CppaDropDbrkAdminApi/CppaDropDbrkAdminApi.csproj", "CppaDropDbrkAdminApi/"]
# RUN dotnet restore "./CppaDropDbrkAdmin/CppaDropDbrkAdmin.csproj"
# RUN dotnet restore "./CppaDropDbrkAdminApi/CppaDropDbrkAdminApi.csproj"
COPY CPPA.Domain/CPPA.Domain.csproj               CPPA.Domain/
COPY CPPA.Persistence/CPPA.Persistence.csproj     CPPA.Persistence/
COPY CPPA.Infrastructure/CPPA.Infrastructure.csproj CPPA.Infrastructure/
COPY CPPA.Application/CPPA.Application.csproj     CPPA.Application/
COPY CPPA.CrossCuttingConcerns/CPPA.CrossCuttingConcerns.csproj CPPA.CrossCuttingConcerns/
COPY CPPA.SharedKernel/CPPA.SharedKernel.csproj   CPPA.SharedKernel/
COPY CPPA.DROP.DataBroker.UI/CPPA.DROP.DataBroker.UI.csproj CPPA.DROP.DataBroker.UI/
 
# Restore just the UI project (pulls in all layers via ProjectReference)
RUN dotnet restore "./CPPA.Domain/CPPA.Domain.csproj"
RUN dotnet restore "./CPPA.Persistence/CPPA.Persistence.csproj"
RUN dotnet restore "./CPPA.Infrastructure/CPPA.Infrastructure.csproj"
RUN dotnet restore "./CPPA.Application/CPPA.Application.csproj"
RUN dotnet restore "./CPPA.CrossCuttingConcerns/CPPA.CrossCuttingConcerns.csproj"
RUN dotnet restore "./CPPA.SharedKernel/CPPA.SharedKernel.csproj"
RUN dotnet restore "./CPPA.DROP.DataBroker.UI/CPPA.DROP.DataBroker.UI.csproj"
COPY . .
WORKDIR "/src/CPPA.DROP.DataBroker.UI"
RUN dotnet build "./CPPA.DROP.DataBroker.UI.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
# FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CPPA.DROP.DataBroker.UI.csproj" -c $BUILD_CONFIGURATION -o /app/publish

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CPPA.DROP.DataBroker.UI.dll"]