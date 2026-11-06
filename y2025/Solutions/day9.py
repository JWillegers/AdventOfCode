from copy import deepcopy

def parse() -> list:
    ret = []
    with open('y2025/Input/day9.txt', 'r') as file:
        file_body = file.read()
        if len(file_body) == 0:
            raise Exception("File is empty")
        lines = file_body.split('\n')
        for line in lines:
            s = line.split(',')
            ret.append((int(s[0]), int(s[1])))
    return ret

def solvePart1(input: list) -> str:
    input = sorted(input, key=lambda x:x[0])
    answer = 0
    for i in range(int(len(input)/2)):
        for j in range(len(input)-1,int(len(input)/2),-1):
            answer = max(answer, calcArea(input[i], input[j]))
    return str(answer)

def calcArea(p1: tuple, p2: tuple) -> int:
    xdif = abs(p1[0] - p2[0]) + 1
    ydif = abs(p1[1] - p2[1]) + 1
    return xdif*ydif

def filterList(p1: tuple, p2: tuple, list: list) -> list:
    ret = []
    for elem in list:
        if elem == p1 or elem == p2:
            continue

        zero = False
        one = False
        if p1[0] > p2[0]:
            zero = p2[0] <= elem[0] <= p1[0]
        else:
            zero = p1[0] <= elem[0] <= p2[0]
        if p1[1] > p2[1]:
            one = p2[1] <= elem[1] <= p1[1]
        else:
            one = p1[1] <= elem[1] <= p2[1]

        if zero and one:
            ret.append(elem)

    return ret

def solvePart2(input: list) -> str:
    answer = 0
    for i in range(len(input)-1):
        point1 = input[i]
        for j in range (i+1,len(input)-1):
            point2 = input[j]
            # heuristic: ignore lines
            if point1[0] == point2[0] or point1[1] == point2[1]:
                continue

            breakJ = False
            # check 1: no red tiles inside the square (excluding the edges)
            filteredPoints = filterList(point1, point2, input)
            for point in filteredPoints:
                # point does not share at least one coordinate with corners
                if not (point[0] == point1[0] or point[1] == point2[1] or \
                    point[0] == point2[0] or point[1] == point1[1]):
                    breakJ = True
                    break                
                
            if breakJ:
                break

            # check 2: everything is green or red
            if point1[0] <= point2[0] and point1[1] <= point2[1]:
                a = list(filter(lambda x: x[0] >= point1[0] and x[1] >= point1[1], input))
                b = list(filter(lambda x: x[0] <= point2[0] and x[1] <= point2[1], input))
            if point1[0] <= point2[0] and point1[1] >= point2[1]:
                a = list(filter(lambda x: x[0] >= point1[0] and x[1] <= point1[1], input))
                b = list(filter(lambda x: x[0] <= point2[0] and x[1] >= point2[1], input))
            if point1[0] >= point2[0] and point1[1] <= point2[1]:
                a = list(filter(lambda x: x[0] <= point1[0] and x[1] >= point1[1], input))
                b = list(filter(lambda x: x[0] >= point2[0] and x[1] <= point2[1], input))
            if point1[0] >= point2[0] and point1[1] >= point2[1]:
                a = list(filter(lambda x: x[0] <= point1[0] and x[1] <= point1[1], input))
                b = list(filter(lambda x: x[0] >= point2[0] and x[1] >= point2[1], input))

            if len(a) > 1 and len(b) > 1:
                answer = max(answer, calcArea(point1, point2))
    return str(answer)

if __name__ == '__main__':
    input = parse()
    print('part1:', solvePart1(deepcopy(input)))
    print('part2:', solvePart2(input))