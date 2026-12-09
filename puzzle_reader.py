import cv2
import math
import time
import numpy as np
import serial

CAMERA_NUMBER = 0
PORT = "/dev/cu.usbmodem101"


def find_pink_shapes(frame):
    hsv = cv2.cvtColor(frame, cv2.COLOR_BGR2HSV)

    # Look only for pink pixels.
    pink1 = cv2.inRange(
        hsv,
        np.array([140, 45, 60]),
        np.array([179, 255, 255]),
    )
    pink2 = cv2.inRange(
        hsv,
        np.array([0, 45, 60]),
        np.array([10, 255, 255]),
    )
    mask = cv2.bitwise_or(pink1, pink2)

    # Remove small bits of color noise.
    kernel = np.ones((3, 3), np.uint8)
    mask = cv2.morphologyEx(mask, cv2.MORPH_OPEN, kernel)

    contours, _ = cv2.findContours(
        mask, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE
    )

    shapes = []
    frame_area = frame.shape[0] * frame.shape[1]

    for contour in contours:
        area = cv2.contourArea(contour)

        if area < 300 or area > frame_area * 0.25:
            continue

        perimeter = cv2.arcLength(contour, True)
        if perimeter == 0:
            continue

        polygon = cv2.approxPolyDP(contour, 0.04 * perimeter, True)
        x, y, width, height = cv2.boundingRect(contour)
        ratio = width / float(height)

        shape_name = ""

        # Separate upright and upside-down triangles.
        if len(polygon) == 3 and cv2.isContourConvex(polygon):
            vertex_y_values = sorted(
                int(point[0][1]) for point in polygon
            )

            top_gap = vertex_y_values[1] - vertex_y_values[0]
            bottom_gap = vertex_y_values[2] - vertex_y_values[1]

            if top_gap > height * 0.18:
                shape_name = "upright_triangle"
            elif bottom_gap > height * 0.18:
                shape_name = "inverted_triangle"

        # A square has four corners and similar width and height.
        elif (
            len(polygon) == 4
            and cv2.isContourConvex(polygon)
            and 0.7 <= ratio <= 1.3
        ):
            shape_name = "square"

        # A circle has a smooth outline.
        else:
            circularity = 4 * math.pi * area / (perimeter * perimeter)

            if 0.7 <= ratio <= 1.3 and circularity > 0.75:
                shape_name = "circle"

        if shape_name:
            shapes.append({
                "name": shape_name,
                "box": (x, y, width, height),
                "center_y": y + height / 2,
            })

    return shapes, mask


def has_correct_sequence(shapes):
    # Read recognized shapes from left to right.
    ordered_shapes = sorted(
        shapes,
        key=lambda shape: shape["box"][0] + shape["box"][2] / 2
    )

    # The exact correct order.
    expected_order = [
        "upright_triangle",
        "circle",
        "square",
        "inverted_triangle",
    ]

    names = [shape["name"] for shape in ordered_shapes]

    if names != expected_order:
        return False

    # Check that each shape is next to the one after it.
    for i in range(len(ordered_shapes) - 1):
        first = ordered_shapes[i]
        second = ordered_shapes[i + 1]

        first_x, first_y, first_w, first_h = first["box"]
        second_x, second_y, second_w, second_h = second["box"]

        same_row = (
            abs(first["center_y"] - second["center_y"])
            < max(first_h, second_h)
        )

        gap = second_x - (first_x + first_w)
        close_together = -10 <= gap <= max(first_w, second_w) * 2

        if not same_row or not close_together:
            return False

    return True


# Connect to the Arduino. Close Serial Monitor before running this program.
try:
    arduino = serial.Serial(PORT, 9600, timeout=1)
except serial.SerialException as error:
    raise SystemExit(
        f"Could not connect to the Arduino. Check PORT and close Serial Monitor.\n{error}"
    )

# The Arduino restarts when Python opens the port.
time.sleep(2)

camera = cv2.VideoCapture(CAMERA_NUMBER)

if not camera.isOpened():
    arduino.close()
    raise SystemExit("Could not open the camera. Try CAMERA_NUMBER = 1.")

solved = False
last_print_time = 0
last_sent = None

print(
    "Looking for: upright triangle, circle, square, inverted triangle..."
)

try:
    while True:
        success, frame = camera.read()

        if not success:
            print("Could not read from the camera.")
            break

        # Flip the view left-to-right.
        frame = cv2.flip(frame, 1)

        if not solved:
            shapes, pink_mask = find_pink_shapes(frame)

            if has_correct_sequence(shapes):
                solved = True
                message = "CORRECT"
                color = (0, 150, 0)
                result = "CORRECT"
                print("CORRECT — stopped checking shapes.", flush=True)

                # Keep the camera window open, but close the mask preview.
                try:
                    cv2.destroyWindow("Pink color detected")
                except cv2.error:
                    pass
            else:
                message = "INCORRECT"
                color = (0, 0, 200)
                result = "INCORRECT"

                # Print INCORRECT once per second while checking.
                now = time.time()
                if now - last_print_time >= 1:
                    print("INCORRECT", flush=True)
                    last_print_time = now

                cv2.imshow("Pink color detected", pink_mask)

            # Draw boxes and labels around recognized pink shapes.
            for shape in shapes:
                x, y, width, height = shape["box"]

                cv2.rectangle(
                    frame,
                    (x, y),
                    (x + width, y + height),
                    (255, 0, 0),
                    2,
                )
                cv2.putText(
                    frame,
                    shape["name"],
                    (x, y - 8),
                    cv2.FONT_HERSHEY_SIMPLEX,
                    0.7,
                    (255, 0, 0),
                    2,
                )
        else:
            # Keep the camera live, but stop checking shapes.
            message = "CORRECT"
            color = (0, 150, 0)
            result = "CORRECT"

        # Tell the Arduino when the result changes.
        if result != last_sent:
            arduino.write((result + "\n").encode())
            last_sent = result

        cv2.putText(
            frame,
            message,
            (20, 40),
            cv2.FONT_HERSHEY_SIMPLEX,
            1,
            color,
            3,
        )

        cv2.imshow("Shape camera", frame)

        # Press Q to close the camera.
        if cv2.waitKey(1) & 0xFF == ord("q"):
            break

finally:
    try:
        arduino.write(b"WAIT\n")
        arduino.close()
    except serial.SerialException:
        pass

    camera.release()
    cv2.destroyAllWindows()
