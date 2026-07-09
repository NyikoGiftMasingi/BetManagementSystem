document.addEventListener("DOMContentLoaded", () => {
  initializeSportsMenu();
  initializeHappyBird();
  initializeBetSlip();
});

function initializeSportsMenu() {
  const sportsMenu = document.querySelector("[data-sports-menu]");

  if (!sportsMenu) {
    return;
  }

  const searchInput = sportsMenu.querySelector("#sportsSearch");
  const sportLinks = Array.from(sportsMenu.querySelectorAll(".sport-link"));
  const emptyState = sportsMenu.querySelector(".rail-empty");

  if (!searchInput || sportLinks.length === 0 || !emptyState) {
    return;
  }

  const filterSports = () => {
    const query = searchInput.value.trim().toLowerCase();
    let visibleCount = 0;

    sportLinks.forEach((link) => {
      const label = (link.dataset.sport || link.textContent || "").toLowerCase();
      const isVisible = label.includes(query);
      link.hidden = !isVisible;
      visibleCount += isVisible ? 1 : 0;
    });

    emptyState.hidden = visibleCount > 0;
  };

  searchInput.addEventListener("input", filterSports);
  searchInput.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && searchInput.value) {
      searchInput.value = "";
      filterSports();
    }
  });
}

function initializeHappyBird() {
  const score = document.querySelector(".happy-bird-score");

  if (!score) {
    return;
  }

  let distance = 0;

  window.setInterval(() => {
    distance = (distance + 7) % 1000;
    score.textContent = String(distance).padStart(3, "0");
  }, 500);
}

