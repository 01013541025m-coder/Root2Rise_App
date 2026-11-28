import { useEffect, useRef, useState } from 'react'
import { ClipboardList, Expand, FlaskConical, ShieldCheck, Shrink, Sprout, Users } from 'lucide-react'
import { Button } from '@/components/ui/button'

const STEPS = [
  {
    icon: ClipboardList,
    title: 'Enter the measurements',
    body: 'Add nitrogen, phosphorus, potassium, temperature, humidity, pH, and rainfall.',
  },
  {
    icon: ShieldCheck,
    title: 'Check the ranges',
    body: 'The form accepts a value only when it sits inside that measurement’s allowed range.',
  },
  {
    icon: FlaskConical,
    title: 'Ask the model',
    body: 'Flask sends the seven readings to a Random Forest trained on 22 real crops.',
  },
  {
    icon: Sprout,
    title: 'Read the crop',
    body: 'The page shows the crop the model returned, along with the measurements you sent.',
  },
]

const TEAM_NAME = 'Grove Lab'

const TEAM = [
  { name: 'Lina Haddad', role: 'Project lead', shirt: '#2f7d52', hair: '#3a2a22', skin: '#f0c7a8' },
  { name: 'Omar Faris', role: 'Model training', shirt: '#1d5c3c', hair: '#1c1a17', skin: '#e0b08a' },
  { name: 'Maya Chen', role: 'Interface', shirt: '#8a6244', hair: '#4a3028', skin: '#f3d2b5' },
  { name: 'Yusuf Rahman', role: 'Prediction service', shirt: '#3e9464', hair: '#241c18', skin: '#c9885c' },
  { name: 'Sara Nasser', role: 'Dataset', shirt: '#e08b78', hair: '#2a211c', skin: '#f6d7c3' },
  { name: 'Elias Berg', role: 'Testing', shirt: '#6d4c34', hair: '#c4a078', skin: '#f0c9a0' },
  { name: 'Noor Alami', role: 'Visual design', shirt: '#f0b4c4', hair: '#1d5c3c', skin: '#e8b48a' },
  { name: 'Jonas Keller', role: 'Documentation', shirt: '#2f7d52', hair: '#5c4030', skin: '#f7dcc4' },
  { name: 'Hana Idris', role: 'Research', shirt: '#8fcea8', hair: '#2c241e', skin: '#d9a37a' },
]

