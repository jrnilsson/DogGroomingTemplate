import type { Breed } from '../breeds/types'
import type { Owner } from '../owners/types'

// Pet-related interfaces
export interface Pet {
  id: number
  name: string
  breed?: Breed
  owner?: Owner
}

// Input types for creating pets
export interface PetInput {
  name: string
  breedId?: number
  ownerId: number
}