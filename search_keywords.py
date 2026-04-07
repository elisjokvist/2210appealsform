# Eli Sjokvist T00692047
# April 7 2026
# COMP 2210-01 Final Project
# keyword search function, printing table of inputs containing keyword

import os
import json
import sys

# prompt user for keyword entry and convert to lower-case
keyword = input().lower()

# initialize empty list for search results
results = []

# find what folder to search
if len(sys.argv) > 1:
    folder = sys.argv[1]
else:
    folder = os.path.join(os.getcwd(), "appeals")

# check if folder exists
if not os.path.exists(folder):
   print("No 'appeals' folder found.")
else:
   for file in os.listdir(folder):
       if file.endswith(".json"):
           try:
               # load data
               with open(os.path.join(folder, file), encoding="utf-8") as f:
                   data = json.load(f)
                   # search for keyword
                   for field, value in data.items():
                       if isinstance(value, str) and keyword in value.lower():
                           results.append((file, field, value))
            # error handling
           except Exception as e:
               results.append((file, "ERROR", str(e)))

# inform user if keyword is not in data
if not results:
   print("No matches found for keyword:", keyword)

# print the file that holds the keyword
else:
   max_file_len = max(len(r[0]) for r in results)
   max_field_len = max(len(r[1]) for r in results)
   max_value_len = 50
   header = f"{'File':<{max_file_len}}  |  {'Field':<{max_field_len}}  |  Value"
   print(header)
   print("-" * (len(header) + 50))
   for file, field, value in results:
        truncated_value = value if len(value) <= max_value_len else value[:max_value_len-3] + "..."
        print(f"{file:<{max_file_len}}  |  {field:<{max_field_len}}  | {truncated_value}")