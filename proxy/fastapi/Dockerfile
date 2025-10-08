FROM python:3.10.14-alpine3.20

WORKDIR /app

RUN pip install docker

COPY ./requirements.txt /app/requirements.txt
RUN pip install --no-cache-dir --upgrade -r /app/requirements.txt
#RUN chmod -R 777 /app/squid_log

EXPOSE 8080

COPY ./app/ /app/

CMD ["uvicorn", "main:app", "--reload", "--host", "0.0.0.0", "--port", "8080"]