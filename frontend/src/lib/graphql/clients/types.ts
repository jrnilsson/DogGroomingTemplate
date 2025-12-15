// Client-related TypeScript interfaces
import type { Person } from '../people'

export interface Client {
  id: number
  person?: Person
}

// Input types for mutations
export interface ClientInput {
  personId: number
}