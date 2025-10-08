FROM ubuntu/squid:4.10-20.04_beta

# デフォルトの設定ファイルを追加
COPY squid.conf /etc/squid/squid.conf

# エントリポイントスクリプトのコピー
COPY entrypoint.sh /usr/local/bin/entrypoint.sh
RUN chmod +x /usr/local/bin/entrypoint.sh

# デフォルトのコマンドをエントリポイントスクリプトに変更
ENTRYPOINT ["/usr/local/bin/entrypoint.sh"]

