interface CycleTimerWidgetProps {
  elapsed: number;
  cycleTime: number;
}

const RADIUS = 58;
const CIRCUMFERENCE = 2 * Math.PI * RADIUS;

const CycleTimerWidget = ({ elapsed, cycleTime }: CycleTimerWidgetProps) => {
  const progress = cycleTime > 0 ? Math.min(elapsed / cycleTime, 1) : 0;
  const offset = CIRCUMFERENCE * (1 - progress);

  return (
    <div className="relative inline-flex items-center justify-center" style={{ width: 148, height: 148 }}>
      <svg width="148" height="148" style={{ transform: 'rotate(-90deg)' }}>
        <circle cx="74" cy="74" r={RADIUS} fill="none" stroke="#2a2f45" strokeWidth="12" />
        <circle
          cx="74"
          cy="74"
          r={RADIUS}
          fill="none"
          stroke="#f59e0b"
          strokeWidth="12"
          strokeDasharray={CIRCUMFERENCE}
          strokeDashoffset={offset}
          strokeLinecap="round"
          style={{ transition: 'stroke-dashoffset 0.5s ease' }}
        />
      </svg>
      <div className="absolute inset-0 flex flex-col items-center justify-center">
        <span className="text-4xl font-bold text-white leading-none">{elapsed}</span>
        <span className="text-sm text-gray-400 mt-1">segundos</span>
      </div>
    </div>
  );
};

export default CycleTimerWidget;
