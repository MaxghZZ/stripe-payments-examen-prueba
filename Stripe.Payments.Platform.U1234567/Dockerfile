FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Stripe.Payments.Platform.U1234567/Stripe.Payments.Platform.U1234567.csproj", "Stripe.Payments.Platform.U1234567/"]
RUN dotnet restore "Stripe.Payments.Platform.U1234567/Stripe.Payments.Platform.U1234567.csproj"
COPY . .
WORKDIR "/src/Stripe.Payments.Platform.U1234567"
RUN dotnet build "./Stripe.Payments.Platform.U1234567.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Stripe.Payments.Platform.U1234567.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Stripe.Payments.Platform.U1234567.dll"]
