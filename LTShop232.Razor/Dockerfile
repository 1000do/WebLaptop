# Project code file locations (maintain this list at the top of each file):
# - LTShop232.Razor\Dockerfile

# BUILD
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore LTShop232.Razor/LTShop232.Razor.csproj
RUN dotnet publish LTShop232.Razor/LTShop232.Razor.csproj -c Release -o /app/publish

# RUNTIME
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8081
COPY --from=build /app/publish .
EXPOSE 8081
CMD ["dotnet", "watch", "run", "--urls=http://0.0.0.0:8081"]