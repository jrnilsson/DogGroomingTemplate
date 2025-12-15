import { gql } from '@apollo/client'

// Mutations for creating people
export const ADD_PERSON = gql`
  mutation AddPerson($input: PersonInput!) {
    addPerson(input: $input) {
      id
      firstName
      lastName
      dateOfBirth
    }
  }
`
export const UPDATE_PERSON = gql`
  mutation UpdatePerson($id: ID!, $input: PersonInput!) {
    updatePerson(id: $id, input: $input) {
      id
      firstName
      lastName
      dateOfBirth
    }
  }
`