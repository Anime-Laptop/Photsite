
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY ["Phosite.Backend.csproj", "./"]

RUN dotnet restore "Phosite.Backend.csproj"

COPY . .

RUN dotnet publish "Phosite.Backend.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["sh", "-c", "dotnet Phosite.Backend.dll --urls http://0.0.0.0:${PORT:-8080}"]
