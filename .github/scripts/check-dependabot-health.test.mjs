import assert from "node:assert/strict";
import test from "node:test";
import { overdueUpdates } from "./check-dependabot-health.mjs";

const now = Date.parse("2026-11-30T00:00:00Z");
const bot = { state: "open", user: { login: "dependabot[bot]" }, created_at: "2026-11-15T00:00:00Z" };

test("reports overdue open Dependabot updates across all pages", () => {
  const pages = [[{ ...bot, number: 1, state: "closed" },
    { ...bot, number: 2, user: { login: "human" } },
    { ...bot, number: 3, created_at: "2026-11-16T00:00:00Z" }],
  [{ ...bot, number: 4 }]];
  assert.deepEqual(overdueUpdates(pages, now), [{ number: 4, age: 15 }]);
});

test("fails on an unexpected response or invalid Dependabot creation date", () => {
  assert.throws(() => overdueUpdates([{ message: "API error" }], now), /paginated/);
  assert.throws(() => overdueUpdates([[{ ...bot, number: 4, created_at: "bad" }]], now), /invalid metadata/);
});
