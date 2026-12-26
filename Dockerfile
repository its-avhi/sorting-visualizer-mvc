FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY SortingVisualizerMVC.csproj ./
RUN dotnet restore SortingVisualizerMVC.csproj
COPY . ./
RUN dotnet publish SortingVisualizerMVC.csproj -c Release --no-restore -o /app/publish -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
ENV ASPNETCORE_HTTP_PORTS=80
ENTRYPOINT ["dotnet", "SortingVisualizerMVC.dll"]
