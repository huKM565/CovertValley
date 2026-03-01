#!/bin/bash

# Скрипт для очистки системы и кэшей разработки
# Использование: ./clean_system.sh

echo "--- Начинаю очистку системы ---"

# 1. Очистка кэшей пакетных менеджеров (требует sudo)
echo "[1/4] Очистка кэшей пакетов..."
if command -v pacman &> /dev/null; then
    echo "Обнаружен pacman. Для полной очистки выполните: sudo pacman -Sc --noconfirm"
fi
if command -v yay &> /dev/null; then
    echo "Очистка кэша yay..."
    rm -rf ~/.cache/yay/*
fi

# 2. Очистка кэшей языков программирования и сборки
echo "[2/4] Очистка кэшей разработки (pip, go, gradle, m2, npm, cargo)..."
rm -rf ~/.cache/pip/*
rm -rf ~/.cache/go-build/*
rm -rf ~/.cache/uv/*
rm -rf ~/.cache/yarn/*
rm -rf ~/.cache/electron/*
rm -rf ~/.cache/jedi/*
rm -rf ~/.gradle/*
rm -rf ~/.m2/*
rm -rf ~/.npm/*
rm -rf ~/.cargo/*
rm -rf ~/.bun/*
rm -rf ~/.nuget/*

# 3. Очистка временных файлов PortProton и системных логов
echo "[3/4] Очистка PortProton и логов..."
rm -rf ~/PortProton/data/tmp/*
echo "[3/4] Очистка системных логов..."
echo "Для очистки логов journalctl выполните: sudo journalctl --vacuum-time=3d"

# 4. Очистка корзины
echo "[4/4] Очистка корзины..."
rm -rf ~/.local/share/Trash/*

echo "--- Очистка завершена! ---"
df -h /
