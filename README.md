# 基于物理的动画作业
使用Unity实现，分为两个独立场景：

1. RopeScene 绳索模拟
脚本：RopeSimulation.cs
按键：
↑ ↓ ← →：移动悬挂点X/Z
Home / End：移动悬挂点Y

2. ParticleScene 粒子系统
脚本：ParticleMove.cs
按键：
↑ ↓ ← →：改变粒子发射方向（仅新生成粒子生效）
空格：切换红/绿/蓝颜色
1：放大粒子
2：缩小粒子
3：提高发射速度
4：降低发射速度
