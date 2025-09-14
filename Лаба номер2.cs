Console.WriteLine("Введите X:");
double X = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите Y:");
double Y = Convert.ToDouble(Console.ReadLine());
if (X == 0 && Y == 0) {
    Console.WriteLine("Вначале координат.");
}
else if (X == 0){
    Console.WriteLine("На оси Y.");
}
else if (Y == 0){
    Console.WriteLine("На оси X.");
}
else if (Y > 0 && X > 0){
    Console.WriteLine("В 1 угле.");
}
else if (Y > 0 && X < 0){
    Console.WriteLine("Во 2 угле.");
}
else if (Y <  0 && X < 0){
    Console.WriteLine("В 3 угле.");
}
else{
    Console.WriteLine("В 4 угле.");
}
