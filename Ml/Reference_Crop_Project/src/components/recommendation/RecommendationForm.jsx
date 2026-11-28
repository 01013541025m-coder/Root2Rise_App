import { LoaderCircle, RotateCcw } from 'lucide-react'
import { FEATURE_GROUPS, getFeature } from '../../data/features'
import { Button } from '@/components/ui/button'
import { Card, CardFooter } from '@/components/ui/card'
import FeatureField from './FeatureField'

export default function RecommendationForm({
  values,
  errors,
  attempted,
  status,
  handleChange,
  handleBlur,
  handleSubmit,
  clearAll,
  generateValues,
}) {
  const loading = status === 'loading'
  const errorCount = Object.keys(errors).length

  return (
    <form onSubmit={handleSubmit} noValidate aria-busy={loading}>
      <Card className="gap-0 bg-background py-0 shadow-[0_10px_28px_-18px_oklch(0.24_0.05_168/0.35)] ring-border">
        {attempted && errorCount > 0 ? (
          <p className="mx-4 mt-4 rounded-lg border border-destructive/30 bg-destructive/10 px-3 py-2 text-sm text-destructive" role="alert">
            Review the highlighted measurements before requesting a recommendation.
          </p>
        ) : null}

        {FEATURE_GROUPS.map((group) => (
          <section key={group.id} aria-labelledby={`group-${group.id}`}>
            <header className="border-b px-4 py-3">
              <h2 id={`group-${group.id}`} className="text-sm font-medium">
                {group.title}
              </h2>
            </header>
            <div className="grid gap-4 p-4 sm:grid-cols-2">
              {group.keys.map((key) => (
                <FeatureField
                  key={key}
                  feature={getFeature(key)}
                  value={values[key]}
                  error={errors[key]}
                  disabled={loading}
                  onChange={handleChange}
                  onBlur={handleBlur}
                />
              ))}
            </div>
          </section>
        ))}
        <CardFooter className="justify-between gap-2 bg-background">
          <Button type="button" variant="secondary" onClick={generateValues} disabled={loading}>
            Generate values
          </Button>
          <div className="flex flex-wrap justify-end gap-2">
            <Button type="button" variant="secondary" onClick={clearAll} disabled={loading}>
              <RotateCcw data-icon="inline-start" />
              Clear all
            </Button>
            <Button type="submit" disabled={loading}>
              {loading ? <LoaderCircle className="animate-spin" data-icon="inline-start" /> : null}
              {loading ? 'Contacting prediction service…' : 'Get recommendation'}
            </Button>
          </div>
        </CardFooter>
      </Card>
    </form>
  )
}
