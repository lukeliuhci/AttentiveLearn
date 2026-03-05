import pandas as pd
import numpy as np
import matplotlib.pyplot as plt
from datetime import datetime
import os

# Set global pandas float display to 2 decimals
pd.options.display.float_format = '{:.2f}'.format

def analyze_eye_tracking_data(csv_path, punish_weight=0.2):
    """
    Analyzes eye tracking data from a CSV file and calculates various metrics.
    Parameters:
        csv_path (str): Path to the CSV file containing eye tracking data.
        punish_weight (float): Weight for penalizing sections with high attention switching.
    Returns:
        dict: A dictionary containing various metrics calculated from the eye tracking data.
    """
    print(f"Analyzing eye tracking data from: {csv_path}")

    # Load the CSV file and parse timestamps
    df = pd.read_csv(csv_path, parse_dates=['Timestamp'])
    df = df.sort_values('UnixTimeMs')

    # Fill None values
    df['LayerID'] = df['LayerID'].fillna('None')
    df['LayerName'] = df['LayerName'].fillna('None')
    df['Section'] = df['Section'].fillna('Unknown').astype(str)

    # Calculate metrics
    metrics = {}

    # 1. Total recording duration
    duration_ms = df['UnixTimeMs'].max() - df['UnixTimeMs'].min()
    metrics['total_duration_seconds'] = round(duration_ms / 1000, 2)

    # 2. Dwell time per layer (overall)
    df['LayerChanged'] = df['LayerID'].shift() != df['LayerID']
    df['DwellGroup'] = df['LayerChanged'].cumsum()
    dwell_times = df.groupby(['DwellGroup', 'LayerID', 'LayerName', 'Section']).agg({
        'UnixTimeMs': ['min', 'max']
    }).reset_index()
    dwell_times.columns = ['DwellGroup', 'LayerID', 'LayerName', 'Section', 'UnixTimeMs_min', 'UnixTimeMs_max']
    dwell_times['dwell_time_ms'] = dwell_times['UnixTimeMs_max'] - dwell_times['UnixTimeMs_min']
    dwell_times['dwell_time_sec'] = (dwell_times['dwell_time_ms'] / 1000).round(2)

    # AOI mask: Only AOIs (LayerID != 0)
    aoi_mask = (dwell_times['LayerID'] != 0) & (dwell_times['LayerID'] != 12) # True for AOIs, False for the "None" layer or Avatar 

    # Section-level AOI metrics
    section_aoi_metrics = []
    max_transitions_sec = 0
    for section, group in dwell_times.groupby('Section'):
        section_total_time = group['dwell_time_ms'].sum()
        group['LayerChanged'] = (group['LayerID'] != group['LayerID'].shift()).astype(int)
        section_fixation_count = group['LayerChanged'].sum()
        section_transitions_per_second = section_fixation_count / section_total_time * 1000
        max_transitions_sec = max(max_transitions_sec, section_transitions_per_second)
        section_aoi_dwell = group.loc[aoi_mask & (group['Section'] == section)]['dwell_time_ms'].sum()
        section_none_dwell = group[((group['LayerID'] == 0) | (group['LayerID'] == 12)) & \
                           (group['Section'] == section)]['dwell_time_ms'].sum()
        aoi_coverage = round(section_aoi_dwell / section_total_time, 2) if section_total_time > 0 else np.nan
        off_aoi_coverage = round(section_none_dwell / section_total_time, 2) if section_total_time > 0 else np.nan
        section_aoi_dwell_times = group.loc[aoi_mask & (group['Section'] == section)].groupby('LayerID')['dwell_time_ms'].sum()
        total_aoi_time = section_aoi_dwell_times.sum()
        aoi_dwell_percentages = (section_aoi_dwell_times / total_aoi_time * 100).round(2).to_dict() if total_aoi_time > 0 else {}
        section_aoi_metrics.append({
            'Section': section,
            'section_total_dwell_ms': round(section_total_time, 2),
            'section_fixation_count': section_fixation_count,
            'section_fixation_switches_per_second': round(section_transitions_per_second, 2),
            'aoi_dwell_time_ms': round(section_aoi_dwell, 2),
            'none_dwell_time_ms': round(section_none_dwell, 2),
            'aoi_coverage': aoi_coverage,
            'off_aoi_coverage': off_aoi_coverage,
            'aoi_dwell_percentages': aoi_dwell_percentages
        })
        
    
    section_aoi_metrics_df = pd.DataFrame(section_aoi_metrics)
    section_aoi_metrics_df['adi'] = section_aoi_metrics_df['aoi_coverage'] - punish_weight * (section_aoi_metrics_df['section_fixation_switches_per_second'] / max_transitions_sec)

    # 3. Aggregate dwell time by layer (overall)
    layer_dwell = dwell_times.groupby(['LayerID', 'LayerName']).agg({
        'dwell_time_ms': 'sum',
        'dwell_time_sec': 'sum',
        'DwellGroup': 'count'
    }).reset_index()
    layer_dwell = layer_dwell.rename(columns={'DwellGroup': 'fixation_count'})
    layer_dwell['percentage'] = ((layer_dwell['dwell_time_ms'] / duration_ms) * 100).round(2)
    metrics['dwell_time_per_layer'] = layer_dwell.round(2)

    # 4. Section-specific metrics
    section_layer_dwell = dwell_times.groupby(['Section', 'LayerID', 'LayerName']).agg({
        'dwell_time_ms': 'sum',
        'dwell_time_sec': 'sum',
        'DwellGroup': 'count'
    }).reset_index()
    section_layer_dwell = section_layer_dwell.rename(columns={'DwellGroup': 'fixation_count'})
    metrics['dwell_time_per_section_layer'] = section_layer_dwell.round(2)

    # 5. Section-level aggregated metrics
    section_metrics = section_layer_dwell.groupby('Section').agg({
        'dwell_time_ms': 'sum',
        'dwell_time_sec': 'sum',
        'fixation_count': 'sum'
    }).reset_index()
    section_metrics['percentage'] = ((section_metrics['dwell_time_ms'] / duration_ms) * 100).round(2)

    # Calculate average fixation duration per section
    section_fixation_stats = dwell_times.groupby('Section').agg({
        'dwell_time_ms': ['mean', 'median', 'max', 'count']
    })
    section_fixation_stats.columns = ['avg_fixation_duration_ms', 'median_fixation_duration_ms',
                                      'max_fixation_duration_ms', 'total_fixations']
    section_fixation_stats = section_fixation_stats.reset_index()
    section_fixation_stats = section_fixation_stats.round(2)

    # Merge fixation stats with section metrics
    section_metrics = pd.merge(section_metrics, section_fixation_stats, on='Section')

    # Merge AOI metrics into section metrics
    section_metrics = pd.merge(section_metrics, section_aoi_metrics_df, on='Section', how='left').round(2)

    # 6. Transition matrix between layers (overall)
    transitions = df[df['LayerChanged']].copy()
    transitions['prev_layer'] = df['LayerID'].shift()
    transition_matrix = pd.crosstab(
        transitions['prev_layer'],
        transitions['LayerID'],
        normalize='index'
    )
    metrics['transition_matrix'] = transition_matrix.round(2)

    # 7. Transition matrices per section
    section_transitions = {}
    for section, group in df.groupby('Section'):
        section_df = group.copy()
        section_df['LayerChanged'] = section_df['LayerID'].shift() != section_df['LayerID']
        section_transitions_df = section_df[section_df['LayerChanged']].copy()
        section_transitions_df['prev_layer'] = section_df['LayerID'].shift()
        if len(section_transitions_df) > 1:
            section_matrix = pd.crosstab(
                section_transitions_df['prev_layer'],
                section_transitions_df['LayerID'],
                normalize='index'
            )
            section_transitions[section] = section_matrix.round(2)
    metrics['section_transition_matrices'] = section_transitions

    # 8. Overall fixation metrics
    metrics['total_fixations'] = len(dwell_times)
    metrics['avg_fixation_duration_ms'] = round(dwell_times['dwell_time_ms'].mean(), 2)
    metrics['median_fixation_duration_ms'] = round(dwell_times['dwell_time_ms'].median(), 2)
    metrics['max_fixation_duration_ms'] = round(dwell_times['dwell_time_ms'].max(), 2)

    # 9. Saccade metrics (transitions between layers)
    metrics['total_layer_transitions'] = len(transitions)

    # 10. Calculate attention switching frequency (transitions per second)
    metrics['attention_switches_per_second'] = round(
        metrics['total_layer_transitions'] / metrics['total_duration_seconds'], 2
    )

    # 11. Identify sections that might need help
    section_attention_switches = {}
    for section, group in df.groupby('Section'):
        section_df = group.copy()
        section_df['LayerChanged'] = section_df['LayerID'].shift() != section_df['LayerID']
        section_transitions_count = section_df['LayerChanged'].sum()
        section_duration_sec = (section_df['UnixTimeMs'].max() - section_df['UnixTimeMs'].min()) / 1000
        if section_duration_sec > 0:
            section_attention_switches[section] = round(section_transitions_count / section_duration_sec, 2)
        else:
            section_attention_switches[section] = 0
    section_switches_df = pd.DataFrame({
        'Section': list(section_attention_switches.keys()),
        'attention_switches_per_second': list(section_attention_switches.values())
    })
    section_metrics = pd.merge(section_metrics, section_switches_df, on='Section')

    # Flag sections that might need help (using statistical outliers)
    mean_switches = section_metrics['attention_switches_per_second'].mean()
    std_switches = section_metrics['attention_switches_per_second'].std()
    mean_fixation_duration = section_metrics['avg_fixation_duration_ms'].mean()
    std_fixation_duration = section_metrics['avg_fixation_duration_ms'].std()

    section_metrics['high_attention_switching'] = section_metrics['attention_switches_per_second'] > (mean_switches + std_switches)
    section_metrics['long_fixation_duration'] = section_metrics['avg_fixation_duration_ms'] > (mean_fixation_duration + std_fixation_duration)
    section_metrics['may_need_help'] = (
        section_metrics['high_attention_switching'] |
        section_metrics['long_fixation_duration']
    )
    metrics['section_metrics'] = section_metrics.round(2)
    # --- ADDED CODE TO PRINT SECTION_METRICS TO CONSOLE ---
    print("\n=== Section Metrics (Console Output) ===")
    print(metrics['section_metrics'].to_string()) # .to_string() helps display large DataFrames better
    # --- END OF ADDED CODE ---
    return metrics

