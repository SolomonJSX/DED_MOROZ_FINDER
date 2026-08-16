import os 
from pathlib import Path
from dotenv import load_dotenv
from roboflow import Roboflow

load_dotenv()

def download_dataset(
    workspace: str,
    project_name: str,
    version: int,
    target_dir: str = "data/dataset"
):
    api_key = os.getenv("ROBOFLOW_API_KEY")
    if not api_key:
        raise ValueError("Ошибка: ROBOFLOW_API_KEY не найден в переменных окружения или .env файле.")

    print(f"Подключение к Roboflow Workspace: '{workspace}', Project: '{project_name}'...")
    rf = Roboflow(api_key=api_key)

    project = rf.workspace(workspace).project(project_name)
    dataset_version = project.version(version)

    output_path = Path(__file__).resolve().parent.parent / target_dir
    output_path.mkdir(parents=True, exist_ok=True)

    print(f"Скачивание датасета (версия {version}) в формате YOLOv8...")
    dataset = dataset_version.download(
        model_format="yolov8",
        location=str(output_path),
        overwrite=True
    )

    print(f"✅ Датасет успешно загружен в: {dataset.location}")

if __name__ == "__main__":
    import argparse

    parser = argparse.ArgumentParser(description="Загрузка датасета из Roboflow")
    parser.add_argument("--workspace", type=str, required=True, help="Имя workspace в Roboflow")
    parser.add_argument("--project", type=str, required=True, help="Имя проекта в Roboflow")
    parser.add_argument("--version", type=int, default=1, help="Номер версии датасета")

    args = parser.parse_args()

    download_dataset(
        workspace=args.workspace,
        project_name=args.project,
        version=args.version
    )