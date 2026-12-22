/**
 * Returns a smaller variant of an image URL for thumbnail contexts (grids, avatars),
 * keeping the full-resolution URL only for hero/lightbox views.
 *
 * Picsum (used for seeded demo media) encodes dimensions in the path; for any other
 * source (real CDN/upload URLs) this is a no-op until the backend exposes resized
 * variants, at which point this is the single place to wire that up.
 */
export function thumbnailUrl(url: string, width: number = 320, height: number = width): string {
  const picsumMatch = url.match(/^(https:\/\/picsum\.photos\/seed\/[^/]+)\/\d+\/\d+$/);
  if (picsumMatch) {
    return `${picsumMatch[1]}/${width}/${height}`;
  }
  return url;
}
