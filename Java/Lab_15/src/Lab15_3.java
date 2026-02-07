import java.util.Scanner;

public class Lab15_3 {

    public static void run() {
        Scanner sc = new Scanner(System.in);

        System.out.print("Enter X_start: ");
        double xStart = sc.nextDouble();

        System.out.print("Enter X_end: ");
        double xEnd = sc.nextDouble();

        System.out.print("Enter dX: ");
        double dx = sc.nextDouble();

        System.out.println("\n   x\t\t y");
        System.out.println("----------------------------");

        for (double x = xStart; x <= xEnd; x += dx) {
            double y = calculate(x);
            System.out.printf("%.4f\t %.6f%n", x, y);
        }
    }

    static double calculate(double x) {
        double f;

        if (x <= 0)
            f = Math.log(Math.abs(Math.sin(x))) + Math.pow(x, 7);
        else if (x <= 3)
            f = 1 / Math.tan(Math.abs(x + 1) / 2);
        else
            f = 3 * x - Math.pow(x, 5);

        return 1 + 9 * x + f;
    }
}
