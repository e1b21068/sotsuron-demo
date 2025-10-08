#!/bin/bash

# 設定ファイルのポートを置換（必要に応じて）
# sed -i "s/http_port .*/http_port 3128/" /etc/squid/squid.conf
chown squid:squid /var/log/squid
chmod 777 /var/log/squid

# Squidを起動
exec squid -N -d 1
