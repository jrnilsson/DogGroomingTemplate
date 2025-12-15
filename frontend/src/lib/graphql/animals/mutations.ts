import { gql } from '@apollo/client'

// Mutations for animal operations
export const ADD_ANIMAL = gql`
  mutation AddAnimal($input: AnimalInput!) {
    addAnimal(input: $input) {
      id
      name
    }
  }
`

export const UPDATE_ANIMAL = gql`
  mutation UpdateAnimal($id: Int!, $input: AnimalInput!) {
    updateAnimal(id: $id, input: $input) {
      id
      name
    }
  }
`

export const DELETE_ANIMAL = gql`
  mutation DeleteAnimal($id: Int!) {
    deleteAnimal(id: $id)
  }
`