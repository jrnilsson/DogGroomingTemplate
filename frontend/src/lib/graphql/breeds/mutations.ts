import { gql } from '@apollo/client'

// Mutations for breed operations
export const ADD_BREED = gql`
  mutation AddBreed($input: BreedInput!) {
    addBreed(input: $input) {
      id
      name
      animal {
        id
        name
      }
    }
  }
`

export const UPDATE_BREED = gql`
  mutation UpdateBreed($id: Int!, $input: BreedInput!) {
    updateBreed(id: $id, input: $input) {
      id
      name
      animal {
        id
        name
      }
    }
  }
`

export const DELETE_BREED = gql`
  mutation DeleteBreed($id: Int!) {
    deleteBreed(id: $id)
  }
`