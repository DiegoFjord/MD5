namespace MD5;
class Mainclass {
    
    public static void Main(string[] args) {
        string? hashMe;
        Console.WriteLine("Type string to hash (Limit 64bytes)");
        while ((hashMe = Console.ReadLine()) != null) {

            uint[] kSet = { 0xd76aa478, 0xe8c7b756, 0x242070db, 0xc1bdceee,
                        0xf57c0faf, 0x4787c62a, 0xa8304613, 0xfd469501,
                        0x698098d8, 0x8b44f7af, 0xffff5bb1, 0x895cd7be,
                        0x6b901122, 0xfd987193, 0xa679438e, 0x49b40821,
                        0xf61e2562, 0xc040b340, 0x265e5a51, 0xe9b6c7aa,
                        0xd62f105d, 0x02441453, 0xd8a1e681, 0xe7d3fbc8,
                        0x21e1cde6, 0xc33707d6, 0xf4d50d87, 0x455a14ed,
                        0xa9e3e905, 0xfcefa3f8, 0x676f02d9, 0x8d2a4c8a,
                        0xfffa3942, 0x8771f681, 0x6d9d6122, 0xfde5380c,
                        0xa4beea44, 0x4bdecfa9, 0xf6bb4b60, 0xbebfbc70,
                        0x289b7ec6, 0xeaa127fa, 0xd4ef3085, 0x04881d05,
                        0xd9d4d039, 0xe6db99e5, 0x1fa27cf8, 0xc4ac5665,
                        0xf4292244, 0x432aff97, 0xab9423a7, 0xfc93a039,
                        0x655b59c3, 0x8f0ccc92, 0xffeff47d, 0x85845dd1,
                        0x6fa87e4f, 0xfe2ce6e0, 0xa3014314, 0x4e0811a1,
                        0xf7537e82, 0xbd3af235, 0x2ad7d2bb, 0xeb86d391,};

            int[] shifts = {7, 12, 17, 22,  7, 12, 17, 22,  7, 12, 17, 22,  7, 12, 17, 22,
                        5,  9, 14, 20,  5,  9, 14, 20,  5,  9, 14, 20,  5,  9, 14, 20,
                        4, 11, 16, 23,  4, 11, 16, 23,  4, 11, 16, 23,  4, 11, 16, 23,
                        6, 10, 15, 21,  6, 10, 15, 21,  6, 10, 15, 21,  6, 10, 15, 21};

            //set array to 512 bits
            byte[] bytearr = new byte[64];
            //set the string
            for (int i = 0; i < hashMe.Length; i++) {
                bytearr[i] = (byte)hashMe[i];
            }
            //add 1 for padding
            bytearr[hashMe.Length] = 128;

            //add the length
            bytearr[56] = (byte)(hashMe.Length * 8);

            //convert into uint array
            uint[] buffer = new uint[16];

            for (int i = 0; i < 16; i++) {
                buffer[i] = BitConverter.ToUInt32(bytearr, i * 4);
            }

            for (int i = 0; i < 16; i++) {
                //Console.Write(buffer[i] + ",");
            }
            uint a0 = 0x67452301;  // a0
            uint b0 = 0xefcdab89;  // b0
            uint c0 = 0x98badcfe;  // c0
            uint d0 = 0x10325476;  // d0


            uint A = a0;
            uint B = b0;
            uint C = c0;
            uint D = d0;
            //do the operations now
            for (int i = 0; i < 64; i++) {
                uint function = 0;
                int index = 0;
                //do the operation on b now
                if (i >= 48) {
                    function = C ^ (B | (~D));
                    index = (7 * i) & 0x0F;   // a0 + func + input[inDex]

                } else if (i >= 32) {
                    function = B ^ C ^ D;
                    index = ((3 * i + 5)) & 0x0F;   // a0 + func + input[inDex]

                } else if (i >= 16) {
                    function = (D & B) | ((~D) & C);
                    index = ((5 * i) + 1) & 0x0F;   // a0 + func + input[inDex]

                } else if (i >= 0) {
                    function = (B & C) | ((~B) & D); //a0 + func
                    index = i;   // a0 + func + input[inDex]

                }
                //other if loops
                uint temp = function + A + buffer[index] + kSet[i]; //a0 + func + input[index]+k[i]
                temp = (temp << shifts[i]) | (temp >> (32 - shifts[i]));
                temp += B;

                A = D;
                D = C;
                C = B;

                B = temp;     //rotate(a0 + func + input[index] + k[i])
            }
            //reassign the values
            A += a0;
            B += b0;
            C += c0;
            D += d0;
            byte[] finalbits = new byte[16];
            for (int i = 0; i < 4; i++) {
                finalbits[i] = (byte)(A >> i * 8);
            }
            Console.Write(BitConverter.ToString(finalbits, 0, 4) + "-");

            for (int i = 0; i < 4; i++) {
                finalbits[i] = (byte)(B >> i * 8);
            }
            Console.Write(BitConverter.ToString(finalbits, 0, 4) + "-");

            for (int i = 0; i < 4; i++) {
                finalbits[i] = (byte)(C >> i * 8);
            }
            Console.Write(BitConverter.ToString(finalbits, 0, 4) + "-");

            for (int i = 0; i < 4; i++) {
                finalbits[i] = (byte)(D >> i * 8);
            }
            Console.WriteLine(BitConverter.ToString(finalbits, 0, 4));

			//write out the hash portions
			//Console.WriteLine();
			//Console.WriteLine(A);
			//Console.WriteLine(B);
			//Console.WriteLine(C);
			//Console.WriteLine(D);
			Console.WriteLine("Type string to hash (Limit 64bytes)");
        }
	}
}