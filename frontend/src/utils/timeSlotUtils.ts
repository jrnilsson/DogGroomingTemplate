import dayjs from 'dayjs'
import { type TimeSlot } from '../lib/graphql'

// Helper function to check if a time slot is available (not booked by non-cancelled appointment)
const isTimeSlotAvailable = (slot: TimeSlot): boolean => {
  if (!slot.appointments || slot.appointments.length === 0) {
    return true // No bookings, so it's available
  }

  // Check if all linked appointments are cancelled
  return slot.appointments.every(appointment => appointment.isCancelled)
}

// Helper function to add minutes to a time string (HH:mm:ss format)
const addMinutesToTime = (timeString: string, minutesToAdd: number): string => {
  return dayjs(`2000-01-01 ${timeString}`, 'YYYY-MM-DD HH:mm:ss')
    .add(minutesToAdd, 'minute')
    .format('HH:mm:ss')
}

// Get all available dates from time slots
export const getAvailableDates = (timeSlots: TimeSlot[]): string[] => {
  if (!timeSlots || timeSlots.length === 0) return []

  const availableSlots = timeSlots.filter(slot =>
    slot.isEnabled && isTimeSlotAvailable(slot)
  )

  const dates = [...new Set(availableSlots.map(slot => slot.date))]
  return dates.sort()
}

// Get available time slots for a specific date
export const getTimeSlotsForDate = (timeSlots: TimeSlot[], date: string | null): TimeSlot[] => {
  if (!timeSlots || timeSlots.length === 0 || !date) return []

  return timeSlots
    .filter(slot =>
      slot.date === date &&
      slot.isEnabled &&
      isTimeSlotAvailable(slot)
    )
    .sort((a, b) => a.startTime.localeCompare(b.startTime))
}


export const findConsecutiveAvailableSlots = (
  timeSlots: TimeSlot[],
  selectedDate: string | null,
  startSlotId: number,
  requiredDurationMinutes: number,
  slotDurationMinutes: number = 30
): TimeSlot[] => {
  if (!timeSlots || timeSlots.length === 0 || !selectedDate || requiredDurationMinutes === 0) {
    return []
  }

  // Get all available slots for the selected date, sorted by start time
  const availableSlotsForDate = getTimeSlotsForDate(timeSlots, selectedDate)

  // Find the start slot
  const startSlotIndex = availableSlotsForDate.findIndex(slot => slot.id === startSlotId)
  if (startSlotIndex === -1) {
    return []
  }

  // Calculate how many slots we need based on duration
  const requiredSlots = Math.ceil(requiredDurationMinutes / slotDurationMinutes)

  // Check if we have enough consecutive slots
  const consecutiveSlots: TimeSlot[] = []

  for (let i = 0; i < requiredSlots; i++) {
    const currentSlotIndex = startSlotIndex + i

    // Check if we have more slots available
    if (currentSlotIndex >= availableSlotsForDate.length) {
      return [] // Not enough slots available
    }

    const currentSlot = availableSlotsForDate[currentSlotIndex]
    const expectedStartTime = addMinutesToTime(availableSlotsForDate[startSlotIndex].startTime, i * slotDurationMinutes)

    // Check if the current slot starts at the expected time (consecutive)
    if (currentSlot.startTime !== expectedStartTime) {
      return [] // Slots are not consecutive
    }

    consecutiveSlots.push(currentSlot)
  }

  return consecutiveSlots
}

// Check if selected start time has enough consecutive slots
export const hasEnoughConsecutiveSlots = (
  timeSlots: TimeSlot[],
  selectedDate: string,
  startSlotId: number | null,
  requiredDurationMinutes: number,
  slotDurationMinutes: number = 30
): boolean => {
  if (!startSlotId || requiredDurationMinutes === 0) {
    return true // No validation needed if no selection or no duration
  }

  const consecutiveSlots = findConsecutiveAvailableSlots(
    timeSlots,
    selectedDate,
    startSlotId,
    requiredDurationMinutes,
    slotDurationMinutes
  )
  return consecutiveSlots.length > 0
}

// Get the slots that would be booked
export const getRequiredTimeSlots = (
  timeSlots: TimeSlot[],
  selectedDate: string,
  startSlotId: number | null,
  requiredDurationMinutes: number,
  slotDurationMinutes: number = 30
): TimeSlot[] => {
  if (!startSlotId || requiredDurationMinutes === 0) {
    return []
  }

  return findConsecutiveAvailableSlots(
    timeSlots,
    selectedDate,
    startSlotId,
    requiredDurationMinutes,
    slotDurationMinutes
  )
}
