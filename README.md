# Cryptography Algorithms – Windows Forms Demo

This project is an **educational Windows Forms application** that demonstrates
the implementation and usage of several cryptography algorithms using C# and .NET.

⚠️ **DISCLAIMER**
This project is for **learning and academic purposes only**.
Some algorithms shown are outdated or insecure and **must not be used in real-world systems**.

---

## 🔐 Algorithms Demonstrated

### Symmetric Encryption
- AES (CBC mode with PKCS7 padding)
- DES (legacy algorithm – educational use only)
- Simplified DES (S-DES – academic algorithm)

### Asymmetric Encryption
- RSA (with public/private key pairs)

### Key Exchange
- Diffie-Hellman (ECDH)

### Hashing
- MD5 (one-way hash, not encryption)

---

## 🖥 Application Features
- Windows Forms UI
- Separate encrypt/decrypt buttons per algorithm
- Base64 output for encrypted data
- Demonstrates differences between encryption and hashing

---

## 🧠 Learning Objectives
- Understand symmetric vs asymmetric cryptography
- Learn how key exchange works
- Explore legacy vs modern algorithms
- Use .NET cryptography APIs
- Practice secure coding concepts

---

## 🚫 Security Notes
- MD5 and DES are insecure and shown only for demonstration
- S-DES is an academic algorithm
- Hard-coded keys are used for simplicity
- This project is **not production-ready**

---

## 🛠 Technologies Used
- C#
- .NET Framework
- Windows Forms
- System.Security.Cryptography
