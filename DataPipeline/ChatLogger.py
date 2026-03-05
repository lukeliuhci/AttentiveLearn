import csv
from datetime import datetime

class ChatLogger:
    """
    ChatLogger is a class for logging chat messages to a TSV (tab-separated values) file.
    Attributes:
        log_file (str): The path to the log file.
        file (file object): The open file object for writing logs.
        writer (csv.writer): CSV writer object for writing rows to the log file.
    Methods:
        __init__(log_file=None):
            Initializes the ChatLogger. If no log_file is provided, defaults to 'chat_log.tsv'.
            If a log_file is provided, appends '_chat_log.tsv' to the filename.
            Opens the log file for writing and writes the header row.
        log_message(message, tag, platform):
            Logs a chat message with the current timestamp, a tag, and the platform.
            The timestamp is recorded with millisecond precision.
        close():
            Closes the log file.
    """
    def __init__(self, log_file=None):
        if log_file is None:
            log_file = 'chat_log.tsv'
        else:
            log_file = log_file + '_chat_log.tsv'
        self.log_file = log_file
        # Open the file once for the lifetime of the logger
        self.file = open(self.log_file, 'w', encoding='utf-8', newline='')
        self.writer = csv.writer(self.file, delimiter='\t')
        # Write CSV header
        self.writer.writerow(['timestamp', 'tag', 'platform', 'message'])

    def log_message(self, message, tag, platform):
        # Get timestamp with milliseconds
        timestamp = datetime.now().strftime('%Y-%m-%d %H:%M:%S.%f')[:-3]
        # Write the row (csv.writer handles escaping/quoting automatically)
        self.writer.writerow([timestamp, tag, platform, message])
        self.file.flush()  # <-- This line ensures immediate write

    def close(self):
        self.file.close()