import textwrap

def wrap_labels(labels, width=15):
    """Wrap long labels to the specified width for better visualization."""
    return [textwrap.fill(str(label), width) for label in labels]

def generate_visualizations(metrics, csv_path, output_dir):
    """
    Generate visualizations based on the metrics calculated from the eye tracking data.
    Parameters:
        metrics (dict): A dictionary containing various metrics calculated from the eye tracking data.
        csv_path (str): Path to the CSV file containing eye tracking data.
        output_dir (str): Directory where the visualizations will be saved.
    """

    csv_filename = os.path.splitext(os.path.basename(csv_path))[0]
    subfolder_path = os.path.join(output_dir, csv_filename)
    os.makedirs(subfolder_path, exist_ok=True)
    print(f"Saving visualizations to: {subfolder_path}")

    # 1. Dwell time distribution pie chart (overall)
    plt.figure(figsize=(12, 8))
    dwell_data = metrics['dwell_time_per_layer']
    dwell_data = dwell_data.sort_values('percentage', ascending=False)
    colors = plt.cm.tab20(np.linspace(0, 1, len(dwell_data)))
    if 'None' in dwell_data['LayerName'].values:
        none_idx = dwell_data['LayerName'].tolist().index('None')
        colors[none_idx] = [1, 0.3, 0.3, 1]
    wrapped_labels = wrap_labels(dwell_data['LayerName'], width=15)
    plt.pie(dwell_data['percentage'], labels=wrapped_labels,
            autopct='%1.2f%%', startangle=90, colors=colors)
    plt.axis('equal')
    plt.title('Overall Dwell Time Distribution by Layer')
    plt.savefig(os.path.join(subfolder_path, 'overall_dwell_time_pie.png'))
    plt.close()

    # 2. Transition matrix heatmap (overall)
    plt.figure(figsize=(10, 8))
    transition_matrix = metrics['transition_matrix']
    plt.imshow(transition_matrix, cmap='viridis')
    plt.colorbar(label='Transition Probability')
    plt.xticks(range(len(transition_matrix.columns)), wrap_labels(transition_matrix.columns, width=12), rotation=45)
    plt.yticks(range(len(transition_matrix.index)), wrap_labels(transition_matrix.index, width=12))
    plt.xlabel('To Layer')
    plt.ylabel('From Layer')
    plt.title('Overall Transition Probability Between Layers')
    plt.tight_layout()
    plt.savefig(os.path.join(subfolder_path, 'overall_transition_matrix.png'))
    plt.close()

    # 3. Bar chart of fixation counts per layer (overall)
    plt.figure(figsize=(10, 6))
    ax = dwell_data.plot(kind='bar', x='LayerName', y='fixation_count', color=colors, legend=False)
    ax.set_xticklabels(wrap_labels(dwell_data['LayerName'], width=15))
    plt.title('Overall Number of Fixations per Layer')
    plt.ylabel('Fixation Count')
    plt.tight_layout()
    plt.savefig(os.path.join(subfolder_path, 'overall_fixation_count.png'))
    plt.close()

    # 4. Bar chart of dwell time per layer (overall)
    plt.figure(figsize=(10, 6))
    ax = dwell_data.plot(kind='bar', x='LayerName', y='dwell_time_sec', color=colors, legend=False)
    ax.set_xticklabels(wrap_labels(dwell_data['LayerName'], width=15))
    plt.title('Overall Dwell Time per Layer (seconds)')
    plt.ylabel('Dwell Time (s)')
    plt.tight_layout()
    plt.savefig(os.path.join(subfolder_path, 'overall_dwell_time_bar.png'))
    plt.close()

    # 5. Section comparison - Dwell time
    plt.figure(figsize=(12, 6))
    section_metrics = metrics['section_metrics'].sort_values('dwell_time_sec', ascending=False)
    ax = section_metrics.plot(
        kind='bar', x='Section', y='dwell_time_sec', color='skyblue', legend=False
    )
    ax.set_xticklabels(wrap_labels(section_metrics['Section'], width=15))
    plt.title('Dwell Time by Section')
    plt.ylabel('Dwell Time (seconds)')
    plt.tight_layout()
    plt.savefig(os.path.join(subfolder_path, 'section_dwell_time.png'))
    plt.close()

    # 6. Section comparison - Fixation count
    plt.figure(figsize=(12, 6))
    section_metrics = metrics['section_metrics'].sort_values('fixation_count', ascending=False)
    ax = section_metrics.plot(
        kind='bar', x='Section', y='fixation_count', color='lightgreen', legend=False
    )
    ax.set_xticklabels(wrap_labels(section_metrics['Section'], width=15))
    plt.title('Fixation Count by Section')
    plt.ylabel('Number of Fixations')
    plt.tight_layout()
    plt.savefig(os.path.join(subfolder_path, 'section_fixation_count.png'))
    plt.close()

    # 7. Section comparison - Average fixation duration
    plt.figure(figsize=(12, 6))
    section_metrics = metrics['section_metrics'].sort_values('avg_fixation_duration_ms', ascending=False)
    ax = section_metrics.plot(
        kind='bar', x='Section', y='avg_fixation_duration_ms', color='salmon', legend=False
    )
    ax.set_xticklabels(wrap_labels(section_metrics['Section'], width=15))
    plt.title('Average Fixation Duration by Section')
    plt.ylabel('Duration (ms)')
    plt.tight_layout()
    plt.savefig(os.path.join(subfolder_path, 'section_avg_fixation_duration.png'))
    plt.close()

    # 8. Section comparison - Attention switching
    plt.figure(figsize=(12, 6))
    section_metrics = metrics['section_metrics'].sort_values('attention_switches_per_second', ascending=False)
    ax = section_metrics.plot(
        kind='bar', x='Section', y='attention_switches_per_second', color='mediumpurple', legend=False
    )
    ax.set_xticklabels(wrap_labels(section_metrics['Section'], width=15))
    plt.title('Attention Switches per Second by Section')
    plt.ylabel('Switches/Second')
    plt.tight_layout()
    plt.savefig(os.path.join(subfolder_path, 'section_attention_switches.png'))
    plt.close()

    # 9. Highlight sections that may need help
    plt.figure(figsize=(12, 6))
    help_sections = metrics['section_metrics'].copy()
    colors = ['red' if x else 'green' for x in help_sections['may_need_help']]
    ax = help_sections.plot(kind='bar', x='Section', y='percentage', color=colors, legend=False)
    ax.set_xticklabels(wrap_labels(help_sections['Section'], width=15))
    plt.title('Sections That May Need Help (Red)')
    plt.ylabel('Percentage of Total Time')
    plt.tight_layout()
    plt.savefig(os.path.join(subfolder_path, 'sections_needing_help.png'))
    plt.close()


    # 10. Section-specific transition matrices (for sections with enough data)
    section_transitions = metrics['section_transition_matrices']
    for section, matrix in section_transitions.items():
        plt.figure(figsize=(10, 8))
        plt.imshow(matrix, cmap='viridis')
        plt.colorbar(label='Transition Probability')
        plt.xticks(range(len(matrix.columns)), wrap_labels(matrix.columns, width=12), rotation=45)
        plt.yticks(range(len(matrix.index)), wrap_labels(matrix.index, width=12))
        plt.xlabel('To Layer')
        plt.ylabel('From Layer')
        plt.title(f'Transition Probability in Section: {section}')
        plt.tight_layout()
        plt.savefig(os.path.join(subfolder_path, f'section_{section}_transition_matrix.png'))
        plt.close()

    # 11. Create pie charts for each section showing layer distribution
    for section, group in metrics['dwell_time_per_section_layer'].groupby('Section'):
        plt.figure(figsize=(10, 8))
        total_section_time = group['dwell_time_ms'].sum()
        group = group.copy()
        group['percentage'] = (group['dwell_time_ms'] / total_section_time * 100).round(2)
        group = group.sort_values('percentage', ascending=False)
        colors = plt.cm.tab20(np.linspace(0, 1, len(group)))
        if 'None' in group['LayerName'].values:
            none_idx = group['LayerName'].tolist().index('None')
            colors[none_idx] = [1, 0.3, 0.3, 1]
        wrapped_labels = wrap_labels(group['LayerName'], width=15)
        plt.pie(group['percentage'], labels=wrapped_labels,
                autopct='%1.2f%%', startangle=90, colors=colors)
        plt.axis('equal')
        plt.title(f'Dwell Time Distribution by Layer in Section: {section}')
        plt.savefig(os.path.join(subfolder_path, f'section_{section}_dwell_time_pie.png'))
        plt.close()

        plt.figure(figsize=(10, 6))
        ax = group.plot(kind='bar', x='LayerName', y='fixation_count', color=colors, legend=False)
        ax.set_xticklabels(wrap_labels(group['LayerName'], width=15))
        plt.title(f'Fixation Count by Layer in Section: {section}')
        plt.ylabel('Fixation Count')
        plt.tight_layout()
        plt.savefig(os.path.join(subfolder_path, f'section_{section}_fixation_count.png'))
        plt.close()

    # Export processed data (rounded)
    metrics['dwell_time_per_layer'].to_csv(os.path.join(subfolder_path, "overall_eye_tracking_metrics.csv"), index=False, float_format='%.2f')
    metrics['section_metrics'].to_csv(os.path.join(subfolder_path, "section_metrics.csv"), index=False, float_format='%.2f')
    metrics['dwell_time_per_section_layer'].to_csv(os.path.join(subfolder_path, "section_layer_metrics.csv"), index=False, float_format='%.2f')
    print(f"Metrics exported to: {subfolder_path}")


