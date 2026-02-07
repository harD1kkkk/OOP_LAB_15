import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Choose task:");
        System.out.println("1 - Lab15_1");
        System.out.println("2 - Lab15_2");
        System.out.println("3 - Lab15_3");

        int choice = sc.nextInt();

        switch (choice) {
            case 1 -> Lab15_1.run();
            case 2 -> Lab15_2.run();
            case 3 -> Lab15_3.run();
            default -> System.out.println("Invalid choice");
        }
    }
}
