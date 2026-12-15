import json
from urllib.request import urlopen

def get(route):
    with urlopen("http://localhost:5201" + route, timeout=5) as response:
        return json.load(response)

assert get("/health/live")["status"] == "live"
assert get("/api/v1/demo")["results"] == ['Missing target key 1']
print("DataBridge smoke checks passed")
