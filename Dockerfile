FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

COPY *.sln .
COPY GamesApi/*.csproj ./GamesApi/
RUN dotnet restore --verbosity n

COPY GamesApi/. ./GamesApi/
WORKDIR /source/GamesApi
RUN dotnet publish -c release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app ./

ENV ASPNETCORE_ENVIRONMENT=Development

ENTRYPOINT ["dotnet", "GamesApi.dll"]
