# The Linux x64 Flutter that tool/goldens.sh draws the goldens with, the version of the flutter-viewer job of ci.yml.
FROM ubuntu:24.04
ARG FLUTTER_VERSION
RUN apt-get update \
	&& apt-get install -y --no-install-recommends curl git unzip xz-utils ca-certificates \
	&& rm -rf /var/lib/apt/lists/*
RUN curl -sSL "https://storage.googleapis.com/flutter_infra_release/releases/stable/linux/flutter_linux_${FLUTTER_VERSION}-stable.tar.xz" | tar -xJ -C /opt \
	&& git config --global --add safe.directory '*'
ENV PATH=/opt/flutter/bin:$PATH
RUN flutter --disable-analytics && flutter precache --no-android --no-ios
