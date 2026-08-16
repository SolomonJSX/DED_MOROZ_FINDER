import sys
from pathlib import Path
from ultralytics import YOLO

def run_inference(image_path: str, weights_path: str = "models/ded_moroz_exp/weights/best.pt"):
    if not Path(weights_path).exists():
        raise FileNotFoundError(f"Файл весов не найден: {weights_path}. Сначала обучите модель.")

    model = YOLO(weights_path)
    results = model(image_path, conf=0.5)

    for result in results:
        output_path = Path(image_path).stem + "_result.jpg"
        result.save(filename=output_path)
        print(f"Результать сохранен в {output_path}")



if __name__ == "__main__":
    if len(sys.argv) > 1:
        run_inference(sys.argv[1])
    else:
        print("Укажите путь к изображению: uv run python src/infer.py path/to/photo.jpg")