import { gql } from '@apollo/client'

// Queries for animals
export const GET_ANIMALS = gql`
  query GetAnimals {
    animals {
      nodes {
        id
        name
      }
    }
  }
`

export const GET_ANIMAL_BY_ID = gql`
  query GetAnimalById($id: Int!) {
    animalById(id: $id) {
      id
      name
    }
  }
`