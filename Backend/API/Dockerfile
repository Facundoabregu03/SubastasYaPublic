FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build 
WORKDIR /src 

COPY ["Backend/API/API.csproj", "Backend/API/"]
COPY ["Backend/Application/Application.csproj", "Backend/Application/"]
COPY ["Backend/Infrastructure/Infrastructure.csproj", "Backend/Infrastructure/"]
COPY ["Backend/Domain/Domain.csproj", "Backend/Domain/"]

RUN dotnet restore "Backend/API/API.csproj" 

COPY Backend/API/ Backend/API/
COPY Backend/Application/ Backend/Application/
COPY Backend/Infrastructure/ Backend/Infrastructure/
COPY Backend/Domain/ Backend/Domain/

RUN dotnet publish Backend/API/API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime 

WORKDIR /app 

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish . 

EXPOSE 8080 

ENTRYPOINT ["dotnet", "API.dll"] 