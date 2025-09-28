🏢 Holiday Site Management System

📌 Overview

A Windows Forms application developed in C# for managing a holiday site (residential complex).
It handles apartments, fitness centers, pools, residents, payments, and usage logs using plain text files.

🎯 Features

Entities & Classes

Mekan → base class (Daire, Fitness, Havuz)

Oturan → base class (AileReisi, Misafir)

File-based Storage

Mekan.txt: apartments, fitness, pools

Data.txt: residents

Odeme.txt: payments

HavuzKul.txt: pool usage logs

Fitness.txt: fitness usage logs

CRUD Operations

Add, edit, delete, list, and generate reports for all entities

Payment & Debt Control

Residents with unpaid debt cannot use pool or fitness

Usage is logged as ALLOWED or DENIED with notes


📊 UML

Class diagram provided in /Docs/UML.png

🔮 Future Work

Replace text files with database (SQL Server/SQLite)

Add role-based access (Admin / User)

Generate graphical reports (charts for payments & usage)

📜 License

This project is licensed under the MIT License.
