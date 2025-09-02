FROM mcr.microsoft.com/devcontainers/base:ubuntu-22.04

# Устанавливаем .NET 8 SDK
RUN apt-get update && \
    apt-get install -y wget && \
    wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh && \
    chmod +x ./dotnet-install.sh && \
    ./dotnet-install.sh --channel 8.0 --install-dir /usr/share/dotnet && \
    ln -s /usr/share/dotnet/dotnet /usr/bin/dotnet

# Устанавливаем Entity Framework tools
RUN dotnet tool install --global dotnet-ef

# Добавляем dotnet tools в PATH
ENV PATH="${PATH}:/root/.dotnet/tools"

# Очищаем кеш
RUN apt-get clean && rm -rf /var/lib/apt/lists/* /tmp/* /var/tmp/*