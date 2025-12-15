import { useState, useRef, useEffect } from 'react';
import { Send, Bot, User } from 'lucide-react';
import './AIChatWidget.css';

const AiChatWidget = () => {
  const [messages, setMessages] = useState([
    { role: 'assistant', content: 'Hi! I\'m your AI assistant. How can I help you today?' }
  ]);
  const [input, setInput] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [isOpen, setIsOpen] = useState(true);
  const messagesEndRef = useRef<HTMLDivElement>(null);

  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  const sendMessage = async () => {
    if (!input.trim() || isLoading) return;

    const userMessage = { role: 'user', content: input };
    setMessages(prev => [...prev, userMessage]);
    setInput('');
    setIsLoading(true);

    try {
      // GraphQL mutation
      const response = await fetch(import.meta.env.VITE_GRAPHQL_ENDPOINT, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          // Add your auth token here if needed
          // 'Authorization': `Bearer ${yourToken}`
        },
        body: JSON.stringify({
          query: `
            mutation SendChatMessage($input: ChatMessageInput!) {
              sendChatMessage(input: $input) {
                message
                success
                error
              }
            }
          `,
          variables: {
            input: {
              message: input,
              conversationHistory: messages.map(m => ({
                role: m.role,
                content: m.content
              }))
            }
          }
        })
      });

      const result = await response.json();
      
      if (result.data?.sendChatMessage?.success) {
        const assistantMessage = {
          role: 'assistant',
          content: result.data.sendChatMessage.message
        };
        setMessages(prev => [...prev, assistantMessage]);
      } else {
        const errorMessage = {
          role: 'assistant',
          content: 'Sorry, I encountered an error. Please try again.'
        };
        setMessages(prev => [...prev, errorMessage]);
      }
    } catch (error) {
      console.error('Error sending message:', error);
      const errorMessage = {
        role: 'assistant',
        content: 'Sorry, I couldn\'t connect to the server. Please try again.'
      };
      setMessages(prev => [...prev, errorMessage]);
    } finally {
      setIsLoading(false);
    }
  };

  const handleKeyPress = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      sendMessage();
    }
  };

  if (!isOpen) {
    return (
      <button
        onClick={() => setIsOpen(true)}
        className="ai-chat-button"
      >
        <Bot size={24} />
      </button>
    );
  }

  return (
    <div className="ai-chat-widget">
      {/* Header */}
      <div className="ai-chat-header">
        <div className="ai-chat-header-content">
          <Bot size={24} />
          <div>
            <h3 className="ai-chat-title">AI Assistant</h3>
            <p className="ai-chat-subtitle">Always here to help</p>
          </div>
        </div>
        <button
          onClick={() => setIsOpen(false)}
          className="ai-chat-close-button"
        >
          ×
        </button>
      </div>

      {/* Messages */}
      <div className="ai-chat-messages">
        {messages.map((msg, idx) => (
          <div
            key={idx}
            className={`ai-chat-message ${msg.role}`}
          >
            {msg.role === 'assistant' && (
              <div className="ai-chat-message-avatar assistant">
                <Bot size={18} />
              </div>
            )}
            <div className={`ai-chat-message-content ${msg.role}`}>
              <p className="ai-chat-message-text">{msg.content}</p>
            </div>
            {msg.role === 'user' && (
              <div className="ai-chat-message-avatar user">
                <User size={18} />
              </div>
            )}
          </div>
        ))}
        {isLoading && (
          <div className="ai-chat-loading">
            <div className="ai-chat-loading-content">
              <div className="ai-chat-loading-avatar">
                <Bot size={18} />
              </div>
              <div className="ai-chat-loading-message">
                <p className="ai-chat-loading-text">AI is thinking...</p>
              </div>
            </div>
          </div>
        )}
        <div ref={messagesEndRef} className="ai-chat-scroll-anchor" />
      </div>

      {/* Input */}
      <div className="ai-chat-input-container">
        <div className="ai-chat-input-wrapper">
          <input
            type="text"
            value={input}
            onChange={(e) => setInput(e.target.value)}
            onKeyPress={handleKeyPress}
            placeholder="Type your message..."
            disabled={isLoading}
            className="ai-chat-input"
          />
          <button
            onClick={sendMessage}
            disabled={isLoading || !input.trim()}
            className="ai-chat-send-button"
          >
            <Send size={20} />
          </button>
        </div>
      </div>
    </div>
  );
};

export default AiChatWidget;