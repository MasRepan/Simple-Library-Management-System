# Simple Library Management
Aplikasi manajemen perpustakaan berbasis **Windows Forms (.NET 8)** dengan database **SQL Server**.
Project ini membantu admin perpustakaan untuk:
- login ke sistem
- mengelola data buku
- mengelola data mahasiswa
- memproses peminjaman dan pengembalian buku
- melihat riwayat status peminjaman buku
## Fitur Utama
- **Autentikasi Login**
  - Login menggunakan data dari tabel `login_table`.
- **Manajemen Buku**
  - Tambah buku baru (`NewBook`)
  - Lihat, cari, update, dan hapus buku
- **Manajemen Mahasiswa**
  - Tambah mahasiswa (`NewStudent`)
  - Lihat, cari, update, dan hapus mahasiswa
- **Peminjaman Buku**
  - Issue buku ke mahasiswa (`IRBook`)
  - Pembatasan maksimal peminjaman aktif per mahasiswa
- **Pengembalian Buku**
  - Menampilkan daftar buku yang belum dikembalikan
  - Update tanggal pengembalian (`book_return_date`)
- **Riwayat Peminjaman**
  - Menampilkan data buku yang masih dipinjam dan sudah dikembalikan
## Tech Stack
Project ini menggunakan database bernama `library` dengan tabel:
- `login_table`
- `NewBook`
- `NewStudent`
- `IRBook`
> Catatan: struktur kolom harus menyesuaikan query di source code.
### Contoh kolom minimal yang dipakai aplikasi
- `login_table`: `username`, `pass`
- `NewBook`: `b_id`, `b_name`, `b_author`, `b_publication`, `b_date`, `b_price`, `b_quantity`
- `NewStudent`: `student_id`, `student_name`, `student_enroll`, `student_departement`, `student_semester`, `student_email`, `student_contact`
- `IRBook`: `id`, `std_enroll`, `std_name`, `std_dep`, `std_sem`, `std_contact`, `std_email`, `book_name`, `book_issue_date`, `book_return_date`
## Konfigurasi Connection String
Di beberapa file, connection string masih hardcoded seperti:
`data source = PRINCEE\\SQLEXPRESS; database = library; integrated security=True`
Ganti `PRINCEE\\SQLEXPRESS` sesuai nama SQL Server kamu.
File yang perlu dicek antara lain:
- `Login Page/Login.cs`
- `Books/AddBooks.cs`
- `Books/ViewBook.cs`
- `Student/AddStudent.cs`
- `Student/ViewStudent.cs`
- `Issue Books/IssueBooks.cs`
- `Return Books/Returnbook.cs`
- `Complete Books/Completebook.cs`
## Catatan Pengembangan
- Sebagian query sudah menggunakan parameter, tapi masih ada query yang disusun dengan string concatenation.
- Untuk keamanan dan maintainability, disarankan migrasi seluruh query ke parameterized query.
- Disarankan memindahkan connection string ke file konfigurasi agar tidak hardcoded di banyak form.
