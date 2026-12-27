# construído a partir da pasta principal, por causa do Directory.Build.props
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS construir
WORKDIR /oficina
COPY Directory.Build.props ./
COPY api/Oficina.Api.csproj api/
RUN dotnet restore api
COPY api api
RUN dotnet publish api -c Release -o /pronto --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=construir /pronto .
RUN mkdir /chaves && chown $APP_UID /chaves
USER $APP_UID
ENTRYPOINT ["dotnet", "Oficina.Api.dll"]
