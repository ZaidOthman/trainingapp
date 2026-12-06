# syntax=docker/dockerfile:1
# GCE Soft Training App - container image (multi-stage: build with the SDK, run with the small runtime image)

# ---------- Stage 1: build ----------
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY TrainingApp/TrainingApp.csproj TrainingApp/
RUN dotnet restore TrainingApp/TrainingApp.csproj
COPY TrainingApp/ TrainingApp/
RUN dotnet publish TrainingApp/TrainingApp.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---------- Stage 2: run ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Run as the built-in NON-ROOT user "app" (runtime security control).
USER app

# Docker asks the app "are you alive?" every 15 seconds (the runtime image has no curl, so bash is used).
HEALTHCHECK --interval=15s --timeout=5s --start-period=40s --retries=3 \
  CMD bash -c 'exec 3<>/dev/tcp/127.0.0.1/8080 && printf "GET /health/live HTTP/1.0\r\nHost: localhost\r\n\r\n" >&3 && head -n1 <&3 | grep -q " 200 "' || exit 1

ENTRYPOINT ["dotnet", "TrainingApp.dll"]
