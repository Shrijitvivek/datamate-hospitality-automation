
import tkinter as tk
import json
import subprocess
import threading
import time
from datetime import datetime, timedelta
from pathlib import Path

project_dir = Path(__file__).resolve().parent.parent
config_path = project_dir / "UiPathAutomation" / "config.json"

with open(config_path, "r") as file:
    config = json.load(file)

root = tk.Tk()
root.title("Datamate Automation Control Panel")
root.geometry("550x850")

status = tk.StringVar(value="Ready")
last_export = tk.StringVar(value="Not yet exported")
last_error = tk.StringVar(value="None")
delivery_status = tk.StringVar(value="Pending")
next_run = tk.StringVar(value="Not scheduled")

scheduled = False
running = False
timer_id = None

tk.Label(
    root,
    text="Datamate Automation",
    font=("Arial", 20, "bold")
).pack(pady=15)

status_label = tk.Label(
    root,
    textvariable=status,
    font=("Arial", 12, "bold"),
    fg="green"
)
status_label.pack(pady=5)

fields = {
    "Report": "report_type",
    "From Date": "from_date",
    "To Date": "to_date",
    "Outlet": "outlet",
    "Category": "category",
    "Output Folder": "output_folder",
}

for label, key in fields.items():
    tk.Label(
        root,
        text=f"{label}: {config[key]}",
        font=("Arial", 11)
    ).pack(pady=4)

tk.Label(root, text="Refresh Interval (seconds)").pack(pady=5)

interval = tk.Entry(root)
interval.insert(0, str(config["interval_seconds"]))
interval.pack()

message = tk.Label(root, text="", wraplength=500)
message.pack()


def save_interval():
    try:
        value = int(interval.get())

        if value <= 0:
            raise ValueError

        config["interval_seconds"] = value

        with open(config_path, "w") as file:
            json.dump(config, file, indent=4)

        message.config(text="Interval saved!", fg="green")

        if scheduled and not running:
            schedule_next_run()

    except ValueError:
        message.config(
            text="Enter a positive integer",
            fg="red"
        )

    except OSError as error:
        message.config(text=str(error), fg="red")


save_button = tk.Button(
    root,
    text="Save Interval",
    command=save_interval
)
save_button.pack(pady=5)

tk.Label(
    root,
    text="Execution Mode",
    font=("Arial", 11, "bold")
).pack(pady=5)

execution_mode = tk.StringVar(value="visible")

tk.Radiobutton(
    root,
    text="Visible",
    variable=execution_mode,
    value="visible"
).pack()

tk.Radiobutton(
    root,
    text="Silent (Not supported yet)",
    variable=execution_mode,
    value="silent",
    state="disabled"
).pack()


def update_buttons():
    run_button.config(
        state="disabled" if running else "normal"
    )

    save_button.config(
        state="disabled" if running else "normal"
    )

    start_button.config(
        state="disabled" if scheduled or running else "normal"
    )

    pause_button.config(
        state="normal" if scheduled else "disabled"
    )


def cancel_timer():
    global timer_id

    if timer_id is not None:
        root.after_cancel(timer_id)
        timer_id = None


def schedule_next_run():
    global timer_id

    cancel_timer()

    if not scheduled:
        next_run.set("Not scheduled")
        return

    seconds = int(config["interval_seconds"])

    upcoming = datetime.now() + timedelta(seconds=seconds)

    next_run.set(
        upcoming.strftime("%d-%m-%Y %I:%M:%S %p")
    )

    timer_id = root.after(
        seconds * 1000,
        scheduled_execution
    )


def scheduled_execution():
    global timer_id

    timer_id = None

    if scheduled and not running:
        run_now()


def start_schedule():
    global scheduled

    if scheduled or running:
        return

    scheduled = True

    message.config(
        text="Scheduled automation started",
        fg="green"
    )

    run_now()


def pause_schedule():
    global scheduled

    scheduled = False

    cancel_timer()

    next_run.set("Not scheduled")

    if running:
        message.config(
            text="Paused. Current execution will finish.",
            fg="orange"
        )
    else:
        status.set("Paused")
        status_label.config(fg="orange")

        message.config(
            text="Scheduled automation paused",
            fg="orange"
        )

    update_buttons()


def execution_finished():
    global running

    running = False

    update_buttons()

    if scheduled:
        schedule_next_run()
    else:
        next_run.set("Not scheduled")