def print_section_layer_metrics(metrics, section_name=None):
    """
    Print section-specific layer metrics from the eye tracking data.
    Parameters:
        metrics (dict): A dictionary containing various metrics calculated from the eye tracking data.
        section_name (str): Optional. If provided, only metrics for this section will be printed.
    """

    section_layer_data = metrics['dwell_time_per_section_layer']
    if section_name:
        section_data = section_layer_data[section_layer_data['Section'] == section_name]
        if section_data.empty:
            print(f"No data found for section: {section_name}")
            return
        total_section_time = section_data['dwell_time_ms'].sum()
        section_data['percentage'] = (section_data['dwell_time_ms'] / total_section_time * 100).round(2)
        print(f"\n=== Layer Metrics for Section: {section_name} ===")
        print(section_data[['LayerName', 'dwell_time_sec', 'percentage', 'fixation_count']].sort_values('percentage', ascending=False))
    else:
        for section, group in section_layer_data.groupby('Section'):
            total_section_time = group['dwell_time_ms'].sum()
            group = group.copy()
            group['percentage'] = (group['dwell_time_ms'] / total_section_time * 100).round(2)
            print(f"\n=== Layer Metrics for Section: {section} ===")
            print(group[['LayerName', 'dwell_time_sec', 'percentage', 'fixation_count']].sort_values('percentage', ascending=False))

