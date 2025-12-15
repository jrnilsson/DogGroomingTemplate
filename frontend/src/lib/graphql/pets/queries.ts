import { gql } from '@apollo/client'

// Queries for fetching pets data
export const GET_PETS = gql`
  query GetPets {
    pets {
      nodes {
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
  }
`

export const GET_PET_BY_ID = gql`
  query GetPetById($id: Int!) {
    petById(id: $id) {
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