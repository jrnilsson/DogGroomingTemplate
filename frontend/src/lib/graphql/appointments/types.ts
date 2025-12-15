import type { Service } from '../services/types'
import type { Pet } from '../pets/types'
import type { Product } from '../products/types'
import type { Client } from '../clients/types'
import type { Owner } from '../owners/types'
import type { TimeSlot } from '../timeSlots'


// Appointment-related interfaces
export interface Appointment {
  id: number
  notes: string
  pet: Pet
  client: Client
  owner: Owner
  services: Service[]
  products: Product[]
  timeSlots: TimeSlot[]
  isCancelled: boolean
}

// Input types for creating appointments
export interface AppointmentInput {
  notes: string
  petId: number
  clientId: number
  ownerId: number
  serviceIds: number[]
  productIds: number[]
  timeSlotIds: number[]
  isCancelled: boolean
}