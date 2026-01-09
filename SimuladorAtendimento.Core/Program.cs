using SimuladorAtendimento.Core;

Fila filaClientes = new Fila(5);

const short ANO = 2025;
const byte MES = 9;
const byte DIA = 1;

// FORMATO DE ENTRADA: "ANO-MÊS-DIA-HORA-MINUTO-SEGUNDO"
Cliente cliente01 = new Cliente("C1", new DateTime(ANO, MES, DIA, 8, 32, 39));
Cliente cliente02 = new Cliente("C2", new DateTime(ANO, MES, DIA, 8, 42, 21));
Cliente cliente03 = new Cliente("C3", new DateTime(ANO, MES, DIA, 8, 15, 3));

filaClientes.EntrarNaFila(cliente01);
filaClientes.EntrarNaFila(cliente02);
filaClientes.EntrarNaFila(cliente03);

filaClientes.ChamarProximo();
filaClientes.ChamarProximo();

Cliente cliente04 = new Cliente("C4", new DateTime(ANO, MES, DIA, 9, 1, 45));

filaClientes.EntrarNaFila(cliente04);

Console.WriteLine($"O próximo cliente é: {filaClientes.VerProximo()}");

filaClientes.EntrarNaFila(cliente01);
filaClientes.EntrarNaFila(cliente02);

Console.WriteLine($"O próximo cliente é: {filaClientes.VerProximo()}");