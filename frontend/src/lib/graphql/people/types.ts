// Person-related interfaces
export interface Person {
  id: number
  firstName: string
  lastName: string
  dateOfBirth?: string
}

// Input types for creating people
export interface PersonInput {
  firstName: string
  lastName: string
  dateOfBirth?: string
}