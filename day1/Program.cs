int passwd = 0;
int start = 50;
int position = start;

string[] instructions = File.ReadAllLines("../../../input.txt");
Console.WriteLine(position);
foreach (string inst in instructions)
{
    switch (inst[0])
    {
        case 'L':
            Console.WriteLine(inst);
            string[] partsL = inst.Split('L');
            int movementL = Int32.Parse(partsL[1]) % 100;
            position -= movementL;
            if(position < 0)
            {
                position = 100 + position;
            }
            if (position == 0)
            {
                passwd++;
            }
            Console.WriteLine(position);
            break;
        case 'R':
            Console.WriteLine(inst);
            string[] partsR = inst.Split('R');
            int movementR = Int32.Parse(partsR[1]) % 100;
            position += movementR;
            if (position >= 100)
            {
                position -= 100;
            }
            if (position == 0)
            {
                passwd++;
            }
            Console.WriteLine(position);
            break;
    }
}
Console.WriteLine($"Password: {passwd}");
