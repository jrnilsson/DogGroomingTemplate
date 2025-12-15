import type { Animal } from '../animals/types'

// Breed-related interfaces
export interface Breed {
  id: number
  name: string
  animal?: Animal

}

// Input types for creating breeds
export interface BreedInput {
  name: string
  animal?: Animal
}