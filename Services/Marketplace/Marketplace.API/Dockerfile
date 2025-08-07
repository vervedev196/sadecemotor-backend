FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Services/Marketplace/Marketplace.API/Marketplace.API.csproj", "Services/Marketplace/Marketplace.API/"]
COPY ["Services/Marketplace/Marketplace.Data.Relational/Marketplace.Data.Relational.csproj", "Services/Marketplace/Marketplace.Data.Relational/"]
COPY ["Shared/SadeceMotor.Shared/SadeceMotor.Shared.csproj", "Shared/SadeceMotor.Shared/"]
COPY ["Shared/SadeceMotor.Shared.EntityFramework/SadeceMotor.Shared.EntityFramework.csproj", "Shared/SadeceMotor.Shared.EntityFramework/"]
RUN dotnet restore "Services/Marketplace/Marketplace.API/Marketplace.API.csproj"
COPY . .
WORKDIR "/src/Services/Marketplace/Marketplace.API"
RUN dotnet build "Marketplace.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Marketplace.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ARG NR_ENV
ENV NR_ENV=${NR_ENV}
USER root
RUN apt-get update && apt-get install -y wget ca-certificates gnupg \
&& echo 'deb http://apt.newrelic.com/debian/ newrelic non-free' | tee /etc/apt/sources.list.d/newrelic.list \
&& wget https://download.newrelic.com/548C16BF.gpg \
&& apt-key add 548C16BF.gpg \
&& apt-get update \
&& apt-get install -y 'newrelic-dotnet-agent' \
&& rm -rf /var/lib/apt/lists/*

ENV CORECLR_ENABLE_PROFILING=1 \
CORECLR_PROFILER={36032161-FFC0-4B61-B559-F6C5D41BAE5A} \
CORECLR_NEWRELIC_HOME=/usr/local/newrelic-dotnet-agent \
CORECLR_PROFILER_PATH=/usr/local/newrelic-dotnet-agent/libNewRelicProfiler.so \
NEW_RELIC_LICENSE_KEY=eu01xxbd924db1bb28ac54061b139124FFFFNRAL \
NEW_RELIC_APP_NAME="${NR_ENV}-marketplace-api"
USER $APP_UID

ENTRYPOINT ["dotnet", "Marketplace.API.dll"]
