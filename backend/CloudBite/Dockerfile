FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["CloudBite.csproj", "./"]
RUN dotnet restore "CloudBite.csproj"
COPY . .
RUN dotnet build "CloudBite.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CloudBite.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CloudBite.dll"]
