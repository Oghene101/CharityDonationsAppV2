FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["CharityDonationsAppV2.Presentation/CharityDonationsAppV2.Presentation.csproj", "CharityDonationsAppV2.Presentation/"]
RUN dotnet restore "CharityDonationsAppV2.Presentation/CharityDonationsAppV2.Presentation.csproj"
COPY . .
WORKDIR "/src/CharityDonationsAppV2.Presentation"
RUN dotnet build "./CharityDonationsAppV2.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CharityDonationsAppV2.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CharityDonationsAppV2.Presentation.dll"]