function initializeBetSlip() {
  const app = document.querySelector("[data-bet-app]");

  if (!app) {
    return;
  }

  const dataElement = document.querySelector("#betblaze-home-data");
  if (!dataElement) {
    return;
  }

  const serverState = JSON.parse(dataElement.textContent || "{}");
  const currencyFormatter = new Intl.NumberFormat("en-ZA", {
    style: "currency",
    currency: "ZAR",
    minimumFractionDigits: 2
  });

  const state = {
    activeCategory: "Upcoming",
    activeSport: "Soccer",
    selections: [],
    accounts: Array.isArray(serverState.accounts) ? serverState.accounts : [],
    currentBets: Array.isArray(serverState.currentBets) ? serverState.currentBets : [],
    previousBets: Array.isArray(serverState.previousBets) ? serverState.previousBets : [],
    isAuthenticated: Boolean(serverState.isAuthenticated),
    placeBetUrl: serverState.placeBetUrl || "",
    placing: false
  };

  const selectionButtons = Array.from(app.querySelectorAll("[data-bet-option]"));
  const marketItems = Array.from(app.querySelectorAll("[data-market-item]"));
  const marketTabs = Array.from(app.querySelectorAll("[data-market-tab]"));
  const sportFilters = Array.from(app.querySelectorAll("[data-sport-filter]"));
  const slipTabs = Array.from(app.querySelectorAll("[data-slip-tab]"));
  const slipViews = Array.from(app.querySelectorAll("[data-slip-view]"));
  const picksContainer = app.querySelector("[data-slip-picks]");
  const countLabel = app.querySelector("[data-slip-count]");
  const summaryLabel = app.querySelector("[data-slip-summary]");
  const stakeInput = app.querySelector("[data-slip-stake]");
  const stakeDisplay = app.querySelector("[data-slip-stake-display]");
  const oddsDisplay = app.querySelector("[data-slip-odds]");
  const payoutDisplay = app.querySelector("[data-slip-payout]");
  const accountSelect = app.querySelector("[data-slip-account]");
  const balanceDisplay = app.querySelector("[data-slip-balance]");
  const placeBetButton = app.querySelector("[data-place-bet]");
  const currentBetsList = app.querySelector("[data-current-bets-list]");
  const previousBetsList = app.querySelector("[data-previous-bets-list]");
  const toast = document.querySelector("[data-bet-toast]");
  const jumpSlipButton = app.querySelector("[data-jump-slip]");
  const antiForgeryToken = document.querySelector("input[name='__RequestVerificationToken']");

  const getSelectedAccount = () => {
    const selectedAccountId = Number(accountSelect?.value || 0);
    return state.accounts.find((account) => account.id === selectedAccountId) || null;
  };

  const getSlipStake = () => {
    const numericValue = Number(stakeInput?.value || 0);
    return Number.isFinite(numericValue) && numericValue > 0 ? numericValue : 0;
  };

  const recategorizeBets = () => {
    const now = Date.now();
    const stillCurrent = [];
    const movedToPrevious = [];

    state.currentBets.forEach((bet) => {
      const placedAt = new Date(bet.placedAtUtc).getTime();
      if (now - placedAt >= 5 * 60 * 1000) {
        movedToPrevious.push(bet);
      } else {
        stillCurrent.push(bet);
      }
    });

    if (movedToPrevious.length > 0) {
      state.previousBets = [...movedToPrevious, ...state.previousBets];
      state.currentBets = stillCurrent;
    }
  };

  const renderBets = () => {
    recategorizeBets();

    if (currentBetsList) {
      currentBetsList.innerHTML = renderBetCollection(state.currentBets, "No current bets yet.", currencyFormatter);
    }

    if (previousBetsList) {
      previousBetsList.innerHTML = renderBetCollection(state.previousBets, "No previous bets yet.", currencyFormatter);
    }
  };

  const updateSelectedButtons = () => {
    selectionButtons.forEach((button) => {
      const isSelected = state.selections.some(
        (selection) =>
          selection.marketId === button.dataset.marketId &&
          selection.pick === button.dataset.pick
      );
      button.classList.toggle("is-selected", isSelected);
      button.setAttribute("aria-pressed", isSelected ? "true" : "false");
    });
  };

  const renderSlip = () => {
    const stake = getSlipStake();
    const totalOdds = state.selections.reduce((product, selection) => product * selection.odds, 1);
    const hasSelections = state.selections.length > 0;
    const safeTotalOdds = hasSelections ? totalOdds : 0;
    const potentialPayout = stake * safeTotalOdds;
    const selectedAccount = getSelectedAccount();

    if (countLabel) {
      countLabel.textContent = `${state.selections.length} selection${state.selections.length === 1 ? "" : "s"}`;
    }

    if (summaryLabel) {
      summaryLabel.textContent = hasSelections
        ? state.selections.map((selection) => `${selection.fixture} (${selection.pick})`).join(", ")
        : "Select odds from soccer, rugby, or cricket to build your slip.";
    }

    if (picksContainer) {
      if (!hasSelections) {
        picksContainer.innerHTML = '<p class="slip-empty">No selections yet.</p>';
      } else {
        picksContainer.innerHTML = state.selections
          .map(
            (selection) => `
              <article class="slip-pick">
                <div>
                  <span>${selection.sport} • ${selection.category}</span>
                  <strong>${selection.fixture}</strong>
                  <small>${selection.pick} @ ${selection.odds.toFixed(2)}</small>
                </div>
                <button type="button" data-remove-selection="${selection.marketId}">Remove</button>
              </article>
            `
          )
          .join("");

        picksContainer.querySelectorAll("[data-remove-selection]").forEach((button) => {
          button.addEventListener("click", () => {
            state.selections = state.selections.filter((selection) => selection.marketId !== button.dataset.removeSelection);
            updateSelectedButtons();
            renderSlip();
          });
        });
      }
    }

    if (stakeDisplay) {
      stakeDisplay.textContent = currencyFormatter.format(stake);
    }

    if (oddsDisplay) {
      oddsDisplay.textContent = safeTotalOdds.toFixed(2);
    }

    if (payoutDisplay) {
      payoutDisplay.textContent = currencyFormatter.format(potentialPayout);
    }

    if (balanceDisplay) {
      balanceDisplay.textContent = selectedAccount
        ? currencyFormatter.format(selectedAccount.outstandingBalance)
        : currencyFormatter.format(0);
    }

    const accountReady = Boolean(selectedAccount && !selectedAccount.isClosed);
    const stakeReady = stake > 0;
    const canPlace = state.isAuthenticated && hasSelections && stakeReady && accountReady && !state.placing;

    if (placeBetButton) {
      placeBetButton.disabled = !canPlace;
    }
  };

  const filterMarkets = () => {
    marketTabs.forEach((button) => {
      button.classList.toggle("active", button.dataset.marketTab === state.activeCategory);
    });

    sportFilters.forEach((button) => {
      button.classList.toggle("is-active", button.dataset.sportFilter === state.activeSport);
    });

    marketItems.forEach((item) => {
      const matchesCategory = item.dataset.category === state.activeCategory;
      const matchesSport = item.dataset.sport === state.activeSport;
      item.hidden = !(matchesCategory && matchesSport);
    });
  };

  const activateSlipTab = (tabKey) => {
    slipTabs.forEach((button) => {
      button.classList.toggle("active", button.dataset.slipTab === tabKey);
    });

    slipViews.forEach((view) => {
      view.classList.toggle("is-active", view.dataset.slipView === tabKey);
    });
  };

  const showToast = (message) => {
    if (!toast) {
      return;
    }

    toast.textContent = message;
    toast.hidden = false;
    toast.classList.add("is-visible");

    window.clearTimeout(showToast.timeoutId);
    showToast.timeoutId = window.setTimeout(() => {
      toast.classList.remove("is-visible");
      window.setTimeout(() => {
        toast.hidden = true;
      }, 180);
    }, 2200);
  };

  const placeBet = async () => {
    if (!placeBetButton || !accountSelect || !antiForgeryToken) {
      return;
    }

    const selectedAccount = getSelectedAccount();
    const stake = getSlipStake();

    if (!selectedAccount) {
      showToast("Select a betting account first.");
      return;
    }

    if (selectedAccount.outstandingBalance < stake) {
      showToast("Insufficient balance in the selected betting account.");
      return;
    }

    state.placing = true;
    renderSlip();

    try {
      const response = await fetch(state.placeBetUrl, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          RequestVerificationToken: antiForgeryToken.value
        },
        body: JSON.stringify({
          bettingAccountId: selectedAccount.id,
          stake,
          selections: state.selections.map((selection) => ({
            category: selection.category,
            sport: selection.sport,
            fixture: selection.fixture,
            pick: selection.pick,
            odds: selection.odds
          }))
        })
      });

      const payload = await response.json();

      if (!response.ok) {
        showToast(payload.message || "Unable to place bet.");
        return;
      }

      const accountToUpdate = state.accounts.find((account) => account.id === selectedAccount.id);
      if (accountToUpdate) {
        accountToUpdate.outstandingBalance = payload.balance;
      }

      state.currentBets.unshift(payload.bet);
      state.selections = [];

      if (stakeInput) {
        stakeInput.value = "";
      }

      updateSelectedButtons();
      renderSlip();
      renderBets();
      activateSlipTab("bets");
      updateAccountOptions(accountSelect, state.accounts, currencyFormatter, selectedAccount.id);
      showToast("✓ " + (payload.message || "Bet Placed Successfully"));
    } catch {
      showToast("Unable to place bet right now.");
    } finally {
      state.placing = false;
      renderSlip();
    }
  };

  selectionButtons.forEach((button) => {
    button.addEventListener("click", () => {
      const marketId = button.dataset.marketId || "";
      const odds = Number(button.dataset.odds || 0);

      if (!Number.isFinite(odds) || odds <= 0) {
        showToast("Unable to add this selection right now.");
        return;
      }

      const selection = {
        marketId,
        category: button.dataset.category || "",
        sport: button.dataset.sport || "",
        fixture: button.dataset.fixture || "",
        pick: button.dataset.pick || "",
        odds
      };

      const existingIndex = state.selections.findIndex((item) => item.marketId === marketId);
      const currentlySelected = existingIndex >= 0 && state.selections[existingIndex].pick === selection.pick;

      if (currentlySelected) {
        state.selections.splice(existingIndex, 1);
      } else if (existingIndex >= 0) {
        state.selections.splice(existingIndex, 1, selection);
      } else {
        state.selections.push(selection);
      }

      updateSelectedButtons();
      renderSlip();
    });
  });

  marketTabs.forEach((button) => {
    button.addEventListener("click", () => {
      state.activeCategory = button.dataset.marketTab || "Live";
      filterMarkets();
    });
  });

  sportFilters.forEach((button) => {
    button.addEventListener("click", () => {
      state.activeSport = button.dataset.sportFilter || "Soccer";
      filterMarkets();
    });
  });

  slipTabs.forEach((button) => {
    button.addEventListener("click", () => {
      activateSlipTab(button.dataset.slipTab || "slip");
    });
  });

  if (stakeInput) {
    stakeInput.addEventListener("input", renderSlip);
  }

  if (accountSelect) {
    accountSelect.addEventListener("change", renderSlip);
  }

  if (placeBetButton) {
    placeBetButton.addEventListener("click", placeBet);
  }

  if (jumpSlipButton) {
    jumpSlipButton.addEventListener("click", () => {
      document.querySelector("#bet-slip-panel")?.scrollIntoView({ behavior: "smooth", block: "start" });
      activateSlipTab("slip");
    });
  }

  filterMarkets();
  updateSelectedButtons();
  renderSlip();
  renderBets();
  activateSlipTab("slip");
  window.setInterval(renderBets, 30000);
}

