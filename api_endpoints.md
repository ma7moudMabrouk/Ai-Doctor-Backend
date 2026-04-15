# MediAI API Documentation for Frontend

This document provides a list of all available API endpoints for the MediAI backend.

**Base URL**: `https://localhost:7070/api/` (or `http://localhost:5120/api/`)

---

## 1. Authentication (`/api/auth`)

| Endpoint | Method | Description | Auth Required |
|----------|--------|-------------|---------------|
| `register` | `POST` | Register a new user (Doctor or Patient) | No |
| `login` | `POST` | Login and receive a JWT token | No |

---

## 2. Doctors (`/api/doctors`)

| Endpoint | Method | Description | Auth Required |
|----------|--------|-------------|---------------|
| `/` | `GET` | Get all doctors (with optional `specialty` and `search` query params) | No |
| `{id}` | `GET` | Get detailed information about a specific doctor | No |
| `{id}/availability` | `GET` | Get available slots for a specific doctor | No |

---

## 3. Appointments (`/api/appointments`)

| Endpoint | Method | Description | Auth Required |
|----------|--------|-------------|---------------|
| `/` | `POST` | Book a new appointment | Yes (Patient Only) |
| `my` | `GET` | Get appointments for the logged-in user (Patient or Doctor) | Yes |
| `{id}/cancel` | `PUT` | Cancel an existing appointment | Yes |

---

## 4. Patient Dashboard & Diagnosis (`/api/patient` & `/api/diagnosis`)

| Endpoint | Method | Description | Auth Required |
|----------|--------|-------------|---------------|
| `patient/dashboard` | `GET` | Get statistics for the patient dashboard | Yes (Patient Only) |
| `diagnosis/analyze` | `POST` | Upload and analyze a medical scan (Multipart/Form-Data) | Yes (Patient Only) |
| `diagnosis/my` | `GET` | Get all medical scans for the logged-in patient | Yes (Patient Only) |
| `diagnosis/{id}` | `GET` | Get details/result of a specific scan | Yes (Patient Only) |

---

## 5. Chat (`/api/chat`)

| Endpoint | Method | Description | Auth Required |
|----------|--------|-------------|---------------|
| `contacts` | `GET` | Get list of users the logged-in user has chatted with | Yes |
| `history/{contactId}` | `GET` | Get message history with a specific user | Yes |
| `send` | `POST` | Send a new message | Yes |

---

> [!TIP]
> **Authentication Header**: For all endpoints labeled "Auth Required", you must include the JWT token in the header:
> `Authorization: Bearer <your_token>`

> [!IMPORTANT]
> For the `diagnosis/analyze` endpoint, use `multipart/form-data` to send the `file`, `scanType`, and other required fields.
