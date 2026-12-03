# numeros-de-erdos-woods

Os números de Erdős–Woods em C# (.NET 8), sem dependência nenhuma: todo k até 3.000
decidido por uma busca de coberturas por primos, o menor começo de cada intervalo pelo
teorema chinês do resto, e um juiz que testa todo começo possível, número por número.

## O que é

Um intervalo de inteiros consecutivos `a, a + 1, ..., a + k` em que **todo** número do meio
tem um fator em comum com uma das pontas. O comprimento `k` é um **número de Erdős–Woods**
quando um intervalo assim existe. O primeiro é 16, e o menor começo é 2184:

```
2184 = 2³ x 3 x 7 x 13        2200 = 2³ x 5² x 11
2185 = 5 x 19 x 23            fator 5 em comum com 2200
2186 = 2 x 1093               fator 2 em comum com as duas
2187 = 3^7                    fator 3 em comum com 2184
...                           e assim até 2199
```

## Os quatro achados

- **Até 3.000 são 655, e a lista bate com o b-file da A059756.** A conferência é a
  impressão digital (quantidade, soma e hash) da lista até 400, 1.000, 2.000 e 3.000. Para
  cada um dos 655, o `a` que sai da busca foi conferido por mdc, número por número, no
  intervalo inteiro.
- **Só dois são ímpares até 3.000: 903 e 2.545.** Os outros 653 são pares.
- **Os doze menores começos batem com a A059757, de 2.184 a um número de 29 algarismos.**
  Para k = 86 o menor `a` é 92.274.830.076.590.427.944.007.586.984. A busca acha cada um olhando
  de 2 a 64 folhas, e o juiz confere o intervalo por mdc.
- **Num período inteiro, quase nenhum começo serve.** A resposta só depende de `a` módulo o
  produto dos primos menores que k. Para k = 16, de 30.030 começos só 2 servem (2.184 e o
  espelho dele, 27.830); para k = 22, 2 de 9.699.690; para k = 24, nenhum de 223.092.870.

## A busca

Só os primos menores que k importam: um primo `p >= k` não divide nenhum `i` de 1 a k - 1.
Para cada primo `p < k` a busca decide uma de três coisas:

- `p` divide `a`, e então cobre os `i` múltiplos de `p`;
- `p` divide `a + k`, e então cobre os `i` com `i = k (mod p)`;
- nenhum dos dois.

Os dois lados juntos só se `p` divide `k`, e aí cobrem o mesmo conjunto. A busca pega o `i`
ainda descoberto com menos opções e abre um ramo por opção; no ramo da opção `j`, as opções
anteriores ficam proibidas, para cada escolha aparecer num ramo só. Escolhidos os primos, o
`a` sai do teorema chinês do resto.

Para o menor `a`, a busca não para na primeira folha: olha todas, e o menor dos `a` das
folhas é o menor de todos, porque todo `a` que serve cai em exatamente uma folha e é maior ou
igual ao `a` dela.

## Quanto custa

| até | quantos | ímpares | nós dos que são | nós dos que não são | tempo |
|---|---|---|---|---|---|
| 400 | 78 | nenhum | 3.389 | 8.790 | 0,1 s |
| 1.000 | 215 | 903 | 20.071 | 49.374 | 0,7 s |
| 2.000 | 431 | 903 | 74.284 | 203.116 | 3,0 s |
| 3.000 | 655 | 903, 2.545 | 165.690 | 447.306 | 25 s |

Provar que não existe custa mais que achar: os k que não são gastam perto de 2,7 vezes os
nós dos que são.

## Os menores começos

| k | menor a | folhas |
|---|---|---|
| 16 | 2.184 | 2 |
| 22 | 3.521.210 | 2 |
| 34 | 47.563.752.566 | 2 |
| 36 | 12.913.165.320 | 8 |
| 46 | 21.653.939.146.794 | 4 |
| 56 | 172.481.165.966.593.120 | 4 |
| 64 | 808.852.298.577.787.631.376 | 4 |
| 66 | 91.307.018.384.081.053.554 | 32 |
| 70 | 1.172.783.000.213.391.981.960 | 32 |
| 76 | 26.214.699.169.906.862.478.864 | 8 |
| 78 | 27.070.317.575.988.954.996.883.440 | 64 |
| 86 | 92.274.830.076.590.427.944.007.586.984 | 8 |

## O juiz

`Juiz.cs` não escolhe primo nenhum. Para decidir um k sem a busca, ele testa todo `a` de 1 ao
período (o produto dos primos menores que k) e confere cada número do intervalo. Até k = 22
ele concorda com a busca em todo k, e em k = 24 confirma que não há nenhum. Para 16 e 22 ele
também acha o menor `a` andando de 1 em 1 e calculando mdc: 2.184 e 3.521.210.

## O que as medidas me corrigiram

- **Mandei a lista até 5.000 sem medir o crescimento antes.** Passou de 10 minutos e foi
  parada. Medindo depois, 1.500 sai em 1,3 s, 2.000 em 3 s e 3.000 em 25 s: o custo cresce
  depressa com k, porque cada nó varre o intervalo inteiro atrás do `i` mais apertado. A lista
  ficou em 3.000.

A busca bateu com a OEIS e com o juiz na primeira rodada. Por isso a bateria também tem
casos de cabeça, como o 2.183, que não serve, e o espelho do 2.184.

## Rodar

```bash
dotnet test testes/ErdosWoods.Testes/ErdosWoods.Testes.csproj -c Release --filter "Category!=Pesado"
dotnet test testes/ErdosWoods.Testes/ErdosWoods.Testes.csproj -c Release --filter "Category=Pesado"
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- lista 400
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- menores 46
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- juiz 22
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- tudo   # 3.000, 86 e o juiz até 24
```

## Mapa

| arquivo | o que faz |
|---|---|
| `src/ErdosWoods/Cobertura.cs` | a busca de coberturas e o teorema chinês do resto |
| `src/ErdosWoods/Juiz.cs` | mdc no intervalo, força bruta no período, as impressões da OEIS |
| `src/ErdosWoods/Medidas.cs` | a lista, os menores começos, a conferência |
| `ferramentas/Medidor` | imprime as tabelas deste README |
| `testes/ErdosWoods.Testes/MedidasTestes.cs` | os números acima, presos |

17 testes (14 na bateria rápida e 3 pesados). MIT.
