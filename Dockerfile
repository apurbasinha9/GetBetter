FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY GetBetter/GetBetter.csproj GetBetter/
RUN dotnet restore GetBetter/GetBetter.csproj

COPY GetBetter/ GetBetter/
RUN dotnet publish GetBetter/GetBetter.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "GetBetter.dll"]
