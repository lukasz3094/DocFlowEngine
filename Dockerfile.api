FROM mcr.microsoft.com/dotnet/sdk:10.0 AS dev
WORKDIR /src
ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_USE_POLLING_FILE_WATCHER=true
CMD ["dotnet", "watch", "run", "--project", "src/DocFlow.Api/DocFlow.Api.csproj", "--no-launch-profile"]

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/DocFlow.Api/DocFlow.Api.csproj src/DocFlow.Api/
RUN dotnet restore "src/DocFlow.Api/DocFlow.Api.csproj"
COPY . .
RUN dotnet publish "src/DocFlow.Api/DocFlow.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
COPY --from=build /app/publish .
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "DocFlow.Api.dll"]