def main():
    csv_path = get_newest_eyetracking_csv()
    if not os.path.exists(csv_path):
        print(f"Error: File not found at {csv_path}")
        return

    metrics = analyze_eye_tracking_data(csv_path)

    print("\n=== Eye Tracking Analysis Summary ===")
    print(f"Total recording duration: {metrics['total_duration_seconds']:.2f} seconds")
    print(f"Total fixations: {metrics['total_fixations']}")
    print(f"Average fixation duration: {metrics['avg_fixation_duration_ms']:.2f} ms")
    print(f"Attention switches per second: {metrics['attention_switches_per_second']:.2f}")

    print("\n=== Overall Dwell Time per Layer ===")
    print(metrics['dwell_time_per_layer'][['LayerName', 'dwell_time_sec', 'percentage', 'fixation_count']])

    print("\n=== Section Metrics ===")
    section_display = metrics['section_metrics'][['Section', 'dwell_time_sec', 'percentage',
        'fixation_count', 'avg_fixation_duration_ms',
        'attention_switches_per_second', 'may_need_help', 'adi']]
    print(section_display)

    print("\n=== Layer Metrics by Section ===")
    print_section_layer_metrics(metrics)

    output_dir = os.path.join(os.path.dirname(csv_path), "analysis_results")
    generate_visualizations(metrics, csv_path, output_dir)

    help_sections = metrics['section_metrics'][metrics['section_metrics']['may_need_help']]
    if not help_sections.empty:
        print("\n=== Sections That May Need Help ===")
        print(help_sections[['Section', 'fixation_count', 'avg_fixation_duration_ms',
            'attention_switches_per_second']])
        print("\nThese sections show unusual eye tracking patterns that may indicate confusion or difficulty.")
    else:
        print("\nNo sections were identified as potentially needing help.")

