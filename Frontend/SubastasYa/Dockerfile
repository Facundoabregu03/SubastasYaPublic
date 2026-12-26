FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build 

WORKDIR /src 

COPY ["Frontend/SubastasYa/SubastasYa.csproj", "Frontend/SubastasYa/"]
COPY ["Backend/Application/Application.csproj", "Backend/Application/"]
COPY ["Backend/Infrastructure/Infrastructure.csproj", "Backend/Infrastructure/"]
COPY ["Backend/Domain/Domain.csproj", "Backend/Domain/"]

RUN dotnet restore "Frontend/SubastasYa/SubastasYa.csproj" 

COPY Frontend/SubastasYa/ Frontend/SubastasYa/
COPY Backend/Application/ Backend/Application/
COPY Backend/Infrastructure/ Backend/Infrastructure/
COPY Backend/Domain/ Backend/Domain/

RUN dotnet publish Frontend/SubastasYa/SubastasYa.csproj -c Release -o /app/publish

COPY Backend/API/wwwroot/seed-images/ /app/publish/wwwroot/seed-images/
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime 
WORKDIR /app 
COPY --from=build /app/publish . 


EXPOSE 8080 
ENTRYPOINT ["dotnet", "SubastasYa.dll"] 