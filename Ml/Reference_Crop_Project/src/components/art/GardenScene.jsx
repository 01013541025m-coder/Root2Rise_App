const leaf = '#2f7d52'
const leafDeep = '#1d5c3c'
const leafLight = '#8fcea8'
const trunk = '#8a6244'
const petal = '#f0b4c4'
const petalDeep = '#e08b78'
const butter = '#f0d078'
const cream = '#f7f3ea'

export default function GardenScene() {
  return (
    <div className="pointer-events-none fixed inset-0 z-0 overflow-hidden" aria-hidden="true">
      <svg
        className="absolute top-16 left-[max(0px,calc(50%-42rem))] h-80 w-44 sm:w-52"
        viewBox="0 0 220 360"
        fill="none"
      >
        <Tree x="78" y="8" scale="0.82" />
        <Tree x="28" y="78" scale="0.55" />
        <Bush x="150" y="150" />
        <Flower x="36" y="230" color={petal} />
        <Flower x="92" y="248" color={butter} scale="0.75" />
        <Flower x="148" y="236" color={cream} scale="0.85" />
      </svg>
      <svg
        className="absolute top-20 right-[max(0px,calc(50%-42rem))] h-80 w-44 sm:w-56"
        viewBox="0 0 230 360"
        fill="none"
      >
        <Tree x="150" y="4" scale="0.86" />
        <Tree x="196" y="70" scale="0.52" />
        <Bush x="70" y="150" />
        <Flower x="48" y="240" color={petalDeep} />
        <Flower x="108" y="252" color={petal} scale="0.8" />
        <Flower x="168" y="232" color={butter} scale="0.7" />
      </svg>
      <svg
        className="absolute bottom-4 left-1/2 hidden h-24 w-[min(36rem,46vw)] -translate-x-1/2 xl:block"
        viewBox="0 0 560 96"
        fill="none"
      >
        <Flower x="40" y="20" color={petal} scale="0.7" />
        <Flower x="110" y="28" color={butter} scale="0.55" />
        <Flower x="180" y="16" color={cream} scale="0.65" />
        <Flower x="250" y="30" color={petalDeep} scale="0.6" />
        <Flower x="320" y="14" color={petal} scale="0.7" />
        <Flower x="390" y="26" color={butter} scale="0.55" />
        <Flower x="460" y="18" color={cream} scale="0.65" />
        <Flower x="520" y="30" color={petalDeep} scale="0.6" />
      </svg>
    </div>
  )
}

function Tree({ x, y, scale = 1 }) {
  return (
    <g transform={`translate(${x} ${y}) scale(${scale})`}>
      <ellipse cx="0" cy="168" rx="46" ry="8" fill={leafDeep} opacity="0.12" />
      <rect x="-7" y="78" width="14" height="86" rx="5" fill={trunk} />
      <circle cx="-30" cy="78" r="28" fill={leafDeep} />
      <circle cx="32" cy="74" r="26" fill={leaf} />
      <circle cx="0" cy="48" r="40" fill={leaf} />
      <circle cx="12" cy="28" r="18" fill={leafLight} />
      <circle cx="-8" cy="62" r="6" fill={petal} />
      <circle cx="22" cy="70" r="5" fill={butter} />
      <circle cx="-18" cy="84" r="4.5" fill={cream} />
    </g>
  )
}

function Bush({ x, y }) {
  return (
    <g transform={`translate(${x} ${y})`}>
      <ellipse cx="0" cy="36" rx="34" ry="7" fill={leafDeep} opacity="0.12" />
      <circle cx="-16" cy="16" r="18" fill={leafDeep} />
      <circle cx="16" cy="18" r="16" fill={leaf} />
      <circle cx="0" cy="8" r="20" fill={leafLight} />
      <circle cx="-6" cy="12" r="4" fill={petalDeep} />
      <circle cx="10" cy="16" r="3.5" fill={cream} />
    </g>
  )
}

function Flower({ x, y, color, scale = 1 }) {
  return (
    <g transform={`translate(${x} ${y}) scale(${scale})`}>
      <path d="M0 8c1 16 1 28 0 42" stroke={leaf} strokeWidth="2" strokeLinecap="round" />
      <ellipse cx="-10" cy="24" rx="8" ry="3.5" fill={leafLight} transform="rotate(-28 -10 24)" />
      <ellipse cx="0" cy="-2" rx="5" ry="8" fill={color} />
      <ellipse cx="0" cy="-2" rx="5" ry="8" fill={color} transform="rotate(72)" />
      <ellipse cx="0" cy="-2" rx="5" ry="8" fill={color} transform="rotate(144)" />
      <ellipse cx="0" cy="-2" rx="5" ry="8" fill={color} transform="rotate(216)" />
      <ellipse cx="0" cy="-2" rx="5" ry="8" fill={color} transform="rotate(288)" />
      <circle r="3.2" fill={butter} />
    </g>
  )
}
