from V3computeMetricsFromSingleFile import analyze_eye_tracking_data, get_newest_eyetracking_csv
import pandas as pd
import json

"""
file: flowUtils.py

This module provides utility functions for formatting system prompts and handling eye-tracking metrics
in the context of a lecture analysis application. Its main functionality is encapsulated in the
`format_system_prompt` function, which generates a system prompt string for downstream analysis or
interaction, optionally including formatted eye-tracking metrics data per lecture section.
Key Functions:
- format_system_prompt(metrics=None, lecture_part=1): Generates a system prompt string, optionally
    appending JSON-formatted eye-tracking metrics for each lecture section. The prompt is based on a
    template file corresponding to the lecture part. The metrics include section-level attention
    distribution index (adi), area of interest coverage, average fixation duration, and attention
    switches per second. A lower 'adi' score indicates that the user might need help in that section.
- read_file_as_string(filepath): Reads the contents of a file and returns it as a single string.
The module is designed to be used as a utility within a larger application that analyzes user
attention and engagement during lecture videos, providing formatted prompts for further processing
or feedback generation.
"""

sample_attention_data = """
\n=== Attention Metrics ===
Section  adi
1. Introduction and Motivation 0.71
2. Case Study 1: Concrete Quality Prediction 0.65
3. Case Study 2: Drug Dosage for Organ Transplants 0.61 
4. Visualizing Uncertainty 0.75
5. Bayesian Inference and Expert Information 0.54
6. Probabilistic Programming 0.82
7. Diagnostics and Iteration 0.46"""


def format_system_prompt(metrics=None, lecture_part=1):
    """
    Generates an system prompt string, optionally including formatted eye-tracking
    metrics data per section in the lecture. The base prompt is retrieved from a template
    file specified by the lecture part.

    If no metrics are provided, the function returns the base prompt. If metrics are provided,
    they are converted into a JSON format string and appended to the base prompt. The JSON includes
    section metrics such as 'adi', 'aoi_coverage', 'avg_fixation_duration_ms', and
    'attention_switches_per_second'. A lower 'adi' score indicates that the user might need help.

    Args:
        metrics (dict, optional): A dictionary containing eye-tracking metrics with
        'section_metrics' data. Defaults to None.
        lecture_part (int, optional): The part of the lecture for which the prompt is generated.
        Defaults to 1.

    Returns:
        str: Formatted analysis prompt string, potentially including JSON-formatted metrics data.
    """
    prompt_file = "Baseprompt_Template_Part_1.txt" if lecture_part == 1 else "Baseprompt_Template_Part_3.txt"
    print("Prompt file:", lecture_part)
    if metrics is not None:
        print("Metrics available!")
    try:
        prompt = read_file_as_string(prompt_file)
    except Exception as e:
        print(e)


    
    if metrics is not None:
        df = metrics['section_metrics'][['Section', 'adi', 'aoi_coverage', 'avg_fixation_duration_ms', 'attention_switches_per_second']]
        json_str = df.to_json(orient='records')
        parsed = json.loads(json_str)
        pretty_metrics_json = json.dumps(parsed, indent=2)

        full_prompt = f"""{prompt}

        For the Eyetracking, pay attention to the adi metric as this is a combined score for each section to determine if the user might need help.
        A lower adi score indicates that the user might need help.
        Here is the data in JSON format:

        {pretty_metrics_json}"""

        print("Metrics added:\n", pretty_metrics_json)
        print("full prompt:\n", full_prompt)
        return full_prompt

    return prompt

def read_file_as_string(filepath):
    """
    Reads the contents of a file and returns it as a single string.

    Args:
        filepath (str): The path to the file to be read.

    Returns:
        str: The contents of the file as a string, with lines joined by newline characters.

    Raises:
        FileNotFoundError: If the specified file does not exist.
        IOError: If an I/O error occurs while reading the file.
    """
    with open(filepath, encoding="utf-8") as f:
        content = f.read()
        return '\n'.join([line for line in content.splitlines()])



if __name__ == "__main__":
    filepath = get_newest_eyetracking_csv()
    metrics = analyze_eye_tracking_data(filepath)
    # Metrics is a dictionary that contains the results of the analysis.
    # It may contain the following keys:
    # - section_metrics: DataFrame with the following columns
    #   - Section: The name of the section
    #   - adi: The attention distribution index for that section
    #   - may_need_help: True if the section might need help based on the ADI
    # - total_duration_seconds: The total time the user spent watching the video
    # - dwell_time_per_layer: DataFrame with the following columns
    #   - LayerName: The name of the layer
    #   - dwell_time_sec: The total time the user spent on that layer
    #   - fixation_count: The number of times the user looked at the layer
    # - transition_matrix: A DataFrame of the transition probabilities between layers
    # - attention_switches_per_second: The average number of attention switches per second
    for key in metrics.keys():
        print(f"Key: {key}")
        print(f"Type: {type(metrics[key])}")
        
        value = metrics[key]
        
        # Handle DataFrames specially for shape
        if isinstance(value, pd.DataFrame):
            print(f"Dimension (rows, columns): {value.shape}")
        # For lists/dicts with long string representations
        elif isinstance(value, (list, dict)) and len(str(value)) > 200:
            print(f"Dimension: {len(value)}")  # Length for lists/dicts
        # For other long values (strings, arrays, etc)
        elif len(str(value)) > 200:
            print(f"Dimension: {len(str(value))} characters")
        # Regular display for short values
        else:
            print(f"Value: {value}")
    
    print("-" * 40)

    print(format_analysis_prompt(metrics=metrics))