# مرحله build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# فقط فایل csproj را کپی می‌کنیم
COPY *.csproj ./

# restore پروژه
RUN dotnet restore "./Swagger.GateWay.csproj"

# کپی بقیه فایل‌ها
COPY . .

# publish پروژه
RUN dotnet publish "Swagger.GateWay.csproj" -c Release -o /app/publish /p:UseAppHost=false

# مرحله runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# کپی خروجی publish
COPY --from=build /app/publish .

# پورت داخل کانتینر
EXPOSE 8899

# اجرای برنامه
ENTRYPOINT ["dotnet", "Swagger.GateWay.dll"]