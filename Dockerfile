FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Copy the csproj and restore as distinct layers
COPY ["Odelagi.Backend.csproj", "."]
RUN dotnet restore "./Odelagi.Backend.csproj"

# Copy the rest of the code and build
COPY . .
WORKDIR "/src/."
RUN dotnet build "./Odelagi.Backend.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Odelagi.Backend.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Odelagi.Backend.dll"]
