import { gql } from '@apollo/client'

// Queries for breeds
export const GET_BREEDS = gql`
  query GetBreeds {
    breeds(
    first: 500
  ) {
      nodes {
        id
        name
        animal {
          id
          name
        }
      }
    }
  }
`

export const GET_BREED_BY_ID = gql`
  query GetBreedById($id: Int!) {
    breedById(id: $id) {
      id
      name
      animal {
        id
        name
      }
    }
  }
`
