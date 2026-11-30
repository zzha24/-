const backdrop = document.querySelector("#modal-backdrop");
const dialogTitle = document.querySelector("#dialog-title");
const dialogEyebrow = document.querySelector("#dialog-eyebrow");
const dialogContent = document.querySelector("#dialog-content");
const dialogActions = document.querySelector("#dialog-actions");
const closeDialogButton = document.querySelector("#close-dialog");
const toast = document.querySelector("#toast");
const soundToggle = document.querySelector("#sound-toggle");
let previousFocus = null;
let toastTimeout;

const button = (label, style, onClick) => {
  const element = document.createElement("button");
  element.type = "button";
  element.className = `button ${style}`;
  element.textContent = label;
  element.addEventListener("click", onClick);
  return element;
};

function openDialog({ eyebrow, title, content, actions }) {
  previousFocus = document.activeElement;
  dialogEyebrow.textContent = eyebrow;
  dialogTitle.textContent = title;
  dialogContent.replaceChildren(content);
  dialogActions.replaceChildren(...actions);
  backdrop.hidden = false;
  closeDialogButton.focus();
}

function closeDialog() {
  if (backdrop.hidden) return;
  backdrop.hidden = true;
  previousFocus?.focus();
}

function showToast(message) {
  toast.textContent = message;
  toast.classList.add("is-visible");
  window.clearTimeout(toastTimeout);
  toastTimeout = window.setTimeout(() => toast.classList.remove("is-visible"), 2400);
}

function startGame() {
  const content = document.createElement("div");
  content.innerHTML = `
    <p>撤离点位于旧城区以北 <strong>2.4 公里</strong>。你只有一把手枪、少量弹药，以及天亮前的最后几个小时。</p>
    <p>检查装备，保持安静。尸群会听见一切。</p>
  `;
  openDialog({
    eyebrow: "生存简报 / 07-09",
    title: "破晓计划",
    content,
    actions: [
      button("暂不出发", "button--ghost", closeDialog),
      button("进入避难区", "button--primary", () => {
        closeDialog();
        showToast("避难区已开放 · 游戏序章即将开始");
      }),
    ],
  });
}

function showPanel(panel) {
  if (panel === "settings") {
    const content = document.createElement("div");
    const rows = [
      ["环境音效", "风声、警报与远处的尸群", true],
      ["动态画面", "雾气与场景动画效果", true],
    ];
    for (const [label, description, enabled] of rows) {
      const row = document.createElement("div");
      row.className = "setting-row";
      const text = document.createElement("span");
      text.innerHTML = `<small>${description}</small>${label}`;
      const toggle = document.createElement("button");
      toggle.type = "button";
      toggle.className = "toggle";
      toggle.setAttribute("role", "switch");
      toggle.setAttribute("aria-label", label);
      toggle.setAttribute("aria-checked", String(enabled));
      toggle.addEventListener("click", () => {
        toggle.setAttribute("aria-checked", String(toggle.getAttribute("aria-checked") !== "true"));
      });
      row.append(text, toggle);
      content.append(row);
    }
    openDialog({
      eyebrow: "系统 / 设置",
      title: "生存选项",
      content,
      actions: [button("完成", "button--primary", closeDialog)],
    });
    return;
  }

  const content = document.createElement("div");
  const copy = {
    survivors: {
      eyebrow: "避难区 / 人员名册",
      title: "还有人活着",
      lines: [
        "<strong>艾琳·沃克</strong> — 医疗兵，最后一次信号来自市场街。",
        "<strong>米格尔·桑托斯</strong> — 无线电员，正在尝试修复撤离频道。",
        "当前避难区确认幸存者：<strong>12 人</strong>",
      ],
    },
    credits: {
      eyebrow: "最后防线 / 制作人员",
      title: "在黑暗中坚守",
      lines: [
        "献给所有仍在寻找黎明的人。",
        "一款关于抉择、勇气与生存的游戏概念作品。",
      ],
    },
  }[panel];
  for (const line of copy.lines) {
    const paragraph = document.createElement("p");
    paragraph.innerHTML = line;
    content.append(paragraph);
  }
  openDialog({
    eyebrow: copy.eyebrow,
    title: copy.title,
    content,
    actions: [button("返回", "button--primary", closeDialog)],
  });
}

document.querySelector("#start-game").addEventListener("click", startGame);
document.querySelector("#open-intel").addEventListener("click", () => showPanel("survivors"));
document.querySelectorAll(".bottom-nav button").forEach((item) => {
  item.addEventListener("click", () => showPanel(item.dataset.panel));
});
closeDialogButton.addEventListener("click", closeDialog);
backdrop.addEventListener("click", (event) => {
  if (event.target === backdrop) closeDialog();
});
soundToggle.addEventListener("click", () => {
  const muted = soundToggle.getAttribute("aria-pressed") !== "true";
  soundToggle.setAttribute("aria-pressed", String(muted));
  showToast(muted ? "音效已关闭" : "音效已开启");
});
document.addEventListener("keydown", (event) => {
  if (event.key === "Escape") closeDialog();
  if (event.key === "Enter" && backdrop.hidden && event.target === document.body) startGame();
});
