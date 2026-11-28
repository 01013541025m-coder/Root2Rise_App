import { useId } from 'react'

export default function CropArtwork({ motif = 'grain', palette, label, className = '' }) {
  const gradientId = `sky-${useId().replace(/:/g, '')}`

  return (
    <svg viewBox="0 0 360 220" role="img" aria-label={label} className={className}>
      <defs>
        <linearGradient id={gradientId} x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stopColor={palette.sky} />
          <stop offset="100%" stopColor={palette.mist} />
        </linearGradient>
      </defs>
      <rect width="360" height="220" fill={`url(#${gradientId})`} />
      <circle cx="300" cy="42" r="16" fill={palette.accent} opacity="0.9" />
      <circle cx="300" cy="42" r="28" fill={palette.accent} opacity="0.16" />
      <ellipse cx="78" cy="168" rx="40" ry="8" fill={palette.leaf} opacity="0.08" />
      <Motif motif={motif} palette={palette} />
      <ellipse cx="180" cy="196" rx="128" ry="16" fill={palette.soil} />
      <ellipse cx="180" cy="192" rx="90" ry="8" fill="#F6F1E7" opacity="0.3" />
    </svg>
  )
}

function Motif({ motif, palette }) {
  switch (motif) {
    case 'ear':
      return <Ear palette={palette} />
    case 'pod':
      return <Pod palette={palette} />
    case 'orchard':
      return <Orchard palette={palette} />
    case 'vine':
      return <Vine palette={palette} />
    case 'palm':
      return <Palm palette={palette} />
    case 'boll':
      return <Boll palette={palette} />
    case 'shrub':
      return <Shrub palette={palette} />
    default:
      return <Grain palette={palette} />
  }
}

function Grain({ palette }) {
  return (
    <g>
      <path d="M128 204c2-46-6-74 6-108" stroke={palette.leaf} strokeWidth="3" fill="none" strokeLinecap="round" />
      <path d="M180 208c2-58 6-90 2-128" stroke={palette.leaf} strokeWidth="3.4" fill="none" strokeLinecap="round" />
      <path d="M230 204c8-42 18-68 8-102" stroke={palette.leaf} strokeWidth="3" fill="none" strokeLinecap="round" />
      <ellipse cx="136" cy="90" rx="6" ry="15" fill={palette.accent} />
      <ellipse cx="184" cy="72" rx="7" ry="18" fill={palette.accent} />
      <ellipse cx="238" cy="98" rx="6" ry="14" fill={palette.detail} />
      <path d="M176 146c-26-4-32 16-6 16z" fill={palette.leaf} />
      <path d="M186 124c28-6 32 14 4 16z" fill={palette.leaf} />
    </g>
  )
}

function Ear({ palette }) {
  return (
    <g>
      <path d="M156 208c-4-62 8-104 20-142" stroke={palette.leaf} strokeWidth="5" fill="none" strokeLinecap="round" />
      <path d="M176 146c34 6 46 32 14 38z" fill={palette.leaf} />
      <path d="M162 168c-32 2-36 26-8 26z" fill={palette.leaf} />
      <g transform="rotate(16 214 112)">
        <rect x="198" y="78" width="26" height="64" rx="13" fill={palette.accent} />
        <path d="M211 70c16 8 18 24 4 32-2-12-2-22-4-32z" fill={palette.detail} />
      </g>
    </g>
  )
}

function Pod({ palette }) {
  return (
    <g>
      <ellipse cx="180" cy="150" rx="54" ry="36" fill={palette.leaf} />
      <ellipse cx="132" cy="158" rx="28" ry="20" fill={palette.leaf} opacity="0.85" />
      <ellipse cx="226" cy="156" rx="30" ry="22" fill={palette.leaf} opacity="0.9" />
      <ellipse cx="154" cy="168" rx="8" ry="16" fill={palette.accent} transform="rotate(-24 154 168)" />
      <ellipse cx="186" cy="174" rx="8" ry="16" fill={palette.detail} transform="rotate(12 186 174)" />
      <ellipse cx="216" cy="166" rx="8" ry="15" fill={palette.accent} transform="rotate(28 216 166)" />
    </g>
  )
}

