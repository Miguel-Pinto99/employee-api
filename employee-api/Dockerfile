FROM mcr.microsoft.com/dotnet/sdk:11.0

WORKDIR /app
RUN chown $APP_UID /app
USER $APP_UID

COPY --chown=$APP_UID . .
RUN dotnet build

EXPOSE 5039
CMD ["dotnet", "run"]
