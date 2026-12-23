FROM mcr.microsoft.com/dotnet/sdk:11.0

WORKDIR /app
RUN chown $APP_UID /app
USER $APP_UID

COPY --chown=$APP_UID . .
RUN dotnet build

# Self-signed certificate for the HTTPS port.
RUN dotnet dev-certs https

EXPOSE 7212 5241
CMD ["dotnet", "run"]