def execution_success(export_time, count):
    last_export.set(export_time)

    delivery_status.set(f"Successful ({count} PDF)")
    delivery_label.config(fg="green")

    if not scheduled and message.cget("text").startswith("Paused"):
        status.set("Paused")
        status_label.config(fg="orange")
    else:
        status.set("Ready")
        status_label.config(fg="green")

    execution_finished()


def execution_failed(error_text):
    last_error.set(error_text)

    delivery_status.set("Failed")
    delivery_label.config(fg="red")

    status.set("Failed")
    status_label.config(fg="red")

    execution_finished()


def execute_automation():
    try:
        started_at = time.time()

        # Close previous demo application instance
        subprocess.run(
            ["taskkill", "/F", "/IM", "hospitalitydemo.exe"],
            capture_output=True
        )

        # Start Hospitality using verified method
        subprocess.Popen(
            ["dotnet", "run"],
            cwd=project_dir / "SampleApplication"
        )

        # Wait for login screen
        time.sleep(10)

        # Execute verified UiPath package
        result = subprocess.run(
            [
                r"C:\Program Files\UiPathPlatform\Robot\27.0.208-cloud.26903\UiRobot.exe",
                "execute",
                "--file",
                r"C:\Users\infocreon\Downloads\Datamate_Report_Automation.1.0.2.nupkg"
            ],
            capture_output=True,
            text=True,
            errors="replace"
        )

        if result.returncode != 0:
            raise RuntimeError(
                result.stderr.strip()
                or result.stdout.strip()
                or "UiPath execution failed"
            )

        output_folder = Path(config["output_folder"])

        if not output_folder.is_dir():
            raise RuntimeError("Output folder not found")

        pdfs = [
            p for p in output_folder.glob("BarSalesReport_*.pdf")
            if p.stat().st_mtime >= started_at
            and p.stat().st_size > 0
        ]

        expected_count = int(config["repeat_count"])

        if len(pdfs) != expected_count:
            raise RuntimeError(
                f"Expected {expected_count} PDFs, "
                f"but found {len(pdfs)} new PDFs"
            )

        latest = max(
            pdfs,
            key=lambda p: p.stat().st_mtime
        )

        export_time = datetime.fromtimestamp(
            latest.stat().st_mtime
        ).strftime("%d-%m-%Y %I:%M:%S %p")

        root.after(
            0,
            execution_success,
            export_time,
            len(pdfs)
        )

    except Exception as error:
        root.after(0, execution_failed, str(error))


def run_now():
    global running

    if running:
        return

    cancel_timer()

    running = True

    status.set("Running")
    status_label.config(fg="blue")

    delivery_status.set("Pending")
    delivery_label.config(fg="orange")

    next_run.set("Execution in progress")

    message.config(text="")

    update_buttons()

    threading.Thread(
        target=execute_automation,
        daemon=True
    ).start()


buttons = tk.Frame(root)
buttons.pack(pady=15)

start_button = tk.Button(
    buttons,
    text="Start",
    command=start_schedule,
    width=12
)
start_button.pack(side="left", padx=5)

pause_button = tk.Button(
    buttons,
    text="Pause",
    command=pause_schedule,
    width=12,
    state="disabled"
)
pause_button.pack(side="left", padx=5)

run_button = tk.Button(
    buttons,
    text="Run Now",
    command=run_now,
    width=12
)
run_button.pack(side="left", padx=5)

tk.Label(
    root,
    text="Next Scheduled Run",
    font=("Arial", 11, "bold")
).pack(pady=5)

tk.Label(root, textvariable=next_run).pack()

tk.Label(
    root,
    text="Last Successful Export",
    font=("Arial", 11, "bold")
).pack(pady=5)

tk.Label(root, textvariable=last_export).pack()

tk.Label(
    root,
    text="Delivery Status",
    font=("Arial", 11, "bold")
).pack(pady=5)

delivery_label = tk.Label(
    root,
    textvariable=delivery_status,
    fg="orange"
)
delivery_label.pack()

tk.Label(
    root,
    text="Last Error",
    font=("Arial", 11, "bold")
).pack(pady=5)

tk.Label(
    root,
    textvariable=last_error,
    fg="red",
    wraplength=500
).pack()

root.mainloop()
