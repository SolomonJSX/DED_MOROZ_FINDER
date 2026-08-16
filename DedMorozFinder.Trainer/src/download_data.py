from pathlib import Path
from icrawler.builtin import BingImageCrawler

def crawl_images(keyword: str, max_num: int, output_subfolder: str):
    save_dir = Path(__file__).resolve().parent.parent / "data" / "raw" / output_subfolder
    save_dir.mkdir(parents=True, exist_ok=True)

    crawler = BingImageCrawler(storage={"root_dir": str(save_dir)})
    crawler.crawl(keyword=keyword, max_num=max_num)

if __name__ == "__main__":
    queries = [
        ("Дед Мороз открытка", 40, "postcards"),
        ("Дед Мороз в полный рост фото", 40, "full_body"),
        ("Дед Мороз на празднике в толпе", 40, "crowd"),
        ("зимний заснеженный лес без людей", 20, "backgrounds")
    ]

    for query, count, folder in queries:
        crawl_images(query, count, folder)