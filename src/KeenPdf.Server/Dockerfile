FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
RUN apt-get update && apt-get install -y clang zlib1g-dev
WORKDIR /src
COPY . .
RUN dotnet publish src/KeenPdf.Server -c Release -r linux-x64 -o /app/publish

FROM debian:bookworm-slim
RUN apt-get update && apt-get install -y --no-install-recommends \
    libfontconfig1 \
    libfreetype6 \
    fonts-liberation \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build /app/publish/ .

ENV Host=0.0.0.0
ENV Port=7860
ENV AuthRequired=false
EXPOSE 7860

ENTRYPOINT ["./KeenPdf.Server"]