def get_newest_eyetracking_csv(directory_path="./uploads/"):
    """
    Returns the path to the newest eye tracking CSV file in the specified directory.

    The function searches for files with the pattern 'eyetrack_data_YYYY-MM-DD_HH-MM-SS.csv'
    and selects the most recent one based on the timestamp in the filename.

    Parameters:
        directory_path (str): Path to the directory containing CSV files.
                              Default is './uploads/'

    Returns:
        str: Full path to the newest CSV file, or None if no matching files found.
    """

    if not os.path.exists(directory_path):
        print(f"Directory not found: {directory_path}")
        return None
    csv_files = [f for f in os.listdir(directory_path) if f.endswith('.csv')]
    newest_file = None
    newest_datetime = None
    for file in csv_files:
        try:
            if not file.startswith('eyetrack_data_'):
                continue
            datetime_str = file[len('eyetrack_data_'):-len('.csv')]
            file_datetime = datetime.strptime(datetime_str, '%Y-%m-%d_%H-%M-%S')
            if newest_datetime is None or file_datetime > newest_datetime:
                newest_datetime = file_datetime
                newest_file = file
        except Exception as e:
            continue
    if newest_file:
        full_path = os.path.join(directory_path, newest_file)
        print(f"Found newest file: {full_path} (timestamp: {newest_datetime})")
        return full_path
    else:
        print(f"No matching eye tracking CSV files found in {directory_path}")
        return None

if __name__ == "__main__":
    main()
