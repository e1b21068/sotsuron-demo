from fastapi import FastAPI, File, UploadFile, Form, HTTPException, Request
from pydantic import BaseModel
import subprocess
import os
from directory_manager import DirectoryManager
import docker
from get_port import get_container_ports
from fastapi.responses import JSONResponse, FileResponse
from fastapi.middleware.cors import CORSMiddleware
from typing import Optional, Dict
from pathlib import Path
import json
import time
from datetime import datetime, timedelta
import asyncio
from enum import Enum
from ldap3 import Server, Connection, ALL
import re
import hashlib
import uuid
from collections import defaultdict
import logging

app = FastAPI(root_path="/student")

origins = [
    "(アクセス元URL)",
]

app.add_middleware(
    CORSMiddleware,
    allow_origins=origins,
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# 取得ログパターン
count_pattern = re.compile(r"\((.*?)\)")

# LDAPサーバー設定
LDAP_SERVER="(LDAPサーバURL)"
LDAP_PORT=389
LDAP_SEARCH_BASE="(受検者ロール情報)"
LDAP_BASE_DN="(管理者ロール情報)"
#LDAP_USER_FIELD="uid"
LDAP_USER_FIELD="CN"

# プロキシごと、ユーザーごとのアクセス情報を保持する辞書
proxy_user_access_times = {}

# 科目毎に試験時間を管理する辞書
exam_times = {}

# グローバルな試験フラグ
exam_status = {}

# VMブロック設定
vm_block_setting = {}

# プロセスカウント
process_count = {}

# ユーザーアクセス管理タスク
tasks = {}

logging.basicConfig(level=logging.DEBUG)

class UserLogin(BaseModel):
    username: str
    password: str

class Container(BaseModel):
    container_name: str

class LabelRequest(BaseModel):
    label: str

class FileRequest(BaseModel):
    save_directory: str
    filename: str

class UserRequest(BaseModel):
    user: str

class VMSet(str, Enum):
    true = "True"
    false = "False"

class VMSetting(BaseModel):
    container_name: str
    vmset: VMSet

class LogText(BaseModel):
    log: str
    username: str

#開始時処理
@app.on_event("startup")
async def startup_event():
    process_count = defaultdict(int)


# LDAP認証
def authenticate_user(username: str, password: str):
    server = Server(LDAP_SERVER, get_info=ALL)
    user_dn = f"{LDAP_USER_FIELD}={username},{LDAP_SEARCH_BASE}"
    try:
        with Connection(server, user_dn, password, auto_bind=True) as conn:
            if not conn.bind():
                raise HTTPException(
                    status_code=401, 
                    detail="Invalid credentials",
                    headers={"WWW-Authenticate": "Bearer"},
                )
            return True
    except Exception as e:
        raise HTTPException(
            status_code=401, 
            detail="Invalid credentials",
            headers={"WWW-Authenticate": "Bearer"},
        )

# 教員LDAP認証
def authenticate_teacher(username: str, password: str):
    server = Server(LDAP_SERVER, get_info=ALL)
    user_dn = f"{LDAP_USER_FIELD}={username},{LDAP_BASE_DN}"
    try:
        with Connection(server, user_dn, password, auto_bind=True) as conn:
            if not conn.bind():
                raise HTTPException(
                    status_code=401, 
                    detail="Invalid credentials",
                    headers={"WWW-Authenticate": "Bearer"},
                )
            return True
    except Exception as e:
        raise HTTPException(
            status_code=401, 
            detail="Invalid credentials",
            headers={"WWW-Authenticate": "Bearer"},
        )

# ユーザーログインエンドポイント
@app.post("/login")
async def login(user: UserLogin):
    try:
        if authenticate_user(user.username, user.password):
            return {"message": "Login successful"}
    except HTTPException as e:
        raise e
    except Exception as e:
        print(f"Login error: {str(e)}")
        raise HTTPException(status_code=500, detail="Login Failed")
    return {"error": "Invalid credentials"}

# 教員ログインエンドポイント
@app.post("/teacher_login")
async def teacher_login(user: UserLogin):
    try:
        if authenticate_teacher(user.username, user.password):
            return {"message": "Login successful"}
    except HTTPException as e:
        raise e
    except Exception as e:
        print(f"Login error: {str(e)}")
        raise HTTPException(status_code=500, detail="Login Failed")
    return {"error": "Invalid credentials"}

# アクセスのタイムスタンプを更新するエンドポイント
@app.post("/access_student")
async def update_access_time(request: Request):
    try:
        data = await request.json()

        # すべてのヘッダーをログ出力
        print("=== Request Headers ===")
        for header, value in request.headers.items():
            print(f"{header}: {value}")
        print("=======================")

        proxy_info = request.headers.get("PortNumber")# or request.client.host  # プロキシ情報
        user = data.get("user")  # ユーザーID
        port = data.get("port")  # ポート番号
        
        if proxy_info and user:
            # プロキシごとのユーザーアクセス情報を初期化または更新
            if proxy_info not in proxy_user_access_times:
                proxy_user_access_times[proxy_info] = {}
            if user not in proxy_user_access_times[proxy_info]:
                proxy_user_access_times[proxy_info][user] = {}
                proxy_user_access_times[proxy_info][user]["disconnect"] = 0
            proxy_user_access_times[proxy_info][user]["timestamp"] = datetime.utcnow()
            return {"message": f"Access received from user {user} via proxy {proxy_info}"}
        return {"error": "Proxy or User ID not provided"}
    except Exception as e:
        print(f"Access time update error: {str(e)}")
        raise HTTPException(status_code=500, detail="Failed to update access time")

# プロキシごとのユーザーアクセスが途切れたかをチェックするバックグラウンドタスク
async def check_access():
    try:
        while True:
            now = datetime.utcnow()
            for proxy_info, users in list(proxy_user_access_times.items()):
                for user, last_access_time in list(users.items()):
                    # 最終アクセスが7秒以上前の場合、アクセスが途切れたと判断
                    if now - last_access_time["timestamp"] > timedelta(seconds=10):
                        if last_access_time["disconnect"] < 10:
                            last_access_time["disconnect"] += 1
                            print(f"User {user} disconnected via proxy {proxy_info} ({last_access_time['disconnect']}/10)")
                        
            await asyncio.sleep(5)  # 5秒ごとにチェック
    except Exception as e:
        print(f"Access check error: {str(e)}")

# データ確認用エンドポイント
@app.get("/")
def read_root():
    return vm_block_setting

# ファイルが存在するまで待機
def wait_for_file(file_path, timeout=10):
    start_time = time.time()
    while not os.path.isfile(file_path):
        if time.time() - start_time > timeout:
            raise FileNotFoundError(f"{file_path} not found within {timeout} seconds.")
        time.sleep(0.5)

# ランダムなコンテナ名を生成
def generate_container_name(prefix="container"):
    unique_id = uuid.uuid4()
    if prefix:
        container_name = f"{prefix}-{unique_id}"
    else:
        container_name = str(unique_id)
    return container_name

# 試験用コンテナ作成
@app.post("/create_test_container")
async def create_container(container: str= Form(...)):
    try:
        container_data = json.loads(container)
        container_obj = Container(**container_data)    
        
        container_name = generate_container_name()

        #同一のコンテナ名が存在する場合は再度生成
        while check_container_name(container_name):
            container_name = generate_container_name()

        directory_manager = DirectoryManager()
        drresult = directory_manager.create_directory(container_name)
        whitelist_path = os.path.join("/app", container_name, "whitelist.txt")
        script_path = os.path.join(os.path.dirname(__file__), 'container_controller.py')
        result = subprocess.run(['python3', script_path, container_name, container_obj.container_name, "test"], capture_output=True, text=True)
        
        exam_status[container_name] = False
        
        return result
    except json.JSONDecodeError as e:
        print(f"JSON decode error in container creation: {str(e)}")
        raise HTTPException(status_code=400, detail="Invalid JSON data")
    except FileNotFoundError as e:
        print(f"File not found: {str(e)}")
        raise HTTPException(status_code=404, detail="File not found error")
    except Exception as e:
        print(f"Container creation error: {str(e)}")
        raise HTTPException(status_code=500, detail="Container creation failed")

#同一のコンテナ名が存在するか確認
def check_container_name(container_name):
    client = docker.from_env()
    containers = client.containers.list(all=True)
    for container in containers:
        if container_name == container.name:
            return True
    return False

# ポート番号取得
@app.post("/get_ports")
def get_ports(request: Container):
    try:
        script_path = os.path.join(os.path.dirname(__file__), 'get_port.py')
        result = subprocess.run(['python3', script_path, request.container_name], capture_output=True, text=True)
        return result
    except Exception as e:
        print(f"Error getting ports: {str(e)}")
        return {"stdout": "", "stderr": str(e)}

# コンテナ削除
@app.post("/remove_container")
def remove_container(request: Container):
    try:
        if request.container_name == "squid" or request.container_name == "app" or request.container_name == "fastapi":
            return {"stdout": "Cannot remove container", "stderr": "Cannot remove container"}
        directory_manager = DirectoryManager()
        script_path = os.path.join(os.path.dirname(__file__), 'remove_container.py')
        result = subprocess.run(['python3', script_path, request.container_name], capture_output=True, text=True)
        drresult = directory_manager.delete_directory(request.container_name)
        
        # 試験フラグを削除
        if request.container_name in exam_status:
            del exam_status[request.container_name]
        
        return result
    except Exception as e:
        print(f"Error removing container: {str(e)}")
        return {"stdout": "", "stderr": str(e)}

# コンテナ一覧取得
@app.post("/get_containers")
def get_containers(request: LabelRequest):
    try:
        client = docker.from_env()
        containers = client.containers.list(filters={"label": f"container_type={request.label}"})

        container_list = [
            {
                "ID": container.short_id,
                "Status": container.status,
                "Ports": get_container_ports(container.name, '3128'),
                "Type": container.labels['container_type'],
                "Names": container.name,
                "JpName": container.labels['course_name']
            } 
            for container in containers
        ]
        return container_list
    except Exception as e:
        print(f"Error getting containers: {str(e)}")
        return []

# コンテナ状態更新
def reload_container(directry_name):
    try:
        cliant = docker.from_env()
        container = cliant.containers.get(directry_name)
        container.restart()
    except docker.errors.NotFound:
        raise HTTPException(status_code=404, detail="Container not found")
    except Exception as e:
        print(f"Error reloading container: {str(e)}")
        raise HTTPException(status_code=500, detail=f"Error reloading container: {str(e)}")

# ファイルアップロード
@app.post("/post_file")
async def post_file(file: UploadFile = File(...), directry_name: str = Form(...), filetype: str = Form(...)):
    try:
        save_directory = os.path.join(os.path.dirname(__file__), directry_name)
        match filetype:
            case "test":
                file_path = os.path.join(save_directory, "test.md")
            case "killprocess":
                file_path = os.path.join(save_directory, "killprocess.txt")
            case "whitelist":
                file_path = os.path.join(save_directory, "whitelist.txt")
            case _:
                raise HTTPException(status_code=400, detail="Invalid file type")        
        with open(file_path, "wb") as file_object:
            file_object.write(await file.read())
        if filetype == "whitelist":
            reload_container(directry_name)
        return {"filename": file.filename, "save_directory": save_directory}
    except Exception as e:
        print(f"File upload error: {str(e)}")
        raise HTTPException(status_code=500, detail="File upload failed")

# ファイル確認
@app.post("/get_file")
def get_file(request: FileRequest):
    try:
        file_path = os.path.join(os.path.dirname(__file__), request.save_directory, request.filename)
        if os.path.isfile(file_path):
            return True
        else:
            return False
    except Exception as e:
        print(f"Error getting file: {str(e)}")
        raise HTTPException(status_code=500, detail="File retrieval failed")

# 試験時間設定
@app.post("/set_exam_time")
def set_exam_time(time: str = Form(...), container_name: str = Form(...)):
    try:
        if container_name not in exam_times:
            exam_times[container_name] = {}
        exam_times[container_name]["duration"] = int(time)
        return {"message": f"Exam time set to {time} minutes for container {container_name}"}
    except Exception as e:
        print(f"Error setting exam time: {str(e)}")
        return {"error": "Exam time setting failed"}

# ファイル読み込み
@app.post("/read-file/")
async def read_file(file: FileRequest):
    # ディレクトリとファイルのパスを組み立てる
    file_path = Path(file.save_directory) / file.filename
    
    # ファイルの存在チェック
    if not file_path.exists():
        raise HTTPException(status_code=404, detail="File not found")
    
    # ファイル内容を読み出して、行区切りでリスト化
    try:
        with open(file_path, "r", encoding="utf-8") as file.filename:
            content = file.filename.read().strip()
            result_list = content.splitlines()  # 行区切りで分割
            return {"file_contents": result_list}
    except Exception as e:
        raise HTTPException(status_code=500, detail=f"Error reading file: {str(e)}")

# ファイルダウンロード
@app.post("/download_file")
async def download_file(file: FileRequest):
    try:
        # 指定されたディレクトリとファイル名を結合してパスを作成
        file_path = Path(file.save_directory) / file.filename    
        # ファイルの存在をチェック
        if not file_path.exists():
            raise HTTPException(status_code=404, detail="File not found")
        
        # ファイルを返却
        return FileResponse(path=str(file_path), filename=file.filename)
    except Exception as e:
        print(f"Error downloading file: {str(e)}")
        raise HTTPException(status_code=500, detail="Error downloading file")

# 試験開始
@app.post("/exam/start/{container_name}")
async def start_exam(container_name: str):
    try:
        if container_name in exam_status:
            duration = exam_times[container_name]["duration"]
            start_time = datetime.now()
            end_time = start_time + timedelta(minutes=duration)

            exam_times[container_name]["start_time"] = start_time
            exam_times[container_name]["end_time"] = end_time

            exam_status[container_name] = True  # 試験開始

            # バックグラウンドタスクを開始
            tasks[container_name] = asyncio.create_task(check_access())


            return {"message": f"Exam for {container_name} started"}
        return {"error": "Container not found"}
    except Exception as e:
        print(f"Error starting exam: {str(e)}")
        return {"error": "Exam start failed"}

# 試験終了
@app.post("/exam/end/{container_name}")
def end_exam(container_name: str):
    try:
        if container_name in exam_status:
            exam_status[container_name] = False  # 試験終了

            # バックグラウンドタスクを終了
            if container_name in tasks:
                tasks[container_name].cancel()
                del tasks[container_name]

            return {"message": f"Exam for {container_name} ended"}
        return {"error": "Container not found"}
    except Exception as e:
        print(f"Error ending exam: {str(e)}")
        return {"error": "Exam end failed"}

# 試験状態取得
@app.post("/exam/status/{container_name}")
def get_exam_status(container: Container):
    try:
        if container.container_name in exam_status:
            exam_info = exam_times[container.container_name]
            now = datetime.now()
            remaining_time = (exam_info["end_time"] - now).total_seconds() if exam_status[container.container_name] else 0
            return {"status": exam_status[container.container_name], "remaining_time": remaining_time}
        return {"error": "Container not found"}
    except Exception as e:
        print(f"Error getting exam status: {str(e)}")
        return {"error": "Exam status retrieval failed"}

# 試験時間取得
@app.post("/exam/time/{container_name}")
def get_exam_time(container: Container):
    try:
        if container.container_name in exam_times:
            exam_info = exam_times[container.container_name]
            now = datetime.now()
            remaining_time = (exam_info["end_time"] - now).total_seconds() if exam_status[container.container_name] else 0
            return remaining_time
        return {"error": "Container not found"}
    except Exception as e:
        print(f"Error getting exam time: {str(e)}")
        return {"error": "Exam time retrieval failed"}

# ユーザーアクセス情報取得
@app.post("/get_user_access")
def get_user_access(port: str = Form(...)):
    try:
        if port in proxy_user_access_times:
            return proxy_user_access_times[port]
        else:
            return {"No User": f"No user data found for port {port}"}
    except Exception as e:
        print(f"Error getting user access: {str(e)}")
        return {"error": "User access retrieval failed"}

# VMブロック設定
@app.post("/set_vm_block_setting")
def set_vm_block_setting(request: VMSetting):
    try:
        container_name = request.container_name
        vmset = request.vmset
        if container_name not in vm_block_setting:
            vm_block_setting[container_name] = {}
            vm_block_setting[container_name]["vmset"] = vmset
        else:
            vm_block_setting[container_name]["vmset"] = vmset
        return vm_block_setting[container_name]
    except Exception as e:
        print(f"Error setting VM block setting: {str(e)}")
        return {"error": "VM block setting failed"}

# VMブロック設定取得
@app.post("/get_vm_block_setting")
def get_vm_block_setting(request: Container):
    try:
        container_name = request.container_name
        if container_name in vm_block_setting:
            return vm_block_setting[container_name]
        return {"error": "Container not found"}
    except Exception as e:
        print(f"Error getting VM block setting: {str(e)}")
        return {"error": "VM block setting retrieval failed"}

# ログ取得
@app.post("/upload_log")
async def upload_log(log: LogText):
    try:
        logging.debug(f"Received log: {log.log}")

        # 正規表現で括弧内の文字列を取得
        match = count_pattern.search(log.log)

        if match:
            # マッチした場合は括弧内の文字列を取得
            process_name = match.group(1)  
            logging.debug(f"Process name found: {process_name}")
        
            user_name = log.username
            logging.debug(f"User name: {user_name}")
            
            # ここでプロセス名に基づいて処理を行う
            if user_name not in process_count:
                process_count[user_name] = {}
                
            if process_name not in process_count[user_name]:
                process_count[user_name][process_name] = 1
            else:
                process_count[user_name][process_name] += 1
        else:
            logging.warning(f"No match found for log: {log.log}")
            raise HTTPException(status_code=400, detail="No valid process name found in log")
        
    except re.error as e:
        logging.error(f"Regex error: {str(e)}")
        raise HTTPException(status_code=400, detail=f"Regex error: {str(e)}")
    except KeyError as e:
        logging.error(f"KeyError: {str(e)}")
        raise HTTPException(status_code=500, detail=f"Key error: {str(e)}")
    except Exception as e:
        logging.error(f"Error processing log: {str(e)}")
        raise HTTPException(status_code=500, detail=f"File processing error: {str(e)}")