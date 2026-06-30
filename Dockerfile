FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["StackOverflowLite.API/StackOverflowLite.API.csproj", "StackOverflowLite.API/"]
COPY ["StackOverflowLite.Application/StackOverflowLite.Application.csproj", "StackOverflowLite.Application/"]
COPY ["StackOverflowLite.Domain/StackOverflowLite.Domain.csproj", "StackOverflowLite.Domain/"]
COPY ["StackOverflowLite.Infrastructure/StackOverflowLite.Infrastructure.csproj", "StackOverflowLite.Infrastructure/"]
COPY ["StackOverflowLite.Persistence/StackOverflowLite.Persistence.csproj", "StackOverflowLite.Persistence/"]
RUN dotnet restore "StackOverflowLite.API/StackOverflowLite.API.csproj"

COPY . .
WORKDIR "/src/StackOverflowLite.API"
RUN dotnet build "StackOverflowLite.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "StackOverflowLite.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StackOverflowLite.API.dll"]
