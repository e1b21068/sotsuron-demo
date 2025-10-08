from fastapi import HTTPException
import os
import shutil

class DirectoryManager:
    def __init__(self):
        pass

    def create_directory(self, path: str):
        try:
            base_path = "/app"  # FastAPIコンテナのワーキングディレクトリを基準にする
            full_path = os.path.join(base_path, path)
            os.makedirs(full_path, exist_ok=True)
            return {"message": f"Directory '{path}' created successfully at '{full_path}'."}
        except Exception as e:
            raise HTTPException(status_code=500, detail=str(e))
    
    def delete_directory(self, path: str):
        try:
            base_path = "/app"  # FastAPIコンテナのワーキングディレクトリを基準にする
            full_path = os.path.join(base_path, path)
            shutil.rmtree(full_path)
            return {"message": f"Directory '{path}' deleted successfully at '{full_path}'."}
        except FileNotFoundError:
            raise HTTPException(status_code=404, detail=f"Directory '{path}' not found.")
        except Exception as e:
            raise HTTPException(status_code=500, detail=str(e))

    def get_directory(self, path: str):
        try:
            base_path = "/app"  # FastAPIコンテナのワーキングディレクトリを基準にする
            full_path = os.path.join(base_path, path)
            return full_path
        except FileNotFoundError:
            raise HTTPException(status_code=404, detail=f"Directory '{path}' not found.")
        except Exception as e:
            raise HTTPException(status_code=500, detail=str(e))

    def list_files_excluding(self, path: str, exclude: str = ["whitelist.txt", "squid.conf"]):
        try:
            base_path = "/app"  # FastAPIコンテナのワーキングディレクトリを基準にする
            full_path = os.path.join(base_path, path)
            files = os.listdir(full_path)
            filterd_files = [f for f in files if f not in exclude]
            return filterd_files
        except FileNotFoundError:
            raise HTTPException(status_code=404, detail=f"Directory '{path}' not found.")
        except Exception as e:
            raise HTTPException(status_code=500, detail=str(e))