import { type Service } from '../lib/graphql'

// Calculate total duration for selected services
export const calculateTotalServiceDuration = (
  services: Service[],
  selectedServiceIds: number[]
): number => {
  if (!services || services.length === 0 || selectedServiceIds.length === 0) {
    return 0
  }

  const selectedServices = services.filter(service =>
    selectedServiceIds.includes(service.id)
  )

  return selectedServices.reduce((total, service) => {
    return total + (service.durationInMinutes || 0) // Default to 0 if duration is not set
  }, 0)
}

// Helper function to format duration for display
export const formatDuration = (minutes: number): string => {
  if (minutes === 0) return 'Ingen ydelser valgt'

  const hours = Math.floor(minutes / 60)
  const remainingMinutes = minutes % 60

  if (hours > 0 && remainingMinutes > 0) {
    return `${hours}t ${remainingMinutes}min`
  } else if (hours > 0) {
    return `${hours}t`
  } else {
    return `${remainingMinutes}min`
  }
}
