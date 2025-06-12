FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY CPPA.Domain/CPPA.Domain.csproj                   CPPA.Domain/
COPY CPPA.Persistence/CPPA.Persistence.csproj         CPPA.Persistence/
COPY CPPA.Infrastructure/CPPA.Infrastructure.csproj   CPPA.Infrastructure/
COPY CPPA.Application/CPPA.Application.csproj         CPPA.Application/
COPY CPPA.CrossCuttingConcerns/CPPA.CrossCuttingConcerns.csproj CPPA.CrossCuttingConcerns/
COPY CPPA.SharedKernel/CPPA.SharedKernel.csproj       CPPA.SharedKernel/

# <-- corrected line:
COPY CPPA.Drop.Admin/CPPA.Drop.Admin.UI.csproj         CPPA.Drop.Admin/

RUN dotnet restore "./CPPA.Domain/CPPA.Domain.csproj"
RUN dotnet restore "./CPPA.Persistence/CPPA.Persistence.csproj"
RUN dotnet restore "./CPPA.Infrastructure/CPPA.Infrastructure.csproj"
RUN dotnet restore "./CPPA.Application/CPPA.Application.csproj"
RUN dotnet restore "./CPPA.CrossCuttingConcerns/CPPA.CrossCuttingConcerns.csproj"
RUN dotnet restore "./CPPA.SharedKernel/CPPA.SharedKernel.csproj"
# <-- corrected restore:
RUN dotnet restore "./CPPA.Drop.Admin/CPPA.Drop.Admin.UI.csproj"

# copy everything else
COPY . .

WORKDIR "/src/CPPA.Drop.Admin"
# <-- corrected build & publish:
RUN dotnet build "CPPA.Drop.Admin.UI.csproj" -c $BUILD_CONFIGURATION -o /app/build
RUN dotnet publish "CPPA.Drop.Admin.UI.csproj" -c $BUILD_CONFIGURATION -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CPPA.Drop.Admin.UI.dll"]
