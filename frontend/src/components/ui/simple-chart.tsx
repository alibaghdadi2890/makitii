interface SimpleBarChartProps {
  data: { label: string; value: number; color?: string }[];
  height?: number;
  className?: string;
}

export function SimpleBarChart({ data, height = 200, className = '' }: SimpleBarChartProps) {
  const maxValue = Math.max(...data.map(d => d.value));
  
  return (
    <div className={`${className}`} style={{ height }}>
      <div className="flex items-end justify-between h-full space-x-2">
        {data.map((item, index) => (
          <div key={index} className="flex flex-col items-center flex-1">
            <div
              className={`w-full rounded-t transition-all duration-300 ${
                item.color || 'bg-blue-500'
              }`}
              style={{
                height: `${(item.value / maxValue) * 80}%`,
                minHeight: '4px',
              }}
              title={`${item.label}: ${item.value}`}
            />
            <div className="text-xs text-gray-600 mt-2 text-center truncate w-full">
              {item.label}
            </div>
            <div className="text-xs font-medium text-gray-900">
              {item.value}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

interface SimpleLineChartProps {
  data: { label: string; value: number }[];
  height?: number;
  className?: string;
  color?: string;
}

export function SimpleLineChart({ 
  data, 
  height = 200, 
  className = '', 
  color = 'stroke-blue-500' 
}: SimpleLineChartProps) {
  if (data.length === 0) return null;

  const maxValue = Math.max(...data.map(d => d.value));
  const minValue = Math.min(...data.map(d => d.value));
  const range = maxValue - minValue || 1;

  const points = data.map((item, index) => {
    const x = (index / (data.length - 1)) * 100;
    const y = 100 - ((item.value - minValue) / range) * 80;
    return `${x},${y}`;
  }).join(' ');

  return (
    <div className={`${className}`} style={{ height }}>
      <svg width="100%" height="100%" viewBox="0 0 100 100" preserveAspectRatio="none">
        <polyline
          fill="none"
          strokeWidth="2"
          className={color}
          points={points}
        />
        {data.map((item, index) => {
          const x = (index / (data.length - 1)) * 100;
          const y = 100 - ((item.value - minValue) / range) * 80;
          return (
            <circle
              key={index}
              cx={x}
              cy={y}
              r="2"
              className={color.replace('stroke-', 'fill-')}
            />
          );
        })}
      </svg>
      <div className="flex justify-between mt-2">
        {data.map((item, index) => (
          <div key={index} className="text-xs text-gray-600 text-center">
            {item.label}
          </div>
        ))}
      </div>
    </div>
  );
}

interface SimplePieChartProps {
  data: { label: string; value: number; color?: string }[];
  size?: number;
  className?: string;
}

export function SimplePieChart({ data, size = 150, className = '' }: SimplePieChartProps) {
  const total = data.reduce((sum, item) => sum + item.value, 0);
  
  if (total === 0) return null;

  let currentAngle = 0;
  const radius = size / 2 - 10;
  const centerX = size / 2;
  const centerY = size / 2;

  const colors = [
    'fill-blue-500',
    'fill-green-500', 
    'fill-yellow-500',
    'fill-red-500',
    'fill-purple-500',
    'fill-indigo-500',
  ];

  return (
    <div className={`${className}`}>
      <svg width={size} height={size}>
        {data.map((item, index) => {
          const percentage = (item.value / total) * 100;
          const angle = (item.value / total) * 360;
          
          const startAngle = currentAngle;
          const endAngle = currentAngle + angle;
          currentAngle += angle;

          const startAngleRad = (startAngle - 90) * (Math.PI / 180);
          const endAngleRad = (endAngle - 90) * (Math.PI / 180);

          const x1 = centerX + radius * Math.cos(startAngleRad);
          const y1 = centerY + radius * Math.sin(startAngleRad);
          const x2 = centerX + radius * Math.cos(endAngleRad);
          const y2 = centerY + radius * Math.sin(endAngleRad);

          const largeArcFlag = angle > 180 ? 1 : 0;

          const pathData = [
            `M ${centerX} ${centerY}`,
            `L ${x1} ${y1}`,
            `A ${radius} ${radius} 0 ${largeArcFlag} 1 ${x2} ${y2}`,
            'Z'
          ].join(' ');

          return (
            <path
              key={index}
              d={pathData}
              className={item.color || colors[index % colors.length]}
              title={`${item.label}: ${percentage.toFixed(1)}%`}
            />
          );
        })}
      </svg>
      
      {/* Legend */}
      <div className="mt-4 space-y-1">
        {data.map((item, index) => (
          <div key={index} className="flex items-center space-x-2 text-xs">
            <div 
              className={`w-3 h-3 rounded ${item.color || colors[index % colors.length]}`}
            />
            <span className="text-gray-700">{item.label}</span>
            <span className="text-gray-500">({((item.value / total) * 100).toFixed(1)}%)</span>
          </div>
        ))}
      </div>
    </div>
  );
}