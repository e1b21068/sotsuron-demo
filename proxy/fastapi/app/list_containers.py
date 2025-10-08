import docker
import sys

def list_all_containers():
    client = docker.from_env()
    containers = client.containers.list()
    
    for container in containers:
        print(f"ID: {container.short_id}")
        print(f"Image: {container.image.tags[0] if container.image.tags else 'unknown'}")
        print(f"Command: {container.attrs['Config']['Cmd']}")
        print(f"Created: {container.attrs['Created']}")
        print(f"Status: {container.status}")
        print(f"Ports: {container.attrs['NetworkSettings']['Ports']}")
        print(f"labels: {container.labels}")
        print(f"Names: {container.name}")
        print("-" * 60)

def list_lecture_containers():
    client = docker.from_env()
    containers = client.containers.list(filters={"label": "container_type=lecture"})

    for container in containers:
        print(f"ID: {container.short_id}")
        print(f"Image: {container.image.tags[0] if container.image.tags else 'unknown'}")
        print(f"Created: {container.attrs['Created']}")
        print(f"Status: {container.status}")
        print(f"Ports: {container.attrs['NetworkSettings']['Ports']}")
        print(f"labels: {container.labels['container_type']}")
        print(f"Names: {container.name}")
        print("-" * 60)

def list_test_containers():
    client = docker.from_env()
    containers = client.containers.list(filters={"label": "container_type=test"})

    for container in containers:
        print(f"ID: {container.short_id}")
        print(f"Image: {container.image.tags[0] if container.image.tags else 'unknown'}")
        print(f"Created: {container.attrs['Created']}")
        print(f"Status: {container.status}")
        print(f"Ports: {container.attrs['NetworkSettings']['Ports']}")
        print(f"labels: {container.labels['container_type']}")
        print(f"Names: {container.name}")
        print("-" * 60)

if __name__ == "__main__":
    if len(sys.argv) != 2:
        print("Usage: python list_containers.py <container_type>")
        sys.exit(1)    
    
    container_type = sys.argv[1]
    if container_type == "all":
        list_all_containers()
    elif container_type == "lecture":
        list_lecture_containers()
    elif container_type == "test":
        list_test_containers()
    else:
        print("Usage: python list_containers.py <container_type>")
        sys.exit(1)

