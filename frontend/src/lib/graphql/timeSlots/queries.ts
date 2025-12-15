import { gql } from '@apollo/client'

// Queries for fetching time slot data
export const GET_TIME_SLOTS_FROM_NOW = gql`
query TimeSlots($currentDate: LocalDate!, $currentTime: LocalTime!) {
  timeSlots(
    first: 200  
    where: {
      or: [
        {
          and: [
            { startTime: { gte: $currentTime } }
            { date: { gte: $currentDate } }
          ]
        }
        { date: { gt: $currentDate } }
      ]
      isEnabled: { eq: true }
    }
    order: [{ date: ASC }, { startTime: ASC }]
  ) {
    nodes {
      id
      date
      startTime
      endTime
      isEnabled
      appointments {
        id
        isCancelled
      }
    }
  }
}

`