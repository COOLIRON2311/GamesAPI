FROM postgres:16

WORKDIR /docker-entrypoint-initdb.d/

COPY video_games.sql.gz ./

WORKDIR /
