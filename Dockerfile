FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG PROJECT_NAME
WORKDIR /src
COPY src/${PROJECT_NAME}/${PROJECT_NAME}.csproj src/${PROJECT_NAME}/
RUN dotnet restore src/${PROJECT_NAME}/${PROJECT_NAME}.csproj
COPY src/${PROJECT_NAME}/ src/${PROJECT_NAME}/
RUN dotnet publish src/${PROJECT_NAME}/${PROJECT_NAME}.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
ARG PROJECT_NAME
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENV PROJECT_DLL=${PROJECT_NAME}.dll
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "dotnet $PROJECT_DLL"]