# AttentiveLearn 🎓🥽

[![DOI](https://img.shields.io/badge/DOI-10.1145%2F3772318.3790667-blue)](https://doi.org/10.1145/3772318.3790667)
[![Conference](https://img.shields.io/badge/CHI-2026-orange)](https://chi2026.acm.org/)

> **CHI 2026 paper:**  *"AttentiveLearn: Personalized Post-Lecture Support for Gaze-Aware Immersive Learning"*

## Citation

If you use AttentiveLearn in your research, please cite our CHI 2026 paper:

```bibtex
@inproceedings{liu2026attentivelearn,
  author = {Liu, Shi and Feick, Martin and Bierhoff, Linus and Maedche, Alexander},
  title = {AttentiveLearn: Personalized Post-Lecture Support for Gaze-Aware Immersive Learning},
  booktitle = {Proceedings of the 2026 CHI Conference on Human Factors in Computing Systems},
  series = {CHI '26},
  year = {2026},
  publisher = {Association for Computing Machinery},
  address = {New York, NY, USA},
  doi = {10.1145/3772318.3790667},
  url = {https://doi.org/10.1145/3772318.3790667}
}
```

AttentiveLearn is a learning ecosystem designed to provide personalized post-lecture support for immersive learning in Virtual Reality (VR). By inferring learners' attention distribution using eye-tracking during VR lectures, the system automatically generates personalized quizzes on a mobile learning assistant to improve motivation and engagement.

## 📂 Repository Structure

This repository contains two main components:

* **`DataPipeline/`**: A Python-based web server (Flask/Sockets) that receives real-time eye-tracking data from the VR application and computes attention metrics.
* **`UnityProject/`**: The Unity application for the VR virtual classroom where the immersive lectures and eye-tracking take place.

## 🚀 Getting Started

### 1. Data Pipeline (Web Server)
Navigate to the `DataPipeline` directory to start the server. Make sure you have Python installed.

```bash
cd DataPipeline
pip install -r requirements.txt
python server1.py

For more information, please refer to the ReadMe file FlaskSocketChat.md in the folder.
