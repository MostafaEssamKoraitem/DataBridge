import json
from urllib.request import urlopen

def get(route):
    with urlopen("http://localhost:5201" + route, timeout=5) as response:
        return json.load(response)

assert get("/health/live")["status"] == "live"
assert get("/api/v1/demo")["results"] == ['Missing target key 1']
print("DataBridge smoke checks passed")
from urllib.request import Request
from urllib.error import HTTPError

draft = {"provider": "SqlServer", "host": "demo-sql", "port": 1433,
         "database": "Demo", "authentication": "SqlPassword", "secretRef": "local/demo-reader"}

def validate(value, expected):
    request = Request("http://localhost:5201/api/v1/connection-drafts/validate",
                      json.dumps(value).encode(), {"Content-Type": "application/json"})
    try:
        with urlopen(request, timeout=5) as response:
            status, body = response.status, response.read().decode()
    except HTTPError as response:
        status, body = response.code, response.read().decode()
    assert status == expected, (status, expected)
    return body

assert json.loads(validate(draft, 200)) == {"valid": True}
body = validate({**draft, "host": "do-not-echo;Password=x"}, 422)
assert "host" in json.loads(body)["errors"] and "do-not-echo" not in body
validate({**draft, "password": "never-accept"}, 400)
validate({**draft, "port": 0}, 422)
validate({**draft, "host": "a" * 17000}, 413)
print("5 connection draft HTTP checks passed")
