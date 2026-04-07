import os
import json
import sys

keyword = input().lower()
results = []

if len(sys.argv) > 1:
    folder = sys.argv[1]
else:
    folder = os.path.join(os.getcwd(), "appeals")

if not os.path.exists(folder):
   print("No 'appeals' folder found.")
else:
   for file in os.listdir(folder):
       if file.endswith(".json"):
           try:
               with open(os.path.join(folder, file), encoding="utf-8") as f:
                   data = json.load(f)
                   for field, value in data.items():
                       if isinstance(value, str) and keyword in value.lower():
                           results.append((file, field, value))
           except Exception as e:
               results.append((file, "ERROR", str(e)))

if not results:
   print("No matches found for keyword:", keyword)
else:
   # print nicely formatted table
   max_file_len = max(len(r[0]) for r in results)
   max_field_len = max(len(r[1]) for r in results)
   header = f"{'File':{max_file_len}} | {'Field':{max_field_len}} | Value"
   print(header)
   print("-" * len(header))
   for file, field, value in results:
       print(f"{file:{max_file_len}} | {field:{max_field_len}} | {value}")


