# ------------ ХЕШ-ТАБЛИЦЯ ------------

from structures.trapezoid import Trapezoid


class HashTable:

    def __init__(self, size):

        self.size = size
        self.table = []

        for i in range(size):
            self.table.append([])

    def hash_func(self, key):

        return key % self.size

    def insert(self, trapezoid):

        index = self.hash_func(trapezoid.key())

        self.table[index].append(trapezoid)

    def show(self):

        print("\nХеш-таблиця:\n")

        for i in range(self.size):

            print(i, end=" : ")

            if len(self.table[i]) == 0:

                print("-")

            else:

                for item in self.table[i]:

                    print(
                        f"[P={item.perimeter()} S={item.area()}]",
                        end=" "
                    )

                print()

    def delete_less_area(self, value):

        count = 0

        for i in range(self.size):

            new_bucket = []

            for item in self.table[i]:

                if item.area() >= value:
                    new_bucket.append(item)

                else:
                    count += 1

            self.table[i] = new_bucket

        return count