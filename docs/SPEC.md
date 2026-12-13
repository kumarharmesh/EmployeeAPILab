# Feature Spec: Employee CRUD API

## Overview
Build a RESTful API to manage Employee records (`Code`, `Name`, `Salary`, `Age`).

## Endpoints
- `GET /api/employees` - Returns list of all employees (200 OK).
- `GET /api/employees/{code}` - Returns single employee by Code (200 OK) or 404 Not Found.
- `POST /api/employees` - Creates an employee (201 Created with Location header). Returns 400 for  validation errors, 409 Conflict if `Code` already exists.

