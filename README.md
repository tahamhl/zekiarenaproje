# 🎮 Zeki Arena - Multi-Agent AI Simulation

<div align="center">

![Unity](https://img.shields.io/badge/Unity-2021.3%20LTS-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-9.0-purple?logo=csharp)
![License](https://img.shields.io/badge/License-MIT-green)
![AI](https://img.shields.io/badge/AI-Q--Learning%20%2B%20GA-blue)

**Q-Learning ve Genetik Algoritma Tabanlı Çok Etmenli Yapay Zeka Simülasyonu**

[Türkçe](#türkçe) | [English](#english)

</div>

---

## Türkçe

### 📖 Proje Hakkında

**Zeki Arena**, Unity oyun motoru kullanılarak geliştirilen çok etmenli yapay zeka simülasyon platformudur. Sistem, modern AI tekniklerini oyun ortamında pratik olarak uygular:

- 🧠 **Q-Learning** - Pekiştirmeli öğrenme ile aksiyon seçimi
- 🧬 **Genetik Algoritma** - Evrimsel optimizasyon ile parametre iyileştirme  
- 🗺️ **A* Pathfinding** - Optimal yol bulma
- 👁️ **360° Raycast** - Çevresel algılama sistemi

### 🎯 Özellikler

| Özellik | Açıklama |
|---------|----------|
| 10 Otonom Etmen | Bağımsız karar veren AI ajanları |
| Hibrit Öğrenme | Q-Learning + Genetik Algoritma |
| Gerçek Zamanlı | 60 FPS performans |
| Episode Bazlı | Otomatik eğitim döngüleri |
| Görsel UI | Canlı istatistik takibi |

### 📊 Sonuçlar (50 Nesil)

```
Kaynak Toplama  : 1.2 → 9.2/episode  (+667%)
Duvar Çarpışması: 23  → 0/episode    (-100%)
Fitness Değeri  : 67  → 456          (+578%)
```

### 🚀 Kurulum

```bash
# 1. Repo'yu klonla
git clone https://github.com/tahamhl/zekiarenaproje.git

# 2. Unity Hub ile aç (Unity 2021.3 LTS)

# 3. Assets/Scenes/SampleScene.unity sahnesini aç

# 4. Play butonuna bas ▶
```

### 🎮 Kontroller

| Tuş | İşlev |
|-----|-------|
| W, A, S, D | Kamera hareketi |
| Sağ Fare + Sürükle | Kamera döndürme |
| Mouse Wheel | Zoom |
| Shift | Hızlı hareket |

### 📁 Proje Yapısı

```
Assets/
├── Scripts/
│   ├── AI/
│   │   ├── QLearning.cs         # Q-Learning implementasyonu
│   │   ├── GeneticAlgorithm.cs  # GA ve gen yapısı
│   │   ├── Pathfinding.cs       # A* algoritması
│   │   ├── Grid.cs              # Grid sistemi
│   │   └── Node.cs              # Grid node
│   ├── Agents/
│   │   ├── AgentController.cs   # Ana etmen kontrolcüsü
│   │   └── AgentPerception.cs   # Sensör sistemi
│   ├── Managers/
│   │   └── GameManager.cs       # Oyun yöneticisi
│   ├── UI/
│   │   └── UIManager.cs         # UI yöneticisi
│   └── Utils/
│       └── CameraController.cs  # Kamera kontrolü
├── Prefabs/
├── Scenes/
└── Materials/
```

### 📚 Dokümantasyon

- [Proje Raporu](Zeki_Arena_Proje_Raporu.md) - Detaylı teknik rapor
- [Akademik Makale](Zeki_Arena_Makale.md) - IEEE formatında makale

### 👨‍💻 Geliştirici

**Mehmet Taha MEHEL**  
Bursa Teknik Üniversitesi - Bilgisayar Mühendisliği  
📧 tahamehel1@gmail.com

**Ders:** Bilgisayar Oyunlarında Yapay Zeka  
**Danışman:** İzzet Fatih ŞENTÜRK

---

## English

### 📖 About

**Zeki Arena** (Intelligent Arena) is a multi-agent AI simulation platform developed using Unity game engine. The system implements modern AI techniques in a game environment:

- 🧠 **Q-Learning** - Reinforcement learning for action selection
- 🧬 **Genetic Algorithm** - Evolutionary optimization
- 🗺️ **A* Pathfinding** - Optimal path finding
- 👁️ **360° Raycast** - Environmental perception system

### 🎯 Features

- 10 autonomous agents with independent decision-making
- Hybrid learning: Q-Learning + Genetic Algorithm
- Real-time performance at 60 FPS
- Episode-based training cycles
- Live statistics UI

### 📊 Results (50 Generations)

- Resource Collection: +667% improvement
- Wall Collisions: -100% (eliminated)
- Fitness Score: +578% improvement

### 🚀 Installation

```bash
git clone https://github.com/tahamhl/zekiarenaproje.git
```

Open with Unity 2021.3 LTS and run `SampleScene.unity`

---

<div align="center">

**⭐ Star this repo if you find it useful!**

Made with ❤️ by Mehmet Taha MEHEL

</div>
