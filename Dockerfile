# Build stage using official .NET 10 SDK
FROM microsoft.com AS build
WORKDIR /src

# Copy project files and restore dependencies
COPY ["src/StokvelVault.Domain/StokvelVault.Domain.csproj", "src/StokvelVault.Domain/"]
COPY ["src/StokvelVault.Application/StokvelVault.Application.csproj", "src/StokvelVault.Application/"]
COPY ["src/StokvelVault.Infrastructure/StokvelVault.Infrastructure.csproj", "src/StokvelVault.Infrastructure/"]
COPY ["src/StokvelVault.Api/StokvelVault.Api.csproj", "src/StokvelVault.Api/"]
RUN dotnet restore "src/StokvelVault.Api/StokvelVault.Api.csproj"

# Copy remaining source code and publish Release build
COPY . .
WORKDIR "/src/src/StokvelVault.Api"
RUN dotnet publish "StokvelVault.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage using lightweight ASP.NET 10 runtime
FROM microsoft.com AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render injects the PORT environment variable (defaults to 8080)
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "StokvelVault.Api.dll"]
