# TCP Client-Server Assignment (AES Encrypted Communication)

## 📌 Overview
This project implements a secure TCP Client-Server system using C# (.NET Framework Console Applications). It supports encrypted communication, multi-client handling, and structured request processing using dictionary-based logic.

---

## ⚙️ Key Features

### 🔹 TCP Client-Server Communication
- Built using `TcpClient` and `TcpListener`
- Server listens on a configured port
- Client sends requests in format: `SetA-One`

---

### 🔹 AES Encryption / Decryption
- End-to-end secure communication
- Client encrypts request before sending
- Server decrypts request before processing
- Server encrypts response before sending back
- Client decrypts response before displaying

---

### 🔹 Multi-Client Support
- Server handles multiple clients concurrently
- Each client is processed in a separate async task
- Non-blocking server architecture

---

### 🔹 Business Logic (Dictionary-Based Processing)
- Nested dictionary structure for data lookup:
  - Example: `SetA → One, Two`
- Returns numeric value mapped to key
- Generates timestamp output based on value

---

### 🔹 Validation & Error Handling
- Handles empty input requests
- Validates request format (`SetA-One`)
- Invalid Set → returns `EMPTY`
- Invalid Key → returns `EMPTY`
- Null/whitespace safety checks
- Graceful exception handling in both client and server

---

### 🔹 Case Insensitive Matching
- Set names are case-insensitive (`seta`, `SETA`, `SetA`)
- Keys are also case-insensitive (`one`, `ONE`, `One`)

---

### 🔹 Response Generation
- Returns system timestamps
- 1-second interval between each timestamp
- Count depends on mapped dictionary value

---

### 🔹 Logging
- Logs encrypted request and response
- Logs decrypted request processing
- Connection and error logs on server side

---

## 🧪 Sample Input/Output

### ✅ Valid Request

Input: SetA-Two
Output:
22-05-2026 17:10:01
22-05-2026 17:10:02


---

### ❌ Invalid Request

Input: SetX-One
Output: EMPTY


---

## 🏗️ Architecture


Client Layer → TCP Client App
Server Layer → TCP Server App
Business Layer → Data Processing Logic
Utility Layer → AES Encryption/Decryption
Config Layer → App Settings (Port, Key, IV)


---

## 🔐 Security Design
- AES symmetric encryption used
- Shared key & IV between client and server
- Base64 encoding for safe TCP transmission

---

## 💡 Technologies Used
- C# (.NET Framework Console Apps)
- TCP Sockets
- AES Encryption (System.Security.Cryptography)
- Multithreading / Async Tasks

---

## 👨‍💻 Author
Om Deorukhkar
