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

- C#
- .NET 8 (`net8.0-windows`)
- Windows Forms
- SQL Server (`System.Data.SqlClient`)

## Persyaratan

Sebelum menjalankan aplikasi, pastikan sudah ada:

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- SQL Server (contoh: SQL Server Express)
- Visual Studio 2022 / VS Code / Cursor (opsional, untuk development)

## Setup Database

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

## Menjalankan Aplikasi

### Via CLI

```bash
dotnet restore
dotnet run
```

### Via Visual Studio

1. Buka file project `Library.csproj`
2. Set startup project ke `Library`
3. Jalankan dengan `F5`

Saat aplikasi dibuka, form pertama yang tampil adalah halaman login.

## Struktur Folder Singkat

- `Books/` : Form terkait buku
- `Student/` : Form terkait mahasiswa
- `Issue Books/` : Form peminjaman
- `Return Books/` : Form pengembalian
- `Complete Books/` : Form riwayat pinjaman
- `Dashboard/` : Halaman utama setelah login
- `Login Page/` : Halaman login

## Catatan Pengembangan

- Sebagian query sudah menggunakan parameter, tapi masih ada query yang disusun dengan string concatenation.
- Untuk keamanan dan maintainability, disarankan migrasi seluruh query ke parameterized query.
- Disarankan memindahkan connection string ke file konfigurasi agar tidak hardcoded di banyak form.

## Lisensi

Belum ada lisensi resmi di repo ini.  
Jika ingin open-source publik, kamu bisa menambahkan lisensi seperti MIT.