function Orchard({ palette }) {
  return (
    <g>
      <rect x="170" y="132" width="14" height="68" rx="6" fill="#8C6A45" />
      <circle cx="176" cy="112" r="42" fill={palette.leaf} />
      <circle cx="150" cy="124" r="24" fill={palette.leaf} opacity="0.9" />
      <circle cx="206" cy="122" r="26" fill={palette.leaf} opacity="0.92" />
      <circle cx="160" cy="104" r="8" fill={palette.accent} />
      <circle cx="190" cy="96" r="9" fill={palette.detail} />
      <circle cx="204" cy="118" r="7" fill={palette.accent} />
    </g>
  )
}

function Vine({ palette }) {
  return (
    <g>
      <path
        d="M70 190c30-20 40-58 78-62 34-4 42 24 74 18 28-6 40-36 78-28"
        stroke={palette.leaf}
        strokeWidth="4"
        fill="none"
        strokeLinecap="round"
      />
      <ellipse cx="132" cy="112" rx="16" ry="8" fill={palette.leaf} transform="rotate(-20 132 112)" />
      <ellipse cx="214" cy="128" rx="16" ry="8" fill={palette.leaf} transform="rotate(24 214 128)" />
      <circle cx="168" cy="156" r="16" fill={palette.accent} />
      <circle cx="196" cy="168" r="12" fill={palette.detail} />
      <circle cx="150" cy="172" r="11" fill={palette.accent} />
      <path d="M160 150c10 6 16 6 22 0" stroke="#F6F1E7" strokeWidth="2" fill="none" opacity="0.7" />
    </g>
  )
}

function Palm({ palette }) {
  return (
    <g>
      <path d="M176 204c8-36 4-78 18-118" stroke="#8C6A45" strokeWidth="8" fill="none" strokeLinecap="round" />
      <path d="M190 92c-48-8-70 16-78 28 28-6 52-8 78-6z" fill={palette.leaf} />
      <path d="M196 88c46-18 74 6 84 20-30-2-56 0-84 4z" fill={palette.leaf} />
      <path d="M194 84c-8-40 20-62 36-58-16 16-24 36-20 58z" fill={palette.leaf} />
      <path d="M188 96c-6 24 18 40 34 28-16-6-26-16-28-28z" fill={palette.leaf} />
      <circle cx="214" cy="118" r="10" fill={palette.accent} />
      <circle cx="198" cy="128" r="8" fill={palette.detail} />
    </g>
  )
}

function Boll({ palette }) {
  return (
    <g>
      <path d="M150 206c-2-48 8-78 2-110" stroke={palette.leaf} strokeWidth="3" fill="none" strokeLinecap="round" />
      <path d="M210 206c4-52-6-86 4-120" stroke={palette.leaf} strokeWidth="3" fill="none" strokeLinecap="round" />
      <circle cx="148" cy="92" r="16" fill={palette.accent} stroke={palette.leaf} strokeWidth="3" />
      <circle cx="214" cy="84" r="18" fill={palette.accent} stroke={palette.leaf} strokeWidth="3" />
      <path d="M148 76c8 6 12 6 18 0" stroke={palette.leaf} strokeWidth="2" fill="none" />
      <path d="M210 66c8 6 14 6 20 0" stroke={palette.leaf} strokeWidth="2" fill="none" />
      <path d="M146 150c-22-2-26 16-4 16z" fill={palette.leaf} />
      <path d="M214 142c24-4 28 14 4 16z" fill={palette.leaf} />
    </g>
  )
}

function Shrub({ palette }) {
  return (
    <g>
      <ellipse cx="180" cy="146" rx="62" ry="40" fill={palette.leaf} />
      <ellipse cx="138" cy="154" rx="28" ry="22" fill={palette.leaf} />
      <ellipse cx="222" cy="150" rx="30" ry="24" fill="#1B4332" />
      <circle cx="156" cy="136" r="6" fill={palette.accent} />
      <circle cx="182" cy="128" r="6" fill={palette.detail} />
      <circle cx="206" cy="140" r="5" fill={palette.accent} />
      <circle cx="170" cy="156" r="5" fill={palette.accent} />
      <circle cx="198" cy="160" r="4" fill={palette.detail} />
    </g>
  )
}
