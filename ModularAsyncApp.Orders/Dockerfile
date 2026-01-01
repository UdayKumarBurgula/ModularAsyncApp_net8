FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore ModularAsyncApp.Orders/ModularAsyncApp.Orders.csproj
RUN dotnet publish ModularAsyncApp.Orders/ModularAsyncApp.Orders.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "ModularAsyncApp.Orders.dll"]
