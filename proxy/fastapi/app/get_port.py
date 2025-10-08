import docker
import re
import sys

def extract_ports(container):
    exposed_ports = container.attrs['NetworkSettings']['Ports']
    matched_ports = []
    
    # 正規表現で4桁または5桁のポート番号を抽出
    pattern = re.compile(r'(\d{4,5})/tcp')
    
    for port in exposed_ports.keys():
        match = pattern.match(port)
        if match:
            matched_ports.append(match.group(1))
    
    return matched_ports

def get_container_ports(container_name, excluded_ports):
    client = docker.from_env()
    try:
        container = client.containers.get(container_name)
        matched_ports = extract_ports(container)
        # 除外するポート番号をフィルタリング
        filtered_ports = [port for port in matched_ports if port not in excluded_ports]
        return filtered_ports
    except docker.errors.NotFound:
        print(f"Container '{container_name}' not found.")
        return []

if __name__ == "__main__":
    if len(sys.argv) != 2:
        print("Usage: python script.py <container_name>")
        sys.exit(1)

    container_name = sys.argv[1]
    excluded_ports = '3128'

    ports = get_container_ports(container_name, excluded_ports)
    
    if ports:
        print(f"Container '{container_name}' has the following 4 or 5 digit ports (excluding {excluded_ports}):")
        for port in ports:
            print(port)
    else:
        print(f"No 4 or 5 digit ports found for container '{container_name}' after excluding {excluded_ports}.")
