# Nonlinear-Risk 2D Route Optimization

**CSE543T: Algorithms for Nonlinear Optimization - Final Project**

Authors: Yipeng Li, Changjin Zhang

---

## Purpose

Compare nonlinear (exponential) vs linear risk models for route optimization in a 2D space exploration game. The nonlinear model uses `exp(β·hazard)` to penalize high-risk paths more heavily.

---

## Dependencies

### Python
```bash
pip install pyomo matplotlib numpy
```

### Solver
- CBC (COIN-OR Branch and Cut)
```bash
# Ubuntu/Debian
sudo apt-get install coinor-cbc

# macOS
brew install cbc
```

### Unity
- Unity 2021.3 or later

---

## Files

| File | Description |
|------|-------------|
| `optimize_route.py` | Main optimization solver (Pyomo + CBC) |
| `plot_results.py` | Generate experiment result figures |
| `GraphExporter.cs` | Unity script to export scene data to graph.json |
| `RouteVisualizer.cs` | Unity script to visualize optimal path |

---

## Usage

1. **Export scene data** (Unity): Run GraphExporter → generates `graph.json`
2. **Run optimization** (Python): `python optimize_route.py` → generates `route.json`
3. **Plot results** (Python): `python plot_results.py` → generates figures

---

## Parameters

- `α ∈ [0,1]`: trade-off (α=0: risk only, α=1: time only)
- `β = 10`: risk sensitivity
- `fuel_max = 200`: maximum fuel capacity
