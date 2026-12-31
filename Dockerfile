FROM microsoft.com AS build
WORKDIR /src

COPY ["src/StokvelVault.Domain/StokvelVault.Domain.csproj", "src/StokvelVault.Domain/"]
COPY ["src/StokvelVault.Application/StokvelVault.Application.csproj", "src/StokvelVault.Application/"]
COPY ["src/StokvelVault.Infrastructure/StokvelVault.Infrastructure.csproj", "src/StokvelVault.Infrastructure/"]
COPY ["src/StokvelVault.Api/StokvelVault.Api.csproj", "src/StokvelVault.Api/"]
RUN dotnet restore "src/StokvelVault.Api/StokvelVault.Api.csproj"

COPY . .
WORKDIR "/src/src/StokvelVault.Api"
RUN dotnet publish "StokvelVault.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM microsoft.com AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "StokvelVault.Api.dll"]