export default function AboutDialog({ open, onClose }) {
  const dialogRef = useRef(null)
  const [expanded, setExpanded] = useState(false)

  useEffect(() => {
    const dialog = dialogRef.current
    if (!dialog) return
    if (open && !dialog.open) dialog.showModal()
    if (!open && dialog.open) dialog.close()
  }, [open])

  useEffect(() => {
    if (!open) setExpanded(false)
  }, [open])

  return (
    <dialog
      ref={dialogRef}
      aria-labelledby="about-title"
      style={
        expanded
          ? {
              width: '100vw',
              height: '100dvh',
              maxWidth: '100vw',
              maxHeight: '100dvh',
              borderRadius: 0,
            }
          : {
              width: 'min(40rem, calc(100vw - 2rem))',
              height: 'min(750px, calc(100dvh - 2rem))',
              maxWidth: 'min(40rem, calc(100vw - 2rem))',
              maxHeight: 'min(750px, calc(100dvh - 2rem))',
              borderRadius: '0.75rem',
            }
      }
      className={`fixed inset-0 m-auto overflow-y-auto border-0 bg-card p-0 text-foreground [scrollbar-width:none] [-ms-overflow-style:none] [&::-webkit-scrollbar]:hidden transition-[width,height,max-width,max-height,border-radius] duration-[400ms] ease-[cubic-bezier(0.77,0,0.175,1)] backdrop:bg-foreground/20 ${
        expanded ? '' : 'ring-1 ring-foreground/10'
      }`}
      onClose={onClose}
      onClick={(event) => {
        if (event.target === event.currentTarget) onClose()
      }}
    >
      <header className="sticky top-0 z-10 flex items-center justify-between gap-3 border-b bg-card px-4 py-3">
        <h2 id="about-title" className="text-lg font-semibold tracking-tight">
          About this project
        </h2>
        <Button
          type="button"
          variant="secondary"
          size="icon"
          aria-label={expanded ? 'Shrink to popup' : 'Expand to full screen'}
          onClick={() => setExpanded((value) => !value)}
        >
          {expanded ? <Shrink /> : <Expand />}
        </Button>
      </header>

      <div className={`grid gap-6 px-4 py-4 ${expanded ? 'mx-auto w-full max-w-3xl' : ''}`}>
        <AboutHero />
        <div className="grid gap-3 text-sm leading-relaxed text-muted-foreground">
          <p>Smart Crop Recommendation System suggests a crop from seven soil and weather measurements.</p>
          <p>
            The browser does not invent a crop. If the prediction service is unavailable, the page tells you
            instead of guessing.
          </p>
        </div>

        <section aria-labelledby="about-steps">
          <h3 id="about-steps" className="text-sm font-semibold text-foreground">
            How it works
          </h3>
          <ol className="mt-3 grid gap-3">
            {STEPS.map((step, index) => (
              <li key={step.title} className="flex gap-3 rounded-lg bg-background p-3">
                <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-secondary text-secondary-foreground">
                  <step.icon className="size-4" aria-hidden="true" />
                </span>
                <div className="min-w-0">
                  <p className="text-sm font-medium text-foreground">
                    <span className="mr-2 tabular-nums text-muted-foreground">{index + 1}</span>
                    {step.title}
                  </p>
                  <p className="mt-1 text-sm leading-relaxed text-muted-foreground">{step.body}</p>
                </div>
              </li>
            ))}
          </ol>
        </section>

        <section aria-labelledby="about-team">
          <div className="flex items-center gap-2">
            <Users className="size-4 text-foreground" aria-hidden="true" />
            <h3 id="about-team" className="text-sm font-semibold text-foreground">
              {TEAM_NAME}
            </h3>
          </div>
          <p className="mt-1 text-sm text-muted-foreground">The nine people building this project.</p>
          <ul className="mt-3 grid gap-2 sm:grid-cols-2">
            {TEAM.map((member) => (
              <li key={member.name} className="flex items-center gap-3 rounded-lg bg-background p-2">
                <Portrait member={member} />
                <div className="min-w-0">
                  <p className="truncate text-sm font-medium text-foreground">{member.name}</p>
                  <p className="truncate text-xs text-muted-foreground">{member.role}</p>
                </div>
              </li>
            ))}
          </ul>
        </section>
      </div>

      {expanded ? null : (
        <div className="sticky bottom-0 flex justify-end border-t bg-card px-4 py-3">
          <Button type="button" onClick={onClose}>
            Close
          </Button>
        </div>
      )}
    </dialog>
  )
}

function AboutHero() {
  return (
    <svg viewBox="0 0 800 320" className="h-52 w-full rounded-lg" aria-hidden="true">
      <defs>
        <linearGradient id="about-sky" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stopColor="#e5f6ee" />
          <stop offset="100%" stopColor="#f8fcf9" />
        </linearGradient>
      </defs>
      <rect width="800" height="320" fill="url(#about-sky)" />
      <circle cx="640" cy="68" r="34" fill="#f0d078" opacity="0.28" />
      <circle cx="640" cy="68" r="20" fill="#f3d078" />
      <ellipse cx="150" cy="78" rx="46" ry="16" fill="#ffffff" opacity="0.7" />
      <ellipse cx="188" cy="74" rx="28" ry="12" fill="#ffffff" opacity="0.8" />
      <ellipse cx="430" cy="96" rx="36" ry="12" fill="#ffffff" opacity="0.55" />
      <path d="M0 214c90-48 170-20 270-40 110-22 180 24 300 6 80-12 150-28 230-8v148H0Z" fill="#c5e3d2" />
      <path d="M0 250c120-36 210-8 330-24 130-18 200 16 310 2 70-8 120-6 160 8v84H0Z" fill="#d7eadc" />
      <HeroTree x={168} y={268} scale={1.15} />
      <HeroTree x={560} y={276} scale={0.92} />
      <HeroBush x={360} y={268} />
      <HeroCrop x={250} y={286} />
      <HeroCrop x={292} y={292} />
      <HeroCrop x={334} y={284} />
      <HeroFlower x={430} y={250} color="#f0b4c4" />
      <HeroFlower x={478} y={262} color="#fff6ea" scale={0.85} />
      <HeroFlower x={620} y={268} color="#f3d078" scale={0.9} />
      <HeroFlower x={90} y={272} color="#e08b78" scale={0.8} />
    </svg>
  )
}

function HeroTree({ x, y, scale = 1 }) {
  return (
    <g transform={`translate(${x} ${y}) scale(${scale})`}>
      <ellipse cx="4" cy="16" rx="58" ry="8" fill="#1d5c3c" opacity="0.12" />
      <path d="M-7 4c2-28 1-62-1-96 7 3 11 34 13 64 1 12 0 22-2 32H-7Z" fill="#8a6244" />
      <path d="M-1 -8c1-20 1-44 0-64" stroke="#c4a078" strokeWidth="3" fill="none" strokeLinecap="round" />
      <path d="M-2 -34c-18-4-32 2-46-12" stroke="#6d4c34" strokeWidth="4" fill="none" strokeLinecap="round" />
      <path
        d="M-78-24c-4-40 24-74 62-66 14-28 56-34 76-8 30-14 66 8 60 40 24 14 20 46-8 58-14 24-60 30-90 12-34 14-70 2-86-14-8-6-14-16-14-22z"
        fill="#1d5c3c"
      />
      <path
        d="M-56-4c-2-32 18-56 48-52 10-22 46-26 62-4 24-6 48 14 40 34 14 14 6 36-14 42-16 18-52 18-74 4-28 10-54-2-62-16z"
        fill="#2f7d52"
      />
      <path d="M-22-42c8-24 40-36 60-22 12-14 36-10 44 6 6 4 16 14 10 24-16 4-30-4-44 0-16 8-36 6-50-4-8-2-16-2-20-4z" fill="#3e9464" />
      <path d="M-4-68c14-16 38-16 46-2 8-6 20-2 22 6-12 4-22 0-34 4-10 4-22 2-30-2-2-2-4-4-4-6z" fill="#b7e0c4" />
      <circle cx="-28" cy="-16" r="5" fill="#f0b4c4" />
      <circle cx="16" cy="-36" r="4.5" fill="#fff6ea" />
      <circle cx="34" cy="-6" r="4" fill="#f3d078" />
    </g>
  )
}

function HeroBush({ x, y }) {
  return (
    <g transform={`translate(${x} ${y})`}>
      <ellipse cx="-18" cy="-4" rx="22" ry="16" fill="#1d5c3c" />
      <ellipse cx="18" cy="-2" rx="20" ry="15" fill="#2f7d52" />
      <ellipse cx="0" cy="-18" rx="24" ry="18" fill="#3e9464" />
      <ellipse cx="6" cy="-28" rx="12" ry="8" fill="#b7e0c4" />
      <circle cx="-8" cy="-12" r="3.5" fill="#e08b78" />
      <circle cx="10" cy="-6" r="3" fill="#fff6ea" />
    </g>
  )
}

function HeroCrop({ x, y }) {
  return (
    <g transform={`translate(${x} ${y})`}>
      <path d="M0 0c1-18 2-32 0-46" stroke="#2f7d52" strokeWidth="2.5" fill="none" strokeLinecap="round" />
      <path d="M0-16c-12-2-16 8-4 10" fill="#3e9464" />
      <path d="M0-28c12-4 16 6 4 10" fill="#1d5c3c" />
      <ellipse cx="0" cy="-46" rx="4" ry="8" fill="#e0ae45" />
    </g>
  )
}

function HeroFlower({ x, y, color, scale = 1 }) {
  return (
    <g transform={`translate(${x} ${y}) scale(${scale})`}>
      <path d="M0 4c2 12 1 24 0 36" stroke="#2f7d52" strokeWidth="2" fill="none" strokeLinecap="round" />
      <path d="M0 22c-12-4-16-12-10-16 4 4 7 8 10 16Z" fill="#9ed6b4" />
      <ellipse cx="0" cy="-8" rx="5" ry="9" fill={color} />
      <ellipse cx="0" cy="-8" rx="5" ry="9" fill={color} transform="rotate(60)" />
      <ellipse cx="0" cy="-8" rx="5" ry="9" fill={color} transform="rotate(120)" />
      <circle r="3" fill="#e0ae45" />
    </g>
  )
}

function Portrait({ member }) {
  return (
    <svg viewBox="0 0 64 64" className="size-11 shrink-0 rounded-full" aria-hidden="true">
      <rect width="64" height="64" fill="#d7eadc" />
      <path d="M8 64c2-16 12-24 24-24s22 8 24 24" fill={member.shirt} />
      <circle cx="32" cy="28" r="12" fill={member.skin} />
      <path d="M20 26c1-12 8-16 12-16s11 4 12 16c-2-6-8-8-12-8s-10 2-12 8z" fill={member.hair} />
      <circle cx="27" cy="28" r="1.3" fill="#2a211c" />
      <circle cx="37" cy="28" r="1.3" fill="#2a211c" />
    </svg>
  )
}
