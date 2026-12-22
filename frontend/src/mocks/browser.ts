import { setupWorker } from 'msw/browser';
import { assistantHandlers } from './assistantMocks';
import { votingHandlers } from './votingMocks';

export const worker = setupWorker(...assistantHandlers, ...votingHandlers);
