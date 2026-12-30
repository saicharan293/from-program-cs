
import React from 'react';
import './Loader.css';

export default function Loader({
  size = 'lg',
  speed = 'normal',
  theme = 'aurora',
  label = 'Please wait...',
  fullScreen = false,
}) {
  const sizes = {
    sm: 65,
    md: 90,
    lg: 125,
    xl: 155,
  };

  const colors = {
    aurora: ['#818cf8', '#d946ef', '#22d3ee'],
    amber: ['#fbbf24', '#f97316', '#fde68a'],
    emerald: ['#34d399', '#0d9488', '#a7f3d0'],
    minimal: ['#ffffff', '#94a3b8', '#cbd5e1'],
  };

  const duration = {
    slow: '4s',
    normal: '2.5s',
    fast: '1.2s',
  };

  const color = colors[theme] || colors.aurora;

  const loader = (
    <div
      className="premium-loader"
      role="status"
      aria-label={label}
      style={{
        '--primary': color[0],
        '--secondary': color[1],
        '--accent': color[2],
        '--speed': duration[speed] || duration.normal,
        '--loader-size': `${sizes[size] || 90}px`,
      }}
    >
      <div className="loader-stage">

        <div className="loader-glow" />

        <div className="loader-ring ring-one">
          <span className="loader-dot dot-one" />
        </div>

        <div className="loader-ring ring-two">
          <span className="loader-dot dot-two" />
        </div>

        <div className="loader-ring ring-three" />

        <div className="loader-core">
          <div className="core-inner">
            <span />
          </div>
        </div>

        <div className="loader-particles">
          {Array.from({ length: 8 }).map((_, i) => (
            <span
              key={i}
              style={{
                '--i': i,
              }}
            />
          ))}
        </div>

      </div>

      {label && (
        <div className="loader-caption">
          <span>{label}</span>
          <div className="loader-progress">
            <i />
          </div>
        </div>
      )}
    </div>
  );

  if (!fullScreen) return loader;

  return (
    <div className="global-loader-overlay">
      {loader}
    </div>
  );
}
