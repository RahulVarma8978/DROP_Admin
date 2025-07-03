# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["CPPA.DROP.Consumer.API/CPPA.DROP.Consumer.API.csproj", "CPPA.DROP.Consumer.API/"]
COPY ["CPPA.Application/CPPA.Application.csproj", "CPPA.Application/"]
COPY ["CPPA.CrossCuttingConcerns/CPPA.CrossCuttingConcerns.csproj", "CPPA.CrossCuttingConcerns/"]
COPY ["CPPA.SharedKernel/CPPA.SharedKernel.csproj", "CPPA.SharedKernel/"]
COPY ["CPPA.Infrastructure/CPPA.Infrastructure.csproj", "CPPA.Infrastructure/"]
COPY ["CPPA.Persistence/CPPA.Persistence.csproj", "CPPA.Persistence/"]
COPY ["CPPA.Domain/CPPA.Domain.csproj", "CPPA.Domain/"]
RUN dotnet restore "./CPPA.DROP.Consumer.API/CPPA.DROP.Consumer.API.csproj"
COPY . .
WORKDIR "/src/CPPA.DROP.Consumer.API"
RUN dotnet build "./CPPA.DROP.Consumer.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CPPA.DROP.Consumer.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CPPA.DROP.Consumer.API.dll"]