function renderBetCollection(bets, emptyMessage, currencyFormatter) {
  if (!Array.isArray(bets) || bets.length === 0) {
    return `<p class="my-bets-empty">${emptyMessage}</p>`;
  }

  return bets
    .map((bet) => {
      const placedDate = new Date(bet.placedAtUtc);
      const placedLabel = placedDate.toLocaleString("en-ZA", {
        year: "numeric",
        month: "short",
        day: "numeric",
        hour: "2-digit",
        minute: "2-digit"
      });

      const selections = Array.isArray(bet.selections) ? bet.selections : [];
      const picks = selections
        .map(
          (selection) => `
            <li>${selection.sport} • ${selection.fixture} • ${selection.pick} @ ${Number(selection.odds).toFixed(2)}</li>
          `
        )
        .join("");

      return `
        <article class="my-bet-card">
          <div class="my-bet-topline">
            <strong>${bet.summary}</strong>
            <span>${bet.accountNumber}</span>
          </div>
          <ul>${picks}</ul>
          <div class="my-bet-meta">
            <span>Stake ${currencyFormatter.format(Number(bet.stake || 0))}</span>
            <span>Odds ${Number(bet.totalOdds || 0).toFixed(2)}</span>
            <span>Payout ${currencyFormatter.format(Number(bet.potentialPayout || 0))}</span>
          </div>
          <small>${placedLabel}</small>
        </article>
      `;
    })
    .join("");
}

function updateAccountOptions(select, accounts, currencyFormatter, selectedAccountId) {
  if (!select) {
    return;
  }

  const selectedValue = String(selectedAccountId || "");
  select.innerHTML = `<option value="">Select account</option>${accounts
    .map((account) => {
      const selectedAttribute = String(account.id) === selectedValue ? "selected" : "";
      const disabledAttribute = account.isClosed ? "disabled" : "";
      return `
        <option value="${account.id}" data-balance="${account.outstandingBalance}" ${selectedAttribute} ${disabledAttribute}>
          ${account.accountNumber} (${currencyFormatter.format(Number(account.outstandingBalance || 0))})
        </option>
      `;
    })
    .join("")}`;
}
