import numpy as np

# Симуляция маски (человек в центре)
mask = np.zeros((480, 640), dtype=np.uint8)
mask[100:400, 200:440] = 255  # Человек в центре

coords = np.column_stack(np.where(mask > 0))
print('coords shape:', coords.shape)
print('Первые 5 coords (y, x):', coords[:5])

y_min, x_min = coords.min(axis=0)
y_max, x_max = coords.max(axis=0)

print(f'y_min={y_min}, y_max={y_max}')
print(f'x_min={x_min}, x_max={x_max}')

chest_y_start = y_min + (y_max - y_min) * 0.15
chest_y_end = y_min + (y_max - y_min) * 0.45
chest_x_start = x_min + (x_max - x_min) * 0.25
chest_x_end = x_min + (x_max - x_min) * 0.75

bbox = [
    int(chest_x_start),
    int(chest_y_start),
    int(chest_x_end - chest_x_start),
    int(chest_y_end - chest_y_start)
]

print(f'BBox: {bbox}')
print(f'  x={bbox[0]}, y={bbox[1]}, w={bbox[2]}, h={bbox[3]}')

# Теперь проверим для реальной ситуации - человек слева
mask2 = np.zeros((480, 640), dtype=np.uint8)
mask2[80:380, 50:290] = 255  # Человек слева

coords2 = np.column_stack(np.where(mask2 > 0))
y_min2, x_min2 = coords2.min(axis=0)
y_max2, x_max2 = coords2.max(axis=0)

chest_y_start2 = y_min2 + (y_max2 - y_min2) * 0.15
chest_y_end2 = y_min2 + (y_max2 - y_min2) * 0.45
chest_x_start2 = x_min2 + (x_max2 - x_min2) * 0.25
chest_x_end2 = x_min2 + (x_max2 - x_min2) * 0.75

bbox2 = [
    int(chest_x_start2),
    int(chest_y_start2),
    int(chest_x_end2 - chest_x_start2),
    int(chest_y_end2 - chest_y_start2)
]

print(f'\nЧеловек слева:')
print(f'BBox: {bbox2}')
print(f'  x={bbox2[0]}, y={bbox2[1]}, w={bbox2[2]}, h={bbox2[3]}')
