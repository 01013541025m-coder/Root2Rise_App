import { useEffect, useState } from 'react'
import GardenScene from '../components/art/GardenScene'
import AboutDialog from '../components/recommendation/AboutDialog'
import RecommendationForm from '../components/recommendation/RecommendationForm'
import ResultPanel from '../components/recommendation/ResultPanel'
import { Button } from '@/components/ui/button'
import { Progress } from '@/components/ui/progress'
import { FEATURES } from '../data/features'
import { useCropRecommendation } from '../hooks/useCropRecommendation'

export default function RecommendationPage() {
  const recommendation = useCropRecommendation()
  const progress = Math.round((recommendation.completedCount / FEATURES.length) * 100)
  const showingResult = recommendation.status === 'success' && recommendation.result
  const [aboutOpen, setAboutOpen] = useState(false)

  useEffect(() => {
    document.title = 'Smart Crop Recommendation System'
  }, [])

  return (
    <div className="relative min-h-svh bg-background text-foreground">
      {showingResult ? null : <GardenScene />}
      <div
        className={`sticky top-0 z-30 bg-background/80 pt-[env(safe-area-inset-top)] backdrop-blur-md ${showingResult ? '' : 'border-b'}`}
      >
        {showingResult ? (
          <div className="mx-auto grid max-w-5xl grid-cols-[1fr_auto_1fr] items-center px-4 py-3 sm:px-6">
            <div className="justify-self-start">
              <Button type="button" variant="secondary" onClick={recommendation.prepareAnother}>
                Back
              </Button>
            </div>
            <p className="max-w-[50vw] truncate text-center text-sm font-medium sm:max-w-sm">
              {recommendation.result.cropName}
            </p>
            <div className="justify-self-end">
              <Button type="button" onClick={recommendation.clearAll}>
                New
              </Button>
            </div>
          </div>
        ) : (
          <div className="mx-auto flex max-w-5xl items-center gap-4 px-4 py-3 sm:px-6">
            <p className="shrink-0 text-sm font-medium">Progress</p>
            <Progress
              value={progress}
              aria-label="Form progress"
              aria-valuemin={0}
              aria-valuemax={FEATURES.length}
              aria-valuenow={recommendation.completedCount}
            />
            <p className="shrink-0 text-sm font-medium tabular-nums">
              {recommendation.completedCount} of {FEATURES.length}
            </p>
          </div>
        )}
      </div>

      <main id="main" className={`relative z-10 mx-auto max-w-5xl px-4 sm:px-6 ${showingResult ? 'py-4' : 'py-8'}`}>
        {showingResult ? (
          <ResultPanel
            status={recommendation.status}
            result={recommendation.result}
            errorMessage={recommendation.errorMessage}
            errorCode={recommendation.errorCode}
          />
        ) : (
          <>
            <div className="mb-6 flex items-center justify-between gap-3">
              <h1 className="text-2xl font-semibold tracking-tight">Crop recommendation</h1>
              <Button type="button" variant="secondary" onClick={() => setAboutOpen(true)}>
                About
              </Button>
            </div>
            <RecommendationForm {...recommendation} />
            <AboutDialog open={aboutOpen} onClose={() => setAboutOpen(false)} />
            {recommendation.status === 'error' ? (
              <div className="mt-6">
                <ResultPanel
                  status={recommendation.status}
                  result={recommendation.result}
                  errorMessage={recommendation.errorMessage}
                  errorCode={recommendation.errorCode}
                />
              </div>
            ) : null}
          </>
        )}
      </main>
    </div>
  )
}
