# HomeCSS System Documentation

## Table of Contents
1. [Introduction](#introduction)
2. [Installation](#installation)
3. [Usage](#usage)
    - [Home Care Services Information](#home-care-services-information)
    - [Home Care Services' Providers Information](#home-care-services-providers-information)
    - [Automated Home Care Services Transactions](#automated-home-care-services-transactions)
4. [Configuration](#configuration)
5. [Changelog](#changelog)

---

## Introduction

`HomeCSS System` is a web app built from `ASP .NET Core 8 Blazor Server` Framework. It is for adapting the home care services' industry into the modern world of technology.

The purpose of this web system development is to develop a web-based system that allows the internet to intermediate between people who need someone to take care of their home on their special events or other events and those people who have some home care skills they want to use to earn a living, to ease the way for both of these people to find each other. In this modern era, everything is equipped with technology and the internet. You can even buy food online, shop online, and almost do everything online. Making something online as valuable as home care services is a must for us. This is how our life in this generation functions. It became part of our daily life to live with these modern things. Almost all people now have different devices and social media accounts that they can interact with in their daily lives, including kids and adults.

### Features:
- Home Care Services Information
- Home Care Services' Providers Information
- Automated Home Care Services Transactions
- Soft Design User-interface
- Dark Mode
- Security
- Administration
- Mobile-friendly

---

## Installation

### Requirements:
- Operating System: Windows, macOS, or Linux

### Steps:

1. **Change the connection string in the key of ConnectionStrings:MainDB in appsettings.json file to your SQL Server's connection string:**

    ```json
    "ConnectionStrings": {
        "MainDB": "Server=SQLServer;Database=DB;Trusted_Connection=True;TrustServerCertificate=true"
    }
    ```

2. **Run the application:**

    - Click the executable file or available shortcut file to the executable file.
    - Copy the URL showed by the console, either HTTP or HTTPS, when executable file runs.
    - Paste the copied URL in the browser's search engine.

The Home Care Services Application should now be running!

---

## Usage

### Home Care Services Information

To check the available home care services provided by the system's owner company.

### Home Care Services' Providers Information

To check the available home care service providers provided by the system's owner company under the type of home care service you need.

### Automated Home Care Services Transactions

Hiring the home care service provider you need is all automated.

---

## Configuration

You can configure the app by editing the `appsettings.json` and `appsettings.<Environment>.json` file.

---

## Changelog

### v1.1.1 (2025-09-29)
- Initial release of HomeCSS System with home care services information, home care services' providers information and automated home care services transactions functionality.