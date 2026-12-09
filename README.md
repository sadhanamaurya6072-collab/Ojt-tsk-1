# Ojt-tsk-1
project Link 
https://onlyforedquest.netlify.app
namzmxmckfkfkxkjdncncn, bzbmmsmd
Core Features & Architecture
1. **Simulated Real-Time Telemetry Engine**:
   - Create a client-side streaming engine (using `setInterval` / event emitter) that updates every 1–2 seconds for 5 industrial assets (e.g., CNC Spindle #1, Hydraulic Press #2, HVAC Chiller #3, Conveyor Motor #4, Turbine Compressor #5).
   - Track 4 key metrics per machine: Temperature (°C), Vibration (mm/s), Pressure (PSI), and Power Draw (kW), plus a calculated Health Score (0–100%) and Remaining Useful Life (RUL in hours/days).
   - Include a "Simulate Fault / Spike" control to trigger a live anomaly on any machine and watch the dashboard react immediately.

2. **Predictive Analytics & Anomaly Detection**:
   - Compute rolling averages, rate-of-change trends, and threshold breaches (Warning vs. Critical).
   - Display a predicted failure window (RUL) and recommended maintenance action for any degraded machine.

3. **Real-Time Alert System**:
   - Live Alert Feed panel showing timestamped Warning and Critical alerts with machine name, failing sensor, measured value vs. threshold, and "Acknowledge" / "Resolve" actions.
   - Pop-up toast notifications for new Critical alerts, plus a toggleable browser audio chime.
   - Alert severity filter (All, Critical, Warning, Acknowledged).

4. **Dashboard UI & Layout**:
   - Dark industrial control-room theme (slate/zinc background, emerald/amber/red status badges, high-contrast typography).
   - Top KPI summary bar: Total Assets, Healthy Count, Active Warnings, Critical Alerts, Average Fleet Health.
   - Fleet Overview grid of machine cards showing live sparklines, health score, and status.
   - Detailed Asset View (when clicking a machine) with live multi-line Recharts telemetry graphs, threshold reference lines, and editable alert threshold sliders.
   - Live/Pause stream toggle and Export Alerts to CSV button.

### Git & Delivery Requirements
- Structure the code cleanly at the repository root (`package.json`, `src/components/`, `src/hooks/`, `src/types/`, `src/utils/`).
- Create a `.gitignore` file ignoring `node_modules/`, `dist/`, and `.env`.
- Create a `README.md` with setup and run instructions.
- Install all dependencies and run the build/dev server to verify there are zero TypeScript or runtime errors.
- Once verified, stage and commit
