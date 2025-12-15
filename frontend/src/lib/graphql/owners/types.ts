// Owner-related TypeScript interfaces
import type { Person } from '../people'

export interface Owner {
  id: number
  person?: Person
}

// Input types for mutations
export interface OwnerInput {
  personId: number
}