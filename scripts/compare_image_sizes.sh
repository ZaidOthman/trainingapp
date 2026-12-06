#!/usr/bin/env bash
# Efficiency experiment: builds the app on the normal runtime image and on the smaller "chiseled" image
# and prints both sizes. A smaller image = less disk, faster pulls, less attack surface.
cd "$(dirname "$0")/.."
sudo docker build -q -f Dockerfile -t trainingapp:std . >/dev/null || exit 1
sudo docker build -q -f Dockerfile.chiseled -t trainingapp:chiseled . >/dev/null || exit 1

mb() { awk -v b="$1" 'BEGIN { printf "%.1f", b / 1024 / 1024 }'; }
STD=$(sudo docker image inspect -f '{{.Size}}' trainingapp:std)
CHI=$(sudo docker image inspect -f '{{.Size}}' trainingapp:chiseled)

echo "Standard image : $(mb "$STD") MB"
echo "Chiseled image : $(mb "$CHI") MB"
awk -v a="$STD" -v b="$CHI" 'BEGIN { printf "Saving         : %.1f MB (%.0f%%)\n", (a-b)/1024/1024, (a-b)/a*100 }'
