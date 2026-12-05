const apiBase = '/api/books';
let currentPage = 1;
const pageSize = 8;

document.addEventListener('DOMContentLoaded', () => {
  AOS.init({ duration: 800, once: true });
  loadBooks();

  // === УМНОЕ ОГРАНИЧЕНИЕ ГОДА ===
  const yearInput = document.getElementById('year');
  if (yearInput) {
      const currentYear = new Date().getFullYear();
      // Устанавливаем максимальный год: текущий + 1 (например, 2026 + 1 = 2027)
      yearInput.max = currentYear + 1; 
      yearInput.placeholder = `Например, ${currentYear}`;
  }
  // ===============================

  // Применить фильтры
  document.getElementById('applyFilters').addEventListener('click', () => {
    currentPage = 1;
    loadBooks();
  });

  // Сбросить фильтры
  document.getElementById('resetFilters').addEventListener('click', () => {
    document.getElementById('searchInput').value = '';
    document.getElementById('genreFilter').value = '';
    document.getElementById('yearFilter').value = '';
    currentPage = 1;
    loadBooks();
  });

  // Открытие модалки добавления
  document.getElementById('addBookBtn').addEventListener('click', () => openModal());
  
  // Закрытие модалок
  document.querySelector('.close').addEventListener('click', closeModal);
  document.querySelector('.close-detail').addEventListener('click', () => {
    document.getElementById('detailModal').classList.add('hidden');
  });
  
  // Сохранение книги (отправка формы)
  document.getElementById('bookForm').addEventListener('submit', saveBook);
});

// Загрузка книг с сервера
async function loadBooks() {
  const search = document.getElementById('searchInput').value;
  const genre = document.getElementById('genreFilter').value;
  const year = document.getElementById('yearFilter').value;

  const params = new URLSearchParams({
    page: currentPage,
    pageSize,
    ...(search && { search }),
    ...(genre && { genre }),
    ...(year && { year }),
  });

  const res = await fetch(`${apiBase}?${params}`);
  const data = await res.json();
  renderBooks(data.items);
  renderPagination(data.totalPages);
}

// Отрисовка карточек
function renderBooks(books) {
  const grid = document.getElementById('booksGrid');
  const emptyState = document.getElementById('emptyState');

  // Логика пустого экрана (Empty State)
  if (books.length === 0) {
    grid.innerHTML = '';
    grid.classList.add('hidden');
    emptyState.classList.remove('hidden');
    return;
  }

  grid.classList.remove('hidden');
  emptyState.classList.add('hidden');

  grid.innerHTML = '';
  
  // Анимация перелистывания страницы
  grid.classList.remove('loading-anim');
  void grid.offsetWidth; // Трюк для перезапуска CSS-анимации
  grid.classList.add('loading-anim');

  books.forEach(book => {
    const card = document.createElement('div');
    card.className = 'book-card';
    card.innerHTML = `
      <img class="book-cover" src="${book.coverImageUrl || 'https://via.placeholder.com/300x400?text=No+Cover'}" alt="Обложка ${book.title}" />
      <div class="book-info">
        <div class="book-title">${book.title}</div>
        <div class="book-author">${book.author}</div>
        <div class="book-meta">
          <span>${book.year}</span>
          <span>${book.genre}</span>
          <span>ISBN: ${book.isbn}</span>
        </div>
      </div>
      <div class="book-actions">
        <button class="btn-edit" onclick="event.stopPropagation(); editBook(${book.id})">✏️ Изменить</button>
        <button class="btn-delete" onclick="event.stopPropagation(); deleteBook(${book.id})">🗑️ Удалить</button>
      </div>
    `;

    // Клик по картинке или тексту открывает детальное окно
    card.querySelector('.book-cover').addEventListener('click', () => openDetailModal(book));
    card.querySelector('.book-info').addEventListener('click', () => openDetailModal(book));

    grid.appendChild(card);
  });
}

// Отрисовка пагинации
function renderPagination(totalPages) {
  const container = document.getElementById('pagination');
  container.innerHTML = '';
  if (totalPages <= 1) return;

  for (let i = 1; i <= totalPages; i++) {
    const btn = document.createElement('button');
    btn.textContent = i;
    if (i === currentPage) btn.classList.add('active');
    btn.addEventListener('click', () => {
      currentPage = i;
      loadBooks();
    });
    container.appendChild(btn);
  }
}

