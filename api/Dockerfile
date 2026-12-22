# Trueline API image. Build context: the api/ folder.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# The OpenAPI document is already committed in /contracts; don't regenerate it in any build here.
ENV OpenApiGenerateDocuments=false

# Restore first so the package layer is cached between builds.
COPY Directory.Build.props Directory.Packages.props dotnet-tools.json ./
COPY src/Trueline.Domain/Trueline.Domain.csproj src/Trueline.Domain/
COPY src/Trueline.Application/Trueline.Application.csproj src/Trueline.Application/
COPY src/Trueline.Infrastructure/Trueline.Infrastructure.csproj src/Trueline.Infrastructure/
COPY src/Trueline.Api/Trueline.Api.csproj src/Trueline.Api/
RUN dotnet restore src/Trueline.Api/Trueline.Api.csproj && dotnet tool restore

COPY src/ src/

RUN dotnet publish src/Trueline.Api/Trueline.Api.csproj -c Release -o /out --no-restore

# A single executable that applies pending migrations; Fly runs it as the release command.
# Building it starts the API's host only to find the DbContext, so it needs a placeholder
# connection string. At run time it reads ConnectionStrings__Default from the environment.
RUN ConnectionStrings__Default="Host=unused" dotnet ef migrations bundle \
      --project src/Trueline.Infrastructure --startup-project src/Trueline.Api \
      --self-contained -r linux-x64 -o /out/efbundle

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /out .
USER $APP_UID
EXPOSE 8080
# CMD, not ENTRYPOINT: Fly runs the release command (/app/efbundle) in place of CMD.
CMD ["dotnet", "Trueline.Api.dll"]
