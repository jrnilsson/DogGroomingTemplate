import { gql } from '@apollo/client'

// Mutations for creating pets
export const ADD_PET = gql`
  mutation AddPet($input: PetInput!) {
    addPet(input: $input) {
      id
      name
      breed {
        id
        name
        animal {
          id
          name
        }
      }
      owner {
        id
        person {
          id
          firstName
          lastName
          dateOfBirth
        }
      }
    }
  }
`

export const UPDATE_PET = gql`
  mutation UpdatePet($id: Int!, $input: PetInput!) {
    updatePet(id: $id, input: $input) {
      id
      name
      breed {
        id
        name
      }
      owner {
        id
        person {
          id
          firstName
          lastName
          dateOfBirth
        }
      }
    }
  }
`

export const DELETE_PET = gql`
  mutation DeletePet($id: Int!) {
    deletePet(id: $id)
  }
`