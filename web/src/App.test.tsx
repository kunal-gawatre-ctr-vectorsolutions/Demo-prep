import { render, screen } from "@testing-library/react";
import { App } from "./App";

const users = [
  { id: 1, name: "Tom Admin", email: "tom@acme.test", role: "TrainingAdmin", managerId: null, isActive: true },
  { id: 3, name: "Asha Learner", email: "asha@acme.test", role: "Learner", managerId: 2, isActive: true },
];
const flags = { learnerExpiryView: false, adminReminderSettings: false, reminderRules: false };

beforeEach(() => {
  vi.stubGlobal(
    "fetch",
    vi.fn(async (path: string) => {
      const body = path === "/api/dev/users" ? users : path === "/api/flags" ? flags : null;
      return new Response(JSON.stringify(body), {
        status: body ? 200 : 404,
        headers: { "Content-Type": "application/json" },
      });
    }),
  );
});

afterEach(() => {
  vi.unstubAllGlobals();
});

test("lists the seed users in the switcher and shows flags off", async () => {
  render(<App />);

  expect(await screen.findByRole("option", { name: /Asha Learner/ })).toBeInTheDocument();
  expect(screen.getByText(/learnerExpiryView/).parentElement).toHaveTextContent("off");
});
