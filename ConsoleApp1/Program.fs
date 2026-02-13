// For more information see https://aka.ms/fsharp-console-apps
let rec sum number = 
    if(number = 0) then 0
    else number % 10 + sum (number/10)

let rec sumd number = 
    if(number = 0) then 0
    else 
        let y = sumd (number/10)
        y + (number%10)

let rec mind number min = 
    let mutable newmin = min
    if number = 0 then newmin
    else 
    if min>(number%10) then
        newmin <- (number%10)
    mind (number/10) newmin

let rec minr number = 
    if (number<10) then
        number
    else
        let mutable min = minr(number/10)
        let digit = number%10
        if (min > digit) then
            min <- digit
        min


printfn "Введите число: "
let str = System.Console.ReadLine();
let num = int(str)
printfn $"Сумма цифр числа (спуск): {sum num}" 
printfn $"Сумма цифр числа (возврат): {sumd num}" 

let mutable min = 9
printfn$"Минимальаня цифра числа (спуск): {mind num min}"
printfn $"Минимальная цифра числа (возврат): {minr num}"