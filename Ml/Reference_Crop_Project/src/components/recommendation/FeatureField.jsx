import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { Tooltip, TooltipContent, TooltipTrigger } from '@/components/ui/tooltip'

export default function FeatureField({ feature, value, error, onChange, onBlur, disabled }) {
  const id = `feature-${feature.key}`
  const errorId = `${id}-error`
  const hintId = `${id}-hint`

  return (
    <div className="grid gap-2">
      <Tooltip>
        <TooltipTrigger asChild>
          <Label htmlFor={id} className="w-fit">
            {feature.label}
            <span className="font-normal text-muted-foreground">({feature.symbol})</span>
          </Label>
        </TooltipTrigger>
        <TooltipContent>{feature.hint}</TooltipContent>
      </Tooltip>
      <p id={hintId} className="sr-only">
        {feature.hint}
      </p>
      <Input
        id={id}
        name={feature.key}
        type="text"
        inputMode="decimal"
        autoComplete="off"
        spellCheck="false"
        placeholder={feature.placeholder}
        value={value}
        disabled={disabled}
        aria-invalid={Boolean(error)}
        aria-describedby={error ? `${hintId} ${errorId}` : hintId}
        onChange={(event) => onChange(feature.key, event.target.value)}
        onBlur={(event) => onBlur(feature.key, event.target.value)}
        onWheel={(event) => event.currentTarget.blur()}
        className="tabular-nums"
      />
      {error ? (
        <p id={errorId} role="alert" className="text-sm text-destructive">
          {error}
        </p>
      ) : null}
    </div>
  )
}
