# Multi-stage build for the run-once MyO Order Dispatcher.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/MyoOrderDispatcher/MyoOrderDispatcher.csproj src/MyoOrderDispatcher/
RUN dotnet restore src/MyoOrderDispatcher/MyoOrderDispatcher.csproj

COPY src/ src/
RUN dotnet publish src/MyoOrderDispatcher/MyoOrderDispatcher.csproj \
    -c Release -o /app --no-restore

# Runtime image (no ASP.NET runtime needed — this is a console job).
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app .

# Run as the non-root user shipped in the base image.
USER $APP_UID

ENTRYPOINT ["dotnet", "MyoOrderDispatcher.dll"]
