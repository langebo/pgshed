FROM postgres:18

RUN apt update && apt install -y curl postgresql-18-cron \
    && echo "shared_preload_libraries='pg_cron'" >> /usr/share/postgresql/postgresql.conf.sample \
    && echo "cron.database_name='postgres'" >> /usr/share/postgresql/postgresql.conf.sample \
    && echo "cron.log_statement='off'" >> /usr/share/postgresql/postgresql.conf.sample
