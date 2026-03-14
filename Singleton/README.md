# Documentation des Singletons

Ce projet présente plusieurs cas d'usage réels du pattern **Singleton**. Chaque classe représente une ressource unique dont l'existence multiple pourrait causer des conflits ou des erreurs logiques.

---

### 1. AC (Access Controller)
Le singleton **AC** est une classe dédiée à la gestion centralisée des **Fit AP** dans un réseau d'entreprise. Le choix du pattern singleton est nécessaire car tous les Fit AP sont gérés seulement par un unique AC pour faciliter la configuration des bornes. Avoir plusieurs instances de l'AC reviendrait à devoir configurer les AP une par une, perdant ainsi l'avantage du contrôle centralisé.

### 2. PacketManager
Le singleton **PacketManager** est une classe permettant de gérer de manière centralisée tous les paquets installés dans un système d'exploitation. Ce pattern est indispensable pour gérer facilement les centaines de paquets de l'OS (installation, désinstallation). Il garantit qu'il n'y a aucun doublon et évite que deux processus ne modifient la base de données des paquets en même temps.

### 3. SteeringWheel (Volant de Voiture)
Le singleton **SteeringWheel** est une classe nécessaire, notamment dans les voitures électriques, pour éviter d'avoir deux instances de volant pouvant provoquer des accidents. Une seule instance du volant est obligatoire pour diriger la voiture de manière cohérente : le signal envoyé à la direction doit provenir d'une source unique.

### 4. Census (Recensement / Inventaire)
Le singleton **Census** est utile pour n'avoir qu'une seule instance de "cahier d'inventaire". Cela permet de centraliser le recensement de toutes les ressources du système et d'éviter de perdre des comptes ou de créer des incohérences en utilisant plusieurs objets d'inventaire séparés.

### 5. Computer BIOS
Le singleton **BIOS** est une classe qui gère l'initialisation du matériel (test POST) et le contrôle des paramètres critiques comme le voltage du CPU. Le BIOS doit être un singleton car il ne peut y avoir plusieurs instances agissant sur la puce physique en même temps. Cela pourrait endommager les périphériques s'ils recevaient des signaux différents simultanément, et cela garantit une configuration unique du matériel.
