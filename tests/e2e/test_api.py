"""End-to-end tests of a running Employee API (address in API_URL)."""

import os
import random
import time

import httpx
import pytest

API_URL = os.environ.get("API_URL", "http://localhost:5039")


@pytest.fixture(scope="session")
def client():
    with httpx.Client(base_url=f"{API_URL}/api/v1/users") as client:
        wait_until_ready(client)
        yield client


def wait_until_ready(client, seconds=60):
    """The API can still be starting when the tests begin."""
    deadline = time.monotonic() + seconds
    while True:
        try:
            client.get("").raise_for_status()
            return
        except httpx.HTTPError:
            if time.monotonic() > deadline:
                raise
            time.sleep(1)


def employee(name, office="Udenhout"):
    return {
        "firstName": name,
        "officeLocation": office,
        "email": "test@example.com",
        "employeeNumber": "TEST-E2E",
        "samAccountName": "test.e2e",
    }


@pytest.fixture
def user_id(client):
    """Create an employee and remove it after the test."""
    new_id = random.randint(10_000, 999_999)
    response = client.post("", params={"id": new_id}, json=employee("Eve Example"))
    assert response.status_code == 200, response.text
    yield new_id
    client.delete(f"/{new_id}")


def test_health(client):
    response = client.get("")

    assert response.status_code == 200
    assert isinstance(response.json(), list)


def test_create_and_read(client, user_id):
    response = client.get(f"/{user_id}")

    assert response.status_code == 200
    assert response.json()["firstName"] == "Eve Example"
    assert user_id in [user["id"] for user in client.get("").json()]


def test_edit(client, user_id):
    response = client.put(f"/{user_id}", json=employee("Eve Edited", "Sittard"))

    assert response.status_code == 200, response.text
    saved = client.get(f"/{user_id}").json()
    assert (saved["firstName"], saved["officeLocation"]) == ("Eve Edited", "Sittard")


def test_check_in_and_out(client, user_id):
    assert client.post(f"/{user_id}/check-in").status_code == 200
    assert client.get(f"/{user_id}").json()["checkedIn"] is True

    assert client.post(f"/{user_id}/check-out").status_code == 200
    assert client.get(f"/{user_id}").json()["checkedIn"] is False


def test_delete(client, user_id):
    assert client.delete(f"/{user_id}").status_code == 200

    assert client.get(f"/{user_id}").status_code == 404


def test_missing_record(client):
    assert client.get("/999999999").status_code == 404
    assert client.delete("/999999999").status_code == 404


def test_invalid_data_is_rejected(client):
    response = client.post("", params={"id": 1_000_000}, json={"firstName": ""})

    assert response.status_code == 400
