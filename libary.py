class Book:
    def __init__(self, title, author):
        self.title = title
        self.author = author
        self.available = True


class Member:
    def __init__(self, name):
        self.name = name


class Loan:
    def __init__(self, book, member):
        self.book = book
        self.member = member
        book.available = False
        print(f"{member.name} borrowed '{book.title}'")

    def return_book(self):
        self.book.available = True
        print(f"{self.member.name} returned '{self.book.title}'")


book = Book("Pan Tadeusz", "Adam Mickiewicz")
member = Member("Anna")

loan = Loan(book, member)
print("Available:", book.available)

loan.return_book()
print("Available:", book.available)
