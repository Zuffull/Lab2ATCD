# ------------ MAIN ------------

from structures.hash_table import HashTable
from structures.trapezoid import random_trapezoid


print("Лабораторна 1.2")
print()

ht = HashTable(7)

for i in range(10):

    t = random_trapezoid()

    ht.insert(t)

print("Таблиця до видалення:")

ht.show()

limit = 12

deleted = ht.delete_less_area(limit)

print("\nВидалено елементів:", deleted)

print("\nТаблиця після видалення:")

ht.show()