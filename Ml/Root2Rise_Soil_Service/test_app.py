"""Small API contract tests; run with `python -m unittest` in the service environment."""

import asyncio
import unittest
from unittest.mock import Mock

from httpx import ASGITransport, AsyncClient

import app as soil_app


class SoilApiTests(unittest.TestCase):
    def setUp(self):
        soil_app.app.state.pipeline = None

    def post(self, path, **kwargs):
        async def send():
            async with AsyncClient(transport=ASGITransport(app=soil_app.app), base_url="http://test") as client:
                return await client.post(path, **kwargs)
        return asyncio.run(send())

    def get(self, path):
        async def send():
            async with AsyncClient(transport=ASGITransport(app=soil_app.app), base_url="http://test") as client:
                return await client.get(path)
        return asyncio.run(send())

    def test_health_is_unavailable_without_model(self):
        soil_app.app.state.pipeline = None
        response = self.get("/health")
        self.assertEqual(response.status_code, 503)

    def test_prediction_returns_one_model_label(self):
        estimator = Mock()
        estimator.predict.return_value = ["rice"]
        soil_app.app.state.pipeline = estimator
        response = self.post("/predict", json={"N": 90, "P": 42, "K": 43, "temperature": 26.5, "humidity": 80, "ph": 6.5, "rainfall": 110})
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json(), {"predicted_crop": "rice"})
        estimator.predict.assert_called_once()

    def test_rejects_out_of_range_and_extra_fields(self):
        payload = {"N": 201, "P": 42, "K": 43, "temperature": 26.5, "humidity": 80, "ph": 6.5, "rainfall": 110}
        self.assertEqual(self.post("/predict", json=payload).status_code, 422)
        payload["surprise"] = 1
        self.assertEqual(self.post("/predict", json=payload).status_code, 422)


if __name__ == "__main__":
    unittest.main()
