FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["RAC.API/RAC.API.csproj", "RAC.API/"]
COPY ["RAC.Application/RAC.Application.csproj", "RAC.Application/"]
COPY ["RAC.Domain/RAC.Domain.csproj", "RAC.Domain/"]
COPY ["RAC.Infrastructure/RAC.Infrastructure.csproj", "RAC.Infrastructure/"]

RUN dotnet restore "RAC.API/RAC.API.csproj"

COPY . .

RUN dotnet publish "RAC.API/RAC.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "RAC.API.dll"]