// Открытие детального просмотра
function openDetailModal(book) {
  document.getElementById('detailCover').src = book.coverImageUrl || 'https://via.placeholder.com/300x400?text=No+Cover';
  document.getElementById('detailTitle').textContent = book.title;
  document.getElementById('detailAuthor').textContent = book.author;
  document.getElementById('detailYear').textContent = book.year;
  document.getElementById('detailGenre').textContent = book.genre;
  document.getElementById('detailIsbn').textContent = book.isbn;

  const editBtn = document.getElementById('detailEditBtn');
  const deleteBtn = document.getElementById('detailDeleteBtn');

  // Очищаем старые обработчики событий (клон кнопки убирает старые listeners)
  const newEditBtn = editBtn.cloneNode(true);
  const newDeleteBtn = deleteBtn.cloneNode(true);
  editBtn.parentNode.replaceChild(newEditBtn, editBtn);
  deleteBtn.parentNode.replaceChild(newDeleteBtn, deleteBtn);

  newEditBtn.addEventListener('click', () => {
    document.getElementById('detailModal').classList.add('hidden');
    editBook(book.id);
  });

  newDeleteBtn.addEventListener('click', () => {
    document.getElementById('detailModal').classList.add('hidden');
    deleteBook(book.id);
  });

  document.getElementById('detailModal').classList.remove('hidden');
}

// Удаление книги
async function deleteBook(id) {
  if (!confirm('Вы уверены, что хотите удалить эту книгу?')) return;
  await fetch(`${apiBase}/${id}`, { method: 'DELETE' });
  loadBooks();
}

// Открытие модалки Добавления/Редактирования
function openModal(book = null) {
  const modal = document.getElementById('modal');
  const form = document.getElementById('bookForm');
  form.reset();
  document.getElementById('bookId').value = book ? book.id : '';
  document.getElementById('modalTitle').textContent = book ? 'Редактировать книгу' : 'Добавить книгу';
  
  if (book) {
    document.getElementById('title').value = book.title;
    document.getElementById('author').value = book.author;
    document.getElementById('year').value = book.year;
    document.getElementById('genre').value = book.genre;
    document.getElementById('isbn').value = book.isbn;
    document.getElementById('coverImageUrl').value = book.coverImageUrl || '';
  }
  
  modal.classList.remove('hidden');
}

// Закрытие модалки Добавления/Редактирования
function closeModal() {
  document.getElementById('modal').classList.add('hidden');
}

// Сохранение (Создание или Обновление)
async function saveBook(e) {
  e.preventDefault();
  const id = document.getElementById('bookId').value;
  
  const book = {
    title: document.getElementById('title').value,
    author: document.getElementById('author').value,
    year: parseInt(document.getElementById('year').value),
    genre: document.getElementById('genre').value,
    isbn: document.getElementById('isbn').value,
    coverImageUrl: document.getElementById('coverImageUrl').value || null,
  };

  const method = id ? 'PUT' : 'POST';
  const url = id ? `${apiBase}/${id}` : apiBase;

  const res = await fetch(url, {
    method,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(book),
  });

  if (res.ok) {
    closeModal();
    loadBooks();
  } else {
    // Если сервер вернул ошибку валидации (400), показываем её
    try {
      const errorData = await res.json();
      let errorMessage = "Ошибка при сохранении:\n";
      
      // Пытаемся вытащить текст ошибки из ответа сервера (Data Annotations)
      if (errorData.errors) {
          for (const key in errorData.errors) {
              errorMessage += errorData.errors[key].join('\n') + '\n';
          }
      } else {
          errorMessage += JSON.stringify(errorData);
      }
      alert(errorMessage);
    } catch (e) {
      alert("Ошибка при сохранении данных. Проверьте введенные значения.");
    }
  }
}

// Загрузка данных книги для редактирования
async function editBook(id) {
  const res = await fetch(`${apiBase}/${id}`);
  if (!res.ok) {
    alert("Не удалось загрузить данные книги");
    return;
  }
  const book = await res.json();
  openModal(book);
}