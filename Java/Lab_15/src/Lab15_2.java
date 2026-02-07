import java.util.Scanner;

public class Lab15_2 {

    public static void run() {
        Scanner sc = new Scanner(System.in);

        System.out.print("Enter N: ");
        int N = sc.nextInt();

        System.out.print("Enter k: ");
        int k = sc.nextInt();

        double s1 = sumWhile(N, k);
        double s2 = sumDoWhile(N, k);
        double s3 = sumForInc(N, k);
        double s4 = sumForDec(N, k);

        System.out.println("while    = " + s1);
        System.out.println("do while = " + s2);
        System.out.println("for i++  = " + s3);
        System.out.println("for i--  = " + s4);
    }

    static double sumWhile(int N, int k) {
        double sum = 0;
        int i = k;
        while (i <= N) {
            sum += (double)(i * i) / (k * k + N * N);
            i++;
        }
        return sum;
    }

    static double sumDoWhile(int N, int k) {
        double sum = 0;
        int i = k;
        do {
            sum += (double)(i * i) / (k * k + N * N);
            i++;
        } while (i <= N);
        return sum;
    }

    static double sumForInc(int N, int k) {
        double sum = 0;
        for (int i = k; i <= N; i++)
            sum += (double)(i * i) / (k * k + N * N);
        return sum;
    }

    static double sumForDec(int N, int k) {
        double sum = 0;
        for (int i = N; i >= k; i--)
            sum += (double)(i * i) / (k * k + N * N);
        return sum;
    }
}
