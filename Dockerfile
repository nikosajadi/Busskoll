# Builds the server and the simulator, and runs both in one container.
# One container is enough for the demo: the simulator reaches the server on
# localhost:5080, the same as on a developer's computer.

# Step 1: build with the full SDK.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY server/ server/
COPY simulator/ simulator/
RUN dotnet publish server -c Release -o /app/server
RUN dotnet publish simulator -c Release -o /app/simulator

# Step 2: keep only what is needed to run.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=5080
EXPOSE 5080
USER $APP_UID

# If one of the two stops, the container stops too, so the host restarts it.
CMD ["bash", "-c", "dotnet server/Server.dll & dotnet simulator/Simulator.dll & wait -n; exit 1"]
