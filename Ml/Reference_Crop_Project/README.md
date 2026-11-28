# Smart Crop Recommendation System

Front end for an agricultural decision-support app. It collects seven soil and weather measurements, checks them, and sends them to a Python Flask machine-learning service. The browser does not invent a crop when that service is unavailable.

## Run the backend and front end together

Use two terminals. The form sends `POST http://localhost:5050/predict` and shows whatever crop the Random Forest returns.

### Terminal 1 — Flask

```bash
cd backend
pip install -r requirements.txt
python train_model.py
python app.py
```

`train_model.py` is only required when `backend/crop_model.pkl` is missing or you want to train again. The API then listens at [http://localhost:5050](http://localhost:5050).

### Terminal 2 — React

```bash
npm install
npm run dev
```

Open [http://localhost:5180](http://localhost:5180), go to Crop Recommendation, and submit the seven measurements.

Other front-end scripts:

```bash
npm run build
npm run preview
```

## API contract

| Method | Path | Purpose |
| --- | --- | --- |
| GET | `/health` and `/api/health` | Returns `{ "status": "ok" }` when the model is loaded |
| POST | `/predict` and `/api/predict` | Accepts the seven measurements and returns the model’s crop |

Example request body (not a recommendation):

```json
{
  "N": 90,
  "P": 42,
  "K": 43,
  "temperature": 26.5,
  "humidity": 80,
  "ph": 6.5,
  "rainfall": 110
}
```

Example response:

```json
{
  "predicted_crop": "rice"
}
```

## Accepted input ranges

| Feature | Unit | Range |
| --- | --- | --- |
| Nitrogen (N) | kg/ha | 0–200 |
| Phosphorus (P) | kg/ha | 0–200 |
| Potassium (K) | kg/ha | 0–250 |
| Temperature | °C | 0–55 |
| Humidity | % | 0–100 |
| pH Value | pH | 0–14 |
| Rainfall | mm | 0–400 |
