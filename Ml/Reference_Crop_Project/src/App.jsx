import { TooltipProvider } from '@/components/ui/tooltip'
import RecommendationPage from './pages/RecommendationPage'

export default function App() {
  return (
    <TooltipProvider>
      <RecommendationPage />
    </TooltipProvider>
  )
}
