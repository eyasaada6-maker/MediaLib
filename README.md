# 📚 MediaLib – Système de Gestion de Bibliothèque

## 📖 À propos du projet

**MediaLib** est une application web de gestion de bibliothèque conçue pour simplifier et optimiser les différentes opérations liées à la gestion d'une bibliothèque. Elle offre une plateforme centralisée permettant de gérer les livres, les utilisateurs, les catégories, les auteurs et les activités de la bibliothèque.

L'application repose sur une architecture composée de plusieurs projets utilisant ASP.NET Core Web API et Blazor, garantissant une séparation claire entre le backend, le frontend et les composants partagés.

## 🚀 Technologies utilisées

### Backend

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Authentification JWT
- Gestion des autorisations basée sur les rôles

### Frontend

- Blazor
- C#
- HTML / CSS
- Bootstrap

### Architecture

- **MediaLib.Api** – API REST, logique métier, authentification et gestion des opérations liées à la base de données.
- **MediaLib.Web** – Interface utilisateur et communication avec l'API.
- **MediaLib.Shared** – Modèles et DTOs partagés entre les différents projets.
- **MediaLib.slnx** – Fichier principal de la solution.

## ✨ Fonctionnalités principales

- 🔐 Authentification et gestion des autorisations des utilisateurs.
- 👥 Gestion des utilisateurs et des rôles.
- 📚 Gestion des livres.
- 🏷️ Gestion des catégories.
- ✍️ Gestion des auteurs.
- 🔎 Recherche de livres et consultation du catalogue.
- 🛡️ Contrôle d'accès basé sur les rôles.
- 🔗 Communication entre Blazor et Web API à travers des requêtes HTTP.

## 👤 Rôles des utilisateurs

L'application propose différents niveaux d'accès :

- **Administrateur** – Gère les utilisateurs et les opérations administratives.
- **Bibliothécaire** – Gère les ressources de la bibliothèque et les opérations quotidiennes.
- **Utilisateur** – Consulte le catalogue de la bibliothèque et accède aux fonctionnalités qui lui sont destinées.

## 🔒 Sécurité

- Authentification basée sur JWT.
- Gestion des mots de passe avec ASP.NET Core Identity.
- Autorisation basée sur les rôles.
- Protection des endpoints de l'API.
- Protection des informations sensibles et des configurations confidentielles.

## 🎯 Objectif du projet

L'objectif de MediaLib est de proposer une solution moderne, sécurisée et facile à utiliser pour la gestion des ressources d'une bibliothèque, tout en mettant en pratique les principes d'une architecture bien structurée et les technologies modernes de développement .NET.

## 👩‍💻 Auteure

**Eya Saada**

GitHub : [@eyasaada6-maker](https://github.com/eyasaada6-maker)

---

⭐ Si ce projet vous intéresse, n'hésitez pas à explorer le dépôt GitHub !
