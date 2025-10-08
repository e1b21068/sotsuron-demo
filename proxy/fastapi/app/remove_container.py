import docker
import sys

def stop_and_remove_container(container_name):
    # Dockerクライアントの作成
    client = docker.from_env()

    try:
        # コンテナを取得して停止
        container = client.containers.get(container_name)
        container.stop()

        # コンテナを削除
        container.remove()

        print(f"Container '{container_name}' stopped and removed successfully.")

    except docker.errors.NotFound:
        print(f"Container with name '{container_name}' not found.")

    except docker.errors.APIError as e:
        print(f"Error occurred: {e}")

if __name__ == "__main__":
    if len(sys.argv) != 2:
        print("Usage: python remove_container.py <container_name>")
        sys.exit(1)

    container_name = sys.argv[1]
    # 停止して削除したいコンテナの名前を指定
    stop_and_remove_container(container_name)
