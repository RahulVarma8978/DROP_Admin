# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated8.0 AS base
WORKDIR /home/site/wwwroot
EXPOSE 80


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["CPPA.DROP.Admin.Azure.Functions/CPPA.DROP.Admin.Azure.Functions.csproj", "CPPA.DROP.Admin.Azure.Functions/"]
RUN dotnet restore "./CPPA.DROP.Admin.Azure.Functions/CPPA.DROP.Admin.Azure.Functions.csproj"
COPY . .
WORKDIR "/src/CPPA.DROP.Admin.Azure.Functions"
RUN dotnet build "./CPPA.DROP.Admin.Azure.Functions.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CPPA.DROP.Admin.Azure.Functions.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /home/site/wwwroot
COPY --from=publish /app/publish .
ENV AzureWebJobsScriptRoot=/home/site/wwwroot \
    AzureFunctionsJobHost__Logging__Console__IsEnabled=true

    # (Optional) Set entrypoint explicitly
ENTRYPOINT [ "/azure-functions-host/Microsoft.Azure.Functions.JobHost" ]


# # new   dockerfile
# # Base image with Azure Functions host and .NET 8 support
# FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated8.0 AS base
# WORKDIR /home/site/wwwroot
# EXPOSE 80

# # Build and publish stage
# FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
# ARG BUILD_CONFIGURATION=Release
# WORKDIR /src
# COPY ["CPPA.DROP.Admin.Azure.Functions/CPPA.DROP.Admin.Azure.Functions.csproj", "CPPA.DROP.Admin.Azure.Functions/"]
# RUN dotnet restore "CPPA.DROP.Admin.Azure.Functions/CPPA.DROP.Admin.Azure.Functions.csproj"
# COPY . .
# WORKDIR "/src/CPPA.DROP.Admin.Azure.Functions"
# RUN dotnet publish "CPPA.DROP.Admin.Azure.Functions.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# # Final stage
# FROM base AS final
# WORKDIR /home/site/wwwroot
# COPY --from=build /app/publish .

# # Environment variables
# ENV AzureWebJobsScriptRoot=/home/site/wwwroot \
#     AzureFunctionsJobHost__Logging__Console__IsEnabled=true

# # (Optional) Set entrypoint explicitly
# ENTRYPOINT [ "/azure-functions-host/Microsoft.Azure.Functions.JobHost" ]
