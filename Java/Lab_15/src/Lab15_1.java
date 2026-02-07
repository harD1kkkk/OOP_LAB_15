import java.util.Scanner;

public class Lab15_1 {

    public static void run() {
        Scanner sc = new Scanner(System.in);

        System.out.print("Enter x: ");
        double x = sc.nextDouble();

        double y1 = calculateFull(x);
        double y2 = calculateShort(x);

        System.out.println("y (full if/else) = " + y1);
        System.out.println("y (ternary)     = " + y2);
    }

    static double calculateFull(double x) {
        double f;

        if (x <= 0)
            f = Math.log(Math.abs(Math.sin(x))) + Math.pow(x, 7);
        else if (x <= 3)
            f = 1 / Math.tan(Math.abs(x + 1) / 2);
        else
            f = 3 * x - Math.pow(x, 5);

        return 1 + 9 * x + f;
    }

    static double calculateShort(double x) {
        double f =
                x <= 0
                        ? Math.log(Math.abs(Math.sin(x))) + Math.pow(x, 7)
                        : x <= 3
                        ? 1 / Math.tan(Math.abs(x + 1) / 2)
                        : 3 * x - Math.pow(x, 5);

        return 1 + 9 * x + f;
    }
}
