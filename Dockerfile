FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY FieldDispatch.slnx ./
COPY src/FieldDispatch.Domain/FieldDispatch.Domain.csproj src/FieldDispatch.Domain/
COPY src/FieldDispatch.Infrastructure/FieldDispatch.Infrastructure.csproj src/FieldDispatch.Infrastructure/
COPY src/FieldDispatch.Web/FieldDispatch.Web.csproj src/FieldDispatch.Web/
RUN dotnet restore src/FieldDispatch.Web/FieldDispatch.Web.csproj

COPY src/ src/
RUN dotnet publish src/FieldDispatch.Web/FieldDispatch.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "FieldDispatch.Web.dll"]
