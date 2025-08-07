FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
RUN apt update && apt install -y ffmpeg
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Shared/SadeceMotor.Shared/SadeceMotor.Shared.csproj", "Shared/SadeceMotor.Shared/"]
COPY ["Shared/SadeceMotor.Shared.EntityFramework/SadeceMotor.Shared.EntityFramework.csproj", "Shared/SadeceMotor.Shared.EntityFramework/"]
COPY ["Shared/Media.Consumer/Media.Consumer.csproj", "Shared/Media.Consumer/"]
COPY ["Services/ClassifiedAd/ClassifiedAds.Data.Relational/ClassifiedAds.Data.Relational.csproj", "Services/ClassifiedAd/ClassifiedAds.Data.Relational/"]
RUN dotnet restore "Shared/Media.Consumer/Media.Consumer.csproj"
COPY . .
WORKDIR "/src/Shared/Media.Consumer"
RUN dotnet build "Media.Consumer.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Media.Consumer.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV RELEASE_TYPE=Production
ENTRYPOINT ["dotnet", "Media.Consumer.dll"]
