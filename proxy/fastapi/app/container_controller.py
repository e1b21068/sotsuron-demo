import docker
import random
import socket
import sys
import os

def get_free_port(port_range, excluded_ports):
    """指定された範囲内で未使用かつ主要なポートを除外したポートを取得"""
    while True:
        port = random.choice(port_range)
        if port not in excluded_ports and is_port_free(port):
            return port

def is_port_free(port):
    """指定されたポートが使用されていないかを確認"""
    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as sock:
        return sock.connect_ex(('localhost', port)) != 0

def build_image(docker_client, dockerfile_path, image_name):
    """Dockerfileをビルドしてイメージを作成"""
    print(f"ビルド中: {dockerfile_path} から {image_name}")
    docker_client.images.build(path=dockerfile_path, tag=image_name)

def update_squid_port(squid_conf_path, port):
    """squid.conf の http_port を指定されたポートに変更"""
    with open(squid_conf_path, 'r') as file:
        content = file.readlines()
    
    with open(squid_conf_path, 'w') as file:
        for line in content:
            if line.strip().startswith('http_port'):
                file.write(f'http_port {port}\n')
            else:
                file.write(line)

def update_squid_conf(squid_conf_path, name):
    """squid.conf の ヘッダ を指定された名前に変更"""
    with open(squid_conf_path, 'r') as file:
        content = file.readlines()
    
    with open(squid_conf_path, 'w') as file:
        for line in content:
            if line.strip().startswith('request_header_add'):
                file.write(f'request_header_add X-Custom-Proxy-ID "{name}" all\n')
            elif line.strip().startswith('access_log'):
                file.write(f'access_log /var/log/squid/squid_{name}_access.log squid_log \n')
            else:
                file.write(line)

#def update_nginx_conf(nginx_conf_path, port):
#    """nginx.conf の listen を指定されたポートに変更"""
#    with open(nginx_conf_path, 'r') as file:
#        content = file.readlines()
#    
#    with open(nginx_conf_path, 'w') as file:
#        for line in content:
#            if line.strip().startswith('listen'):
#                file.write(f'listen {port};\n')
#            else:
#                file.write(line)

class ContainerController: 
    
    def __init__(self):
        self.client = docker.from_env()

    def create_squid_container(self, dockerfile_path, container_name, course_name, container_type, host_squid_conf='./squid/squid.conf'):
        
        encluded_ports = [80, 443]
        port_range = range(15000, 20000)
        port = get_free_port(port_range, encluded_ports)

        # squid.conf の http_port を指定されたポートに変更
        update_squid_port(host_squid_conf, port)

        # squid.conf の ヘッダ を指定された名前に変更
        update_squid_conf(host_squid_conf, container_name)

        # Dockerfileからイメージをビルド
        image_name = f"{container_name}_image"
        build_image(self.client, dockerfile_path, image_name)
        whitelist_path = os.path.join("/root/sotsuron_tsuda_nagaosa/proxy/fastapi/app", container_name)
        host_log_path = os.path.join("/root/sotsuron_tsuda_nagaosa/proxy/fastapi/app", "squid_log")
        
        try:
            container = self.client.containers.run(
                image_name, 
                detach=True, 
                tty=True, 
                ports={port : port}, 
                name=container_name, 
                labels={'container_type': container_type, 'course_name': course_name}, 
                volumes={
                    whitelist_path: {'bind': '/etc/whitelist', 'mode': 'rw'},
                    host_log_path: {'bind': '/var/log/squid', 'mode': 'rw'}
                }
            )
            print(whitelist_path)
            print(f"Container ID: {container.id}")
            print(f"コンテナ名: {container_name}")
            print(f"ホストポート: {port}")
            print(f"コンテナ {container_name} を作成しました。")
            return port
        except docker.errors.ImageNotFound as e:
            print(f"Image not found: {e}")
        except docker.errors.APIError as e:
            print(f"API error: {e}")
        except docker.errors.ContainerError as e:
            print(f"Container error: {e}")
        
    #def create_nginx_container(self, dockerfile_path, container_name, port, host_nginx_conf='./nginx/nginx.conf'):
    #    
    #    # squid.conf の http_port を指定されたポートに変更
    #    update_nginx_conf(host_nginx_conf, port)
    #
    #    # Dockerfileからイメージをビルド
    #    image_name = f"{container_name}_image"
    #    build_image(self.client, dockerfile_path, image_name)
    #    
    #    try:
    #        container = self.client.containers.run(image_name, detach=True, tty=True, ports={port : port}, name=container_name)
    #        print(f"Container ID: {container.id}")
    #        print(f"コンテナ名: {container_name}")
    #        print(f"ホストポート: {port}")
    #        print(f"コンテナ {container_name} を作成しました。")
    #    except docker.errors.ImageNotFound as e:
    #        print(f"Image not found: {e}")
    #    except docker.errors.APIError as e:
    #        print(f"API error: {e}")

    def stop_container(self, container_id):
        try:
            container = self.client.containers.get(container_id)
            container.stop()
            container.remove()
            print(f"Container {container_id} stopped and removed.")
        except docker.errors.NotFound as e:
            print(f"Container not found: {e}")
        except docker.errors.APIError as e:
            print(f"API error: {e}")

    def create_archive(file_path):
        """指定されたファイルをtarアーカイブとして作成"""
        import tarfile
        import io

        file_dir, file_name = os.path.split(file_path)
        tar_stream = io.BytesIO()
        
        with tarfile.open(fileobj=tar_stream, mode='w') as tar:
            tar.add(file_path, arcname=file_name)
        
        tar_stream.seek(0)
        return tar_stream

# 使用例
if __name__ == "__main__":
    if len(sys.argv) != 4:
        print("Usage: python container_controller.py <container_name> <course_name> <container_type>")
        sys.exit(1)
    
    # コンテナの作成
    dockerfile_path = './squid'
    container_name = sys.argv[1]
    course_name = sys.argv[2]
    label = sys.argv[3]
    host_squid_conf = './squid/squid.conf'
    controller = ContainerController()
    port = controller.create_squid_container(dockerfile_path,  container_name, course_name, label, host_squid_conf)
    
    #dockerfile_path = './nginx'
    #container_name = sys.argv[1] + "_md"
    #host_nginx_conf = './nginx/nginx.conf'
    #controller.create_nginx_container(dockerfile_path,  container_name, port, host_nginx_conf)
    

