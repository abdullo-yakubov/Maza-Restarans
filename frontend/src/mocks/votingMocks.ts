import { http, HttpResponse } from 'msw';
import { mockVenues } from './assistantMocks';

interface MockCandidate {
  venueId: string;
  votesFor: number;
  votesAgainst: number;
}

interface MockRoom {
  shareCode: string;
  status: string;
  candidates: MockCandidate[];
}

const rooms = new Map<string, MockRoom>();

function generateCode() {
  return Math.random().toString(36).slice(2, 8);
}

export const votingHandlers = [
  http.post('*/api/v1/voting-rooms', async ({ request }) => {
    const body = (await request.json()) as { venueIds: string[] };
    const shareCode = generateCode();
    rooms.set(shareCode, {
      shareCode,
      status: 'open',
      candidates: body.venueIds.map((venueId) => ({ venueId, votesFor: 0, votesAgainst: 0 })),
    });
    return HttpResponse.json({ shareCode });
  }),

  http.post('*/api/v1/voting-rooms/:code/vote', async ({ params, request }) => {
    const room = rooms.get(params.code as string);
    if (!room) return new HttpResponse(null, { status: 404 });

    const body = (await request.json()) as { venueId: string; vote: boolean };
    const candidate = room.candidates.find((c) => c.venueId === body.venueId);
    if (!candidate) return new HttpResponse(null, { status: 404 });

    if (body.vote) candidate.votesFor += 1;
    else candidate.votesAgainst += 1;

    return new HttpResponse(null, { status: 204 });
  }),

  http.get('*/api/v1/voting-rooms/:code/result', ({ params }) => {
    const room = rooms.get(params.code as string);
    if (!room) return new HttpResponse(null, { status: 404 });

    const candidates = room.candidates.map((c) => {
      const venue = mockVenues.find((v) => v.id === c.venueId);
      return {
        venueId: c.venueId,
        venueName: venue?.name ?? 'Venue',
        votesFor: c.votesFor,
        votesAgainst: c.votesAgainst,
        categoryCode: venue?.categoryCode ?? null,
        priceLevel: venue?.priceLevel ?? null,
        ratingOverall: venue?.ratingOverall ?? 0,
        coverUrl: venue?.coverUrl ?? null,
        isHalal: venue?.isHalal ?? false,
      };
    });

    return HttpResponse.json({ shareCode: room.shareCode, status: room.status, candidates });
  }),
];
