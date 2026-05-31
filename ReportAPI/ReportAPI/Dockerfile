FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ReportAPI.csproj", "."]
RUN dotnet restore "ReportAPI.csproj"

COPY . .
RUN dotnet publish "ReportAPI.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8000
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ReportAPI.dll"]
