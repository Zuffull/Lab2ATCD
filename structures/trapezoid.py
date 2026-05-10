# Лабораторна робота 1.2
# Хеш-таблиця
# Варіант 11

import math
import random

random.seed(42)


# ------------ ТРАПЕЦІЯ ------------

class Trapezoid:

    def __init__(self, ax, ay, bx, by, cx, cy, dx, dy):

        self.ax = ax
        self.ay = ay

        self.bx = bx
        self.by = by

        self.cx = cx
        self.cy = cy

        self.dx = dx
        self.dy = dy

    def dist(self, x1, y1, x2, y2):

        return math.sqrt((x2 - x1) ** 2 + (y2 - y1) ** 2)

    def perimeter(self):

        ab = self.dist(self.ax, self.ay, self.bx, self.by)
        bc = self.dist(self.bx, self.by, self.cx, self.cy)
        cd = self.dist(self.cx, self.cy, self.dx, self.dy)
        da = self.dist(self.dx, self.dy, self.ax, self.ay)

        return round(ab + bc + cd + da, 2)

    def area(self):

        s = (
            self.ax * self.by +
            self.bx * self.cy +
            self.cx * self.dy +
            self.dx * self.ay -
            self.ay * self.bx -
            self.by * self.cx -
            self.cy * self.dx -
            self.dy * self.ax
        )

        return round(abs(s) / 2, 2)

    def key(self):

        return int(self.perimeter())


# ------------ ВИПАДКОВА ТРАПЕЦІЯ ------------

def random_trapezoid():

    x1 = random.randint(0, 5)
    x2 = x1 + random.randint(4, 8)

    y1 = random.randint(0, 5)
    y2 = y1 + random.randint(2, 5)

    offset = random.randint(1, 3)

    return Trapezoid(
        x1, y1,
        x2, y1,
        x2 - offset, y2,
        x1 + offset, y2
    )