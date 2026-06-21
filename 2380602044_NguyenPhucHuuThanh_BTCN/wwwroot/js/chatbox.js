(function () {
  const root = document.getElementById("warehouse-ai-chatbox");
  if (!root) {
    return;
  }

  const toggleButton = root.querySelector(".warehouse-chat__toggle");
  const closeButton = root.querySelector(".warehouse-chat__close");
  const panel = root.querySelector(".warehouse-chat__panel");
  const messages = root.querySelector(".warehouse-chat__messages");
  const form = root.querySelector(".warehouse-chat__form");
  const input = root.querySelector(".warehouse-chat__input");
  const sendButton = root.querySelector(".warehouse-chat__send");
  const suggestionButtons = root.querySelectorAll(".warehouse-chat__suggestions button");
  const historyUrl = root.dataset.historyUrl;
  const sendUrl = root.dataset.sendUrl;

  let historyLoaded = false;
  let historyPromise = null;
  let isSending = false;
  let lastSentMessage = "";
  let lastSentAt = 0;

  const scrollToBottom = () => {
    messages.scrollTop = messages.scrollHeight;
  };

  const formatTime = (value) => {
    const date = value ? new Date(value) : new Date();
    return new Intl.DateTimeFormat("vi-VN", {
      hour: "2-digit",
      minute: "2-digit"
    }).format(date);
  };

  const getFriendlyErrorMessage = async (response) => {
    try {
      const payload = await response.json();
      if (payload && payload.message) {
        return payload.message;
      }
    } catch (error) {
    }

    if (response.status === 401) {
      return "Bạn cần đăng nhập để sử dụng chatbox.";
    }

    if (response.status === 403) {
      return "Bạn không có quyền thực hiện thao tác này.";
    }

    if (response.status === 429) {
      return "Bạn đang gửi tin nhắn quá nhanh. Vui lòng thử lại sau.";
    }

    return "Đã xảy ra lỗi khi xử lý câu hỏi. Bạn vui lòng thử lại sau ít phút.";
  };

  const renderMessage = (message) => {
    const wrapper = document.createElement("div");
    wrapper.className = `warehouse-chat__message ${message.isBot ? "is-bot" : "is-user"}`;

    wrapper.innerHTML = `
      <div class="warehouse-chat__bubble">
        <div class="warehouse-chat__meta">
          <strong>${message.sender}</strong>
          <span>${formatTime(message.sentAt)}</span>
        </div>
        <p class="warehouse-chat__content"></p>
        <div class="warehouse-chat__actions"></div>
      </div>
    `;

    wrapper.querySelector(".warehouse-chat__content").textContent = message.message;

    if (message.downloadUrl) {
      const actions = wrapper.querySelector(".warehouse-chat__actions");
      const downloadLink = document.createElement("a");
      downloadLink.className = "warehouse-chat__download";
      downloadLink.href = message.downloadUrl;
      downloadLink.textContent = `Tải báo cáo Excel${message.downloadFileName ? ` (${message.downloadFileName})` : ""}`;
      downloadLink.setAttribute("download", message.downloadFileName || "");
      downloadLink.setAttribute("target", "_blank");
      downloadLink.setAttribute("rel", "noopener");
      actions.appendChild(downloadLink);
    }

    messages.appendChild(wrapper);
    scrollToBottom();
  };

  const renderHistory = (history) => {
    messages.innerHTML = "";
    history.forEach(renderMessage);
  };

  const loadHistory = async () => {
    if (historyLoaded) {
      return;
    }

    if (historyPromise) {
      await historyPromise;
      return;
    }

    historyPromise = (async () => {
      try {
        const response = await fetch(historyUrl, {
          headers: {
            "X-Requested-With": "XMLHttpRequest"
          }
        });

        if (!response.ok) {
          throw new Error("Không tải được lịch sử hội thoại.");
        }

        const history = await response.json();
        renderHistory(history);
        historyLoaded = true;
      } catch (error) {
        renderHistory([
          {
            sender: "Tro ly kho AI",
            message: "Tạm thời chưa tải được lịch sử trò chuyện. Bạn vẫn có thể gửi câu hỏi mới.",
            sentAt: new Date().toISOString(),
            isBot: true
          }
        ]);
        historyLoaded = true;
      } finally {
        historyPromise = null;
      }
    })();

    await historyPromise;
  };

  const setPanelState = async (isOpen) => {
    root.classList.toggle("is-open", isOpen);
    panel.setAttribute("aria-hidden", String(!isOpen));

    if (isOpen) {
      await loadHistory();
      input.focus();
      scrollToBottom();
    }
  };

  const createTypingIndicator = () => {
    const wrapper = document.createElement("div");
    wrapper.className = "warehouse-chat__message is-bot";
    wrapper.innerHTML = `
      <div class="warehouse-chat__bubble">
        <div class="warehouse-chat__meta">
          <strong>Trợ lý kho AI</strong>
          <span>${formatTime()}</span>
        </div>
        <div class="warehouse-chat__typing">
          <span></span>
          <span></span>
          <span></span>
        </div>
      </div>
    `;

    messages.appendChild(wrapper);
    scrollToBottom();
    return wrapper;
  };

  const sendMessage = async (messageText) => {
    const trimmedMessage = messageText.trim();
    if (!trimmedMessage || isSending) {
      return;
    }

    const now = Date.now();
    if (lastSentMessage === trimmedMessage.toLowerCase() && now - lastSentAt < 8000) {
      renderMessage({
        sender: "Trợ lý kho AI",
        message: "Bạn vừa gửi nội dung này. Vui lòng chờ thêm một chút hoặc đổi câu hỏi.",
        sentAt: new Date().toISOString(),
        isBot: true
      });
      return;
    }

    await loadHistory();

    isSending = true;
    lastSentMessage = trimmedMessage.toLowerCase();
    lastSentAt = now;

    renderMessage({
      sender: "Bạn",
      message: trimmedMessage,
      sentAt: new Date().toISOString(),
      isBot: false
    });

    input.value = "";
    input.style.height = "48px";
    sendButton.disabled = true;
    const typingIndicator = createTypingIndicator();

    try {
      const response = await fetch(sendUrl, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          "X-Requested-With": "XMLHttpRequest"
        },
        body: JSON.stringify({ message: trimmedMessage })
      });

      if (!response.ok) {
        throw new Error(await getFriendlyErrorMessage(response));
      }

      const payload = await response.json();
      typingIndicator.remove();
      renderMessage(payload.botMessage);
    } catch (error) {
      typingIndicator.remove();
      renderMessage({
        sender: "Trợ lý kho AI",
        message: error instanceof Error ? error.message : "Đã xảy ra lỗi khi xử lý câu hỏi. Bạn vui lòng thử lại sau ít phút.",
        sentAt: new Date().toISOString(),
        isBot: true
      });
    } finally {
      isSending = false;
      sendButton.disabled = false;
      input.focus();
    }
  };

  toggleButton.addEventListener("click", async () => {
    await setPanelState(!root.classList.contains("is-open"));
  });

  closeButton.addEventListener("click", async () => {
    await setPanelState(false);
  });

  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    await sendMessage(input.value);
  });

  input.addEventListener("input", () => {
    input.style.height = "auto";
    input.style.height = `${Math.min(input.scrollHeight, 120)}px`;
  });

  input.addEventListener("keydown", async (event) => {
    if (event.key === "Enter" && !event.shiftKey) {
      event.preventDefault();
      await sendMessage(input.value);
    }
  });

  suggestionButtons.forEach((button) => {
    button.addEventListener("click", async () => {
      await setPanelState(true);
      await sendMessage(button.dataset.message || "");
    });
  });
})();
