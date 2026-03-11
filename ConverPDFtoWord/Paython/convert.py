from pdf2docx import Converter
import sys
import os

def convert(pdf_path):
    docx_path = os.path.splitext(pdf_path)[0] + ".docx"
    cv = Converter(pdf_path)
    cv.convert(docx_path)
    cv.close()

if __name__ == "__main__":
    try:
        pdf_file = sys.argv[1]
        convert(pdf_file)
        print("SUCCESS")
    except Exception as e:
        print("ERROR:", str(e))
        sys.exit(1)