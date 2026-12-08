import { expect, test } from "@playwright/test";

test("a seed user can sign in through the switcher", async ({ page }) => {
  await page.goto("/");

  await page.getByLabel("Signed in as").selectOption({ label: "Asha Learner (Learner)" });

  await expect(page.getByText("You are")).toContainText("Asha Learner");
});
