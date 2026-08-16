import argparse
from pathlib import Path
from ultralytics import YOLO

def train(epochs: int = 50, imgsz: int = 640, batch: int = 16, model_type: str = "yolov8n.pt"):
    base_dir = Path(__file__).resolve().parent.parent
    
    dataset_yaml = base_dir / "data" / "dataset" / "data.yaml"
    
    if not dataset_yaml.exists():
        dataset_yaml = base_dir / "data" / "data.yaml"

    if not dataset_yaml.exists():
        raise FileNotFoundError(f"Файл конфигурации датасета не найден по пути: {dataset_yaml}")

    print(f"Используется конфигурация: {dataset_yaml}")

    model = YOLO(model_type)
    model.train(
        data=str(dataset_yaml),
        epochs=epochs,
        imgsz=imgsz,
        batch=batch,
        project=str(base_dir / "models"),
        name="ded_moroz_exp",
        exist_ok=True
    )

if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Обучение YOLOv8 модели")
    parser.add_argument("--epochs", type=int, default=50)
    parser.add_argument("--imgsz", type=int, default=640)
    parser.add_argument("--batch", type=int, default=16)
    parser.add_argument("--model", type=str, default="yolov8n.pt")
    
    args = parser.parse_args()
    
    train(
        epochs=args.epochs,
        imgsz=args.imgsz,
        batch=args.batch,
        model_type=args.model
    )