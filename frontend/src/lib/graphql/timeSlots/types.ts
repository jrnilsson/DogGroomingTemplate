import type { Appointment } from "../appointments"

// Timeslot-related interfaces
export interface TimeSlot {
  id: number
  date: string
  startTime: string
  endTime: string
  isEnabled: boolean
  appointments: Appointment[]
}

// Input types for mutations
export interface TimeSlotInput {
  date: string
  startTime: string
  endTime: string
  isEnabled: boolean
  appointmentIds: number[]
}
