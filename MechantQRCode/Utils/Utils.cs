using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Linq;
using System.Web;
using System.Security.Cryptography;
using System.Globalization;
using System.Web.WebPages;
using System.Text.RegularExpressions;
using System.Text;

namespace MechantQRCode.Utils
{
    public class Utils
    {
        public static string Decrypt(string data)
        {
            CspParameters cspParams = new CspParameters { ProviderType = 1 };
            RSACryptoServiceProvider rsaProvider = new RSACryptoServiceProvider();

            //var privateKey = ConfigurationManager.AppSettings("encrp_key");
            var sr = new System.IO.StringReader("<RSAParameters xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><Exponent>AQAB</Exponent><Modulus>quiugN6mW6EsNIxDAVtFovN1yGHEaQNybzkgmBp+hbgfS5knFsMcPMRNE1NqM6fOLwnJue43PouBAIkdvVNfg6sKMeJpg2Lc8LyXjtSr0xnOR0JFxwHrPQGxw33G0oKdi7wFlhZYQvCdNNe59dS2uKuYx0PKgVJlcrdZdwYqdOdUTFcbt1U2WFLfjLdS5wph0CiNxMyfSbSoQzmTKsMeg4QKRO/ZZCVLjoOdhJdpAgrUL3nnLu5w90BDJDtR0AJoAbX0gi0daIh/XqU3+XRbLTPaWmpkHjGFpiN5PtOxwLr2uFrqw9sGH3aLUfGCNGGsdZKipacF5GcncRrv5rUFcQ==</Modulus> <P>zynFirf6vfGdtJlrkkbyNJ5tS3suOuD7xNWjMoKruzanihpLTNyPkxW6nGHogcaBomJLB1zyqemxt6xbLpgBN/WCLXDtJJEzONqOcPXNvqBRzqe0eAD8M4ugxfMjxYCt3hO0yRQhiHlZd1YuRvVBQiSGJy3zoi4Re51EPTMYZf0=</P> <Q>0zL6RWZAweFPfvl9PaH6g+YnIl2ude955urAsrEhBniNbNnlaXmIQRM1wh1qiid6AFMl8DDSSCBvhEz0twMX9rSVPh7UxBNH0y1Ka6A38qI4IyZ5WxLnz7c3rejPQKaEDdNImu7JPijl5QzoybewHckBdhRn6SEKTZWak41B/YU=</Q>  <DP>XXYsACR2xEEAdF0PEgRd+21KQ9aECd482BXGNeCMF79VoNGyDTAouiQAd9MYMYxcKeWMkfrWI+Ah5Iqm7IN5cUSbAWNEKc40PL8lqkLLGuh7X+97VPSk06B33TaPeehPCLT9SAaEBm0w9szzveGiGnQd7gkmNJHyI0HVaoLlzAU=</DP> <DQ>bE0856+qz4FBqcQ4hA13EIJKWSYfG50lLtP84uVQIShapZILQY4v3+cA7zz0cEoUFuyMjOIMQy5W4UoxR1QPytQJoCRhSPb2IwWbnxs29XZYQTYujxRfyTWUGNtExEtfdlN9bO28RuLkGRQIn8BRUMTNugZ2zqbByM1JyhZq250=</DQ> <InverseQ>itNwoZEbfOBY/NjioVNvZaTNmvkTRQMQ3EGA5sbeHJyC0VbfhomJb0GgTuVhn/0ygkAKg1qDCKFUT0LAjy6UJEILNfAQO0OnfG+cxUeHgOXepB5XCoo2d0T+VTbYVYVnh9alTDoT+y1KNP5VKtuYafo+6CZW8l+I+ptKgFXycC4=</InverseQ> <D>JA2bqkHNtCymx5sDE4kugnZ7VT8SkNiSTlYtwwhrwkeaCnePYGTeUw9R9w60q5rtisy0yk0vSDljiDpklKi+0GbHasiJW5cCZqJSEmZYrNqXwj5/u8By4Fa4KjYhOA0nsO+D+ipSiiR59UjAyNQLi59fRkHNuUQpdG6rJ8mcMTa3N4SiBPUApNlS0wq2ZWbabMAdj8b4dolL+UmcPimwYXUg7Pq1KWS72Cictb67J90goc66xjObu+e8ulgZZnwAhbRCzWjCI812lEvdx3bzzzXygYrRSewZ4lpUE4yzhlr7djkVkSPdMMvwUaCxLFILQvOYOl8Ux+OzSMukApJB8Q==</D></RSAParameters>");
            //var sr = new System.IO.StringReader("<RSAParameters xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><Exponent>AQAB</Exponent><Modulus>aX5NGCug5kdXhgO74P8UDM/slV4BwrJ8947iAvHJuvVDligc4LFcSR6Vvlvu0xpZZGPUVc4KCUrONSW58q/PTlsZ3pOl3yWNkp0s8PExBMkSAkfczzF+UKsv1tnTj2OBWtiEc8XDaa2m6gxJkO/q+vFFt7YHIMxs8P4gZVTBHqursoJbLGki7EOoLrtNxD8CXWVh7TXyQg6jFzg3HQLjF9WZRiD9wZXPVX9sK7X0krcQBf3NgDppNh9rBVUryYtEGa7lVWApsE6NOBJhRzZg4ciiIUb7nUAWR6GhTaAXjAH6tp0iyj6CLvlCZ6qmm4cz3oIJxTqnh1xa4eqIB23+o17WiAuqlC+hpHkrWccZtLdW0oPUbIg7Rd9cOkzkYgUGPj0brKGfrImvfNZDiEQyAqRq0ERUn4W9YrlclH7VWc0UPdTPvTOcWwNHYJSth7LwMyr77hrnGYF/IGjf76+yog1ppN99ebS65CcNlBedDUPI/Rx4TqKg92236pp4coPO3rPL6OVVxl7lEhLZRBADjt2fEzvoVaf/xXnVh0VEpHWV1lJWhsu0H3mEajIOvZC07afOUquAdBpXDcjCVGrVkgt0yQPXVz7RVrjy96mtLoZ4xYumdFGG1fDj7CT3Yx7DtIOhD86rJtPtd9Vmwh8doN/mjnPbMyRSjYHU4X9btV8=</Modulus><Exponent>AQAB</Exponent><P>uj/i/7S1qwxovGQrkB07cMHvWAwcK4PGHCOJLvC5PSbkQC6NxQFlm8h0CncPxhRpjbd6cErL5hHq4Vl49kvRhrPQFv2Qe1coGdTg5DGQBUPnx65Hevw70cHU9pks6H+vPczAvy9VtjiAh2ELVDOCIubYxXqMCd4q2t89x2lrE8guoLkzIkn8+G86cw3iRO6/QeawVGAQFqk/mkVE2syMP7oEloomC2OeiV009uvWoroCO2sCcBs7eDvODkzPIxvqtiUilzEGjyqxXx6iOuCVi+awVWl5Uyi3QYYiotLw8a26lpx/kxkeCSFFVPhrxJmx0Y1jAbepgyaXRTY8Qkunbw==</P><Q>kQAok48c4ileUDSgn9L2goq+10RBTXvgtknrRGGZKNmzRPdKjfWKU03pomZunkb7cpfkiShfWeElLwPInp7RrV2uj5w33Ly99+8KZ9RZmTigpIz7gJQO/X3SMxBVuHP6odjZ3/AAb1BgBpQhTFfb1/zjcdWjm/Y8Eds8HJJf6JyQc23zD/1PHXB4Ci4tfFv8lzX2FxxuAMPRMn9sC7JZjQq/DHXgo3YBbEAc3Tf87VHsZXGc9OnBTAgOjolsqsKqTKpWxrvIq2TiaR8k56NXLjbrIFzRPuPMoQysd1GrtrEEYJMpMtIDqpChII4mtybk6prZ2znQxWk+MvFNVuBZEQ==</Q><DP>XeYxurtPz/HMqBZUhC7ItfuAgMJyPVoNOkiMNDc3HOaLsvQFk6o1oQm5v0DxmerWoJU9THnZPKAR7BUg0AO/mgrzwXOLMTPqysMxsrpuIsluhJSQAyhBvGndxYnKQ1mEb0LYdksWCm2IFzjM7mGdnZ0G8uDq01rH/lsImY3DZ1DIeU2FwybMPDBPpov8ZMZ9dGsqwQ9BbTtdDpkXsrvnhYVyJLd3oMxTtGtidY7HQnlHAM/dhcmk/OQh6cG9uLSta7FjNBiKdwmOLSeToN1zZ/ohMp6fhVaEtas7sR1qTl5JMP+rrey+4Nl+S+2G37KhHMYMgWQoOS/umf1S+hWMTw==</DP><DQ>MncEqD6BxfCx42Y9lQJeSxawzsjxlV8M2USmvhjdrkr+Sn1qlDel2dJfAud1jl6T+tEEd/v2G5jxUQiXFSWfQiA9tbuf8ZI654RpcbOFL3924W4zxg9BnFXjB2SjANxUmWmYgojMDfHCSefaIvDdEbHxEthQ5eHwDCLqK+OBv7plx9a3ZpQ5qbxP+vMRX5vAMHxWVrrNSjTcpR+V4ghDhIP98/8+nIVgf2Vc5l0rCQmfJbtB7jdA0A5pyo/noxK3JJGQPAB1Gbm11vJA7OF7YRk6Afxr0uCDgnWfvLNO+Plo1ZfCGe7f2cgWW/c9YDcIKuKT+emIUHyNajtzOE5CkQ==</DQ><InverseQ>eUNvHgggBHUC5KnfS5fln34YNxJfDp69mzCKYgRnRxqvt6jBSGMaukdOWyfUzSJpAoHmfQb3/rED0CLEcYMpGOW7CAK3w9vIebe1lSv68GjCYxSceAE3hHTarWL2eOHtsDgyQFsVYM3z9xcVqheLCumHt+nDwxyVJZK1ff4+bayswFZuoNbIKhuJXnzsQqm2qC9Go+SdY3Njlb2+/o8XhtHCK2DFFm13pfZl6Gk2wzaT0Z5LsIgP+r1WyoxLmRD56bk9Mj2i+KmI9nUVJ5Hl0eiy7D1w4LmSfRA0kg5eTq/yH/MZI+MZgcXfpcBxpkmYs5gcU8v1R93v0oi9qryD7g==</InverseQ><D>Rb+3M2rtODQlPztKxmmAlTQIZX3BRjyC+Z8j+fRpf85YAHjHFxzNOp8ZPMJF9peuUPzcUFspMZmfG261MithspnzUcFnY1HN+AkpxKiD03kqCg3/hZJgxO9acwCUq3KL/Ue4018HY+DnwkmbflPSllZd1ShqMBpZUUGEo9rU0PWKUT11ELj22SWmljdLJJzQcHXuuEr5wQkyddC6R9k30vNsIvz/KjZl3k6gc4obicG1u3Bipgx4scs2FFGK4PfOb/i+MqOhDKvzHQayAMaIaeAgqkXnaMINuRC5uLxHtU89t+3PKc8IfgxaBnbDL4PGHLD3ysqMJ6g9gq9xfxAP0pOG5QcqUY6VKNJ3V1yBmq8JUZn7soVM001WtcOzmdZ3gxKQW+4iDIlfAkZ5679ug84UQuTSifD2445POj/k6xPhyAvCqwFXiJKCa1I9WPyGuXbjpoDTAVjDNORBlPux8h84RdrnIzWzSMO5afdE3xMgWLbqvwpAKq7OYu6VHqMe3IfOBNkkkl+jSN6AESyXcRXDMjTfiKhTB1iCEGqa7gNqMKNzWsM5CCRq8CZwgoUrN2sc9X59dZqYl+NFd8SYXRaRTkcR+RpvbHeAJPTIp3N5Nys9ifzK4GQM51nXoFZ5TAyukgQsCXeVSvoMHRMzGdgmJoXURGAwr0Pes4ZDNqE=</D></RSAParameters>");
            //we need a deserializer
            var xs = new System.Xml.Serialization.XmlSerializer(typeof(RSAParameters));
            //get the object back from the stream
            var privateKeys = (RSAParameters)xs.Deserialize(sr);
             //rsaProvider.ImportCspBlob(GetBytes(privateKey));

            rsaProvider.ImportParameters(privateKeys);

            byte[] plainBytes = rsaProvider.Decrypt(System.Convert.FromBase64String(data), false);

            string plainText = System.Text.Encoding.UTF8.GetString(plainBytes, 0, plainBytes.Length);

            return plainText;
        }

        public static string DecryptNew(string data)
        {
            CspParameters cspParams = new CspParameters { ProviderType = 1 };
            RSACryptoServiceProvider rsaProvider = new RSACryptoServiceProvider();

            //var privateKey = ConfigurationManager.AppSettings("encrp_key");
            //var sr = new System.IO.StringReader("<RSAParameters xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><Exponent>AQAB</Exponent><Modulus>quiugN6mW6EsNIxDAVtFovN1yGHEaQNybzkgmBp+hbgfS5knFsMcPMRNE1NqM6fOLwnJue43PouBAIkdvVNfg6sKMeJpg2Lc8LyXjtSr0xnOR0JFxwHrPQGxw33G0oKdi7wFlhZYQvCdNNe59dS2uKuYx0PKgVJlcrdZdwYqdOdUTFcbt1U2WFLfjLdS5wph0CiNxMyfSbSoQzmTKsMeg4QKRO/ZZCVLjoOdhJdpAgrUL3nnLu5w90BDJDtR0AJoAbX0gi0daIh/XqU3+XRbLTPaWmpkHjGFpiN5PtOxwLr2uFrqw9sGH3aLUfGCNGGsdZKipacF5GcncRrv5rUFcQ==</Modulus> <P>zynFirf6vfGdtJlrkkbyNJ5tS3suOuD7xNWjMoKruzanihpLTNyPkxW6nGHogcaBomJLB1zyqemxt6xbLpgBN/WCLXDtJJEzONqOcPXNvqBRzqe0eAD8M4ugxfMjxYCt3hO0yRQhiHlZd1YuRvVBQiSGJy3zoi4Re51EPTMYZf0=</P> <Q>0zL6RWZAweFPfvl9PaH6g+YnIl2ude955urAsrEhBniNbNnlaXmIQRM1wh1qiid6AFMl8DDSSCBvhEz0twMX9rSVPh7UxBNH0y1Ka6A38qI4IyZ5WxLnz7c3rejPQKaEDdNImu7JPijl5QzoybewHckBdhRn6SEKTZWak41B/YU=</Q>  <DP>XXYsACR2xEEAdF0PEgRd+21KQ9aECd482BXGNeCMF79VoNGyDTAouiQAd9MYMYxcKeWMkfrWI+Ah5Iqm7IN5cUSbAWNEKc40PL8lqkLLGuh7X+97VPSk06B33TaPeehPCLT9SAaEBm0w9szzveGiGnQd7gkmNJHyI0HVaoLlzAU=</DP> <DQ>bE0856+qz4FBqcQ4hA13EIJKWSYfG50lLtP84uVQIShapZILQY4v3+cA7zz0cEoUFuyMjOIMQy5W4UoxR1QPytQJoCRhSPb2IwWbnxs29XZYQTYujxRfyTWUGNtExEtfdlN9bO28RuLkGRQIn8BRUMTNugZ2zqbByM1JyhZq250=</DQ> <InverseQ>itNwoZEbfOBY/NjioVNvZaTNmvkTRQMQ3EGA5sbeHJyC0VbfhomJb0GgTuVhn/0ygkAKg1qDCKFUT0LAjy6UJEILNfAQO0OnfG+cxUeHgOXepB5XCoo2d0T+VTbYVYVnh9alTDoT+y1KNP5VKtuYafo+6CZW8l+I+ptKgFXycC4=</InverseQ> <D>JA2bqkHNtCymx5sDE4kugnZ7VT8SkNiSTlYtwwhrwkeaCnePYGTeUw9R9w60q5rtisy0yk0vSDljiDpklKi+0GbHasiJW5cCZqJSEmZYrNqXwj5/u8By4Fa4KjYhOA0nsO+D+ipSiiR59UjAyNQLi59fRkHNuUQpdG6rJ8mcMTa3N4SiBPUApNlS0wq2ZWbabMAdj8b4dolL+UmcPimwYXUg7Pq1KWS72Cictb67J90goc66xjObu+e8ulgZZnwAhbRCzWjCI812lEvdx3bzzzXygYrRSewZ4lpUE4yzhlr7djkVkSPdMMvwUaCxLFILQvOYOl8Ux+OzSMukApJB8Q==</D></RSAParameters>");
            var sr = new System.IO.StringReader("<RSAParameters xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><Exponent>AQAB</Exponent><Modulus>aX5NGCug5kdXhgO74P8UDM/slV4BwrJ8947iAvHJuvVDligc4LFcSR6Vvlvu0xpZZGPUVc4KCUrONSW58q/PTlsZ3pOl3yWNkp0s8PExBMkSAkfczzF+UKsv1tnTj2OBWtiEc8XDaa2m6gxJkO/q+vFFt7YHIMxs8P4gZVTBHqursoJbLGki7EOoLrtNxD8CXWVh7TXyQg6jFzg3HQLjF9WZRiD9wZXPVX9sK7X0krcQBf3NgDppNh9rBVUryYtEGa7lVWApsE6NOBJhRzZg4ciiIUb7nUAWR6GhTaAXjAH6tp0iyj6CLvlCZ6qmm4cz3oIJxTqnh1xa4eqIB23+o17WiAuqlC+hpHkrWccZtLdW0oPUbIg7Rd9cOkzkYgUGPj0brKGfrImvfNZDiEQyAqRq0ERUn4W9YrlclH7VWc0UPdTPvTOcWwNHYJSth7LwMyr77hrnGYF/IGjf76+yog1ppN99ebS65CcNlBedDUPI/Rx4TqKg92236pp4coPO3rPL6OVVxl7lEhLZRBADjt2fEzvoVaf/xXnVh0VEpHWV1lJWhsu0H3mEajIOvZC07afOUquAdBpXDcjCVGrVkgt0yQPXVz7RVrjy96mtLoZ4xYumdFGG1fDj7CT3Yx7DtIOhD86rJtPtd9Vmwh8doN/mjnPbMyRSjYHU4X9btV8=</Modulus><Exponent>AQAB</Exponent><P>uj/i/7S1qwxovGQrkB07cMHvWAwcK4PGHCOJLvC5PSbkQC6NxQFlm8h0CncPxhRpjbd6cErL5hHq4Vl49kvRhrPQFv2Qe1coGdTg5DGQBUPnx65Hevw70cHU9pks6H+vPczAvy9VtjiAh2ELVDOCIubYxXqMCd4q2t89x2lrE8guoLkzIkn8+G86cw3iRO6/QeawVGAQFqk/mkVE2syMP7oEloomC2OeiV009uvWoroCO2sCcBs7eDvODkzPIxvqtiUilzEGjyqxXx6iOuCVi+awVWl5Uyi3QYYiotLw8a26lpx/kxkeCSFFVPhrxJmx0Y1jAbepgyaXRTY8Qkunbw==</P><Q>kQAok48c4ileUDSgn9L2goq+10RBTXvgtknrRGGZKNmzRPdKjfWKU03pomZunkb7cpfkiShfWeElLwPInp7RrV2uj5w33Ly99+8KZ9RZmTigpIz7gJQO/X3SMxBVuHP6odjZ3/AAb1BgBpQhTFfb1/zjcdWjm/Y8Eds8HJJf6JyQc23zD/1PHXB4Ci4tfFv8lzX2FxxuAMPRMn9sC7JZjQq/DHXgo3YBbEAc3Tf87VHsZXGc9OnBTAgOjolsqsKqTKpWxrvIq2TiaR8k56NXLjbrIFzRPuPMoQysd1GrtrEEYJMpMtIDqpChII4mtybk6prZ2znQxWk+MvFNVuBZEQ==</Q><DP>XeYxurtPz/HMqBZUhC7ItfuAgMJyPVoNOkiMNDc3HOaLsvQFk6o1oQm5v0DxmerWoJU9THnZPKAR7BUg0AO/mgrzwXOLMTPqysMxsrpuIsluhJSQAyhBvGndxYnKQ1mEb0LYdksWCm2IFzjM7mGdnZ0G8uDq01rH/lsImY3DZ1DIeU2FwybMPDBPpov8ZMZ9dGsqwQ9BbTtdDpkXsrvnhYVyJLd3oMxTtGtidY7HQnlHAM/dhcmk/OQh6cG9uLSta7FjNBiKdwmOLSeToN1zZ/ohMp6fhVaEtas7sR1qTl5JMP+rrey+4Nl+S+2G37KhHMYMgWQoOS/umf1S+hWMTw==</DP><DQ>MncEqD6BxfCx42Y9lQJeSxawzsjxlV8M2USmvhjdrkr+Sn1qlDel2dJfAud1jl6T+tEEd/v2G5jxUQiXFSWfQiA9tbuf8ZI654RpcbOFL3924W4zxg9BnFXjB2SjANxUmWmYgojMDfHCSefaIvDdEbHxEthQ5eHwDCLqK+OBv7plx9a3ZpQ5qbxP+vMRX5vAMHxWVrrNSjTcpR+V4ghDhIP98/8+nIVgf2Vc5l0rCQmfJbtB7jdA0A5pyo/noxK3JJGQPAB1Gbm11vJA7OF7YRk6Afxr0uCDgnWfvLNO+Plo1ZfCGe7f2cgWW/c9YDcIKuKT+emIUHyNajtzOE5CkQ==</DQ><InverseQ>eUNvHgggBHUC5KnfS5fln34YNxJfDp69mzCKYgRnRxqvt6jBSGMaukdOWyfUzSJpAoHmfQb3/rED0CLEcYMpGOW7CAK3w9vIebe1lSv68GjCYxSceAE3hHTarWL2eOHtsDgyQFsVYM3z9xcVqheLCumHt+nDwxyVJZK1ff4+bayswFZuoNbIKhuJXnzsQqm2qC9Go+SdY3Njlb2+/o8XhtHCK2DFFm13pfZl6Gk2wzaT0Z5LsIgP+r1WyoxLmRD56bk9Mj2i+KmI9nUVJ5Hl0eiy7D1w4LmSfRA0kg5eTq/yH/MZI+MZgcXfpcBxpkmYs5gcU8v1R93v0oi9qryD7g==</InverseQ><D>Rb+3M2rtODQlPztKxmmAlTQIZX3BRjyC+Z8j+fRpf85YAHjHFxzNOp8ZPMJF9peuUPzcUFspMZmfG261MithspnzUcFnY1HN+AkpxKiD03kqCg3/hZJgxO9acwCUq3KL/Ue4018HY+DnwkmbflPSllZd1ShqMBpZUUGEo9rU0PWKUT11ELj22SWmljdLJJzQcHXuuEr5wQkyddC6R9k30vNsIvz/KjZl3k6gc4obicG1u3Bipgx4scs2FFGK4PfOb/i+MqOhDKvzHQayAMaIaeAgqkXnaMINuRC5uLxHtU89t+3PKc8IfgxaBnbDL4PGHLD3ysqMJ6g9gq9xfxAP0pOG5QcqUY6VKNJ3V1yBmq8JUZn7soVM001WtcOzmdZ3gxKQW+4iDIlfAkZ5679ug84UQuTSifD2445POj/k6xPhyAvCqwFXiJKCa1I9WPyGuXbjpoDTAVjDNORBlPux8h84RdrnIzWzSMO5afdE3xMgWLbqvwpAKq7OYu6VHqMe3IfOBNkkkl+jSN6AESyXcRXDMjTfiKhTB1iCEGqa7gNqMKNzWsM5CCRq8CZwgoUrN2sc9X59dZqYl+NFd8SYXRaRTkcR+RpvbHeAJPTIp3N5Nys9ifzK4GQM51nXoFZ5TAyukgQsCXeVSvoMHRMzGdgmJoXURGAwr0Pes4ZDNqE=</D></RSAParameters>");
            //var sr = new System.IO.StringReader("<RSAParameters xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><Exponent>AQAB</Exponent><Modulus>aX5NGCug5kdXhgO74P8UDM/slV4BwrJ8947iAvHJuvVDligc4LFcSR6Vvlvu0xpZZGPUVc4KCUrONSW58q/PTlsZ3pOl3yWNkp0s8PExBMkSAkfczzF+UKsv1tnTj2OBWtiEc8XDaa2m6gxJkO/q+vFFt7YHIMxs8P4gZVTBHqursoJbLGki7EOoLrtNxD8CXWVh7TXyQg6jFzg3HQLjF9WZRiD9wZXPVX9sK7X0krcQBf3NgDppNh9rBVUryYtEGa7lVWApsE6NOBJhRzZg4ciiIUb7nUAWR6GhTaAXjAH6tp0iyj6CLvlCZ6qmm4cz3oIJxTqnh1xa4eqIB23+o17WiAuqlC+hpHkrWccZtLdW0oPUbIg7Rd9cOkzkYgUGPj0brKGfrImvfNZDiEQyAqRq0ERUn4W9YrlclH7VWc0UPdTPvTOcWwNHYJSth7LwMyr77hrnGYF/IGjf76+yog1ppN99ebS65CcNlBedDUPI/Rx4TqKg92236pp4coPO3rPL6OVVxl7lEhLZRBADjt2fEzvoVaf/xXnVh0VEpHWV1lJWhsu0H3mEajIOvZC07afOUquAdBpXDcjCVGrVkgt0yQPXVz7RVrjy96mtLoZ4xYumdFGG1fDj7CT3Yx7DtIOhD86rJtPtd9Vmwh8doN/mjnPbMyRSjYHU4X9btV8=</Modulus><Exponent>AQAB</Exponent><P>uj/i/7S1qwxovGQrkB07cMHvWAwcK4PGHCOJLvC5PSbkQC6NxQFlm8h0CncPxhRpjbd6cErL5hHq4Vl49kvRhrPQFv2Qe1coGdTg5DGQBUPnx65Hevw70cHU9pks6H+vPczAvy9VtjiAh2ELVDOCIubYxXqMCd4q2t89x2lrE8guoLkzIkn8+G86cw3iRO6/QeawVGAQFqk/mkVE2syMP7oEloomC2OeiV009uvWoroCO2sCcBs7eDvODkzPIxvqtiUilzEGjyqxXx6iOuCVi+awVWl5Uyi3QYYiotLw8a26lpx/kxkeCSFFVPhrxJmx0Y1jAbepgyaXRTY8Qkunbw==</P><Q>kQAok48c4ileUDSgn9L2goq+10RBTXvgtknrRGGZKNmzRPdKjfWKU03pomZunkb7cpfkiShfWeElLwPInp7RrV2uj5w33Ly99+8KZ9RZmTigpIz7gJQO/X3SMxBVuHP6odjZ3/AAb1BgBpQhTFfb1/zjcdWjm/Y8Eds8HJJf6JyQc23zD/1PHXB4Ci4tfFv8lzX2FxxuAMPRMn9sC7JZjQq/DHXgo3YBbEAc3Tf87VHsZXGc9OnBTAgOjolsqsKqTKpWxrvIq2TiaR8k56NXLjbrIFzRPuPMoQysd1GrtrEEYJMpMtIDqpChII4mtybk6prZ2znQxWk+MvFNVuBZEQ==</Q><DP>XeYxurtPz/HMqBZUhC7ItfuAgMJyPVoNOkiMNDc3HOaLsvQFk6o1oQm5v0DxmerWoJU9THnZPKAR7BUg0AO/mgrzwXOLMTPqysMxsrpuIsluhJSQAyhBvGndxYnKQ1mEb0LYdksWCm2IFzjM7mGdnZ0G8uDq01rH/lsImY3DZ1DIeU2FwybMPDBPpov8ZMZ9dGsqwQ9BbTtdDpkXsrvnhYVyJLd3oMxTtGtidY7HQnlHAM/dhcmk/OQh6cG9uLSta7FjNBiKdwmOLSeToN1zZ/ohMp6fhVaEtas7sR1qTl5JMP+rrey+4Nl+S+2G37KhHMYMgWQoOS/umf1S+hWMTw==</DP><DQ>MncEqD6BxfCx42Y9lQJeSxawzsjxlV8M2USmvhjdrkr+Sn1qlDel2dJfAud1jl6T+tEEd/v2G5jxUQiXFSWfQiA9tbuf8ZI654RpcbOFL3924W4zxg9BnFXjB2SjANxUmWmYgojMDfHCSefaIvDdEbHxEthQ5eHwDCLqK+OBv7plx9a3ZpQ5qbxP+vMRX5vAMHxWVrrNSjTcpR+V4ghDhIP98/8+nIVgf2Vc5l0rCQmfJbtB7jdA0A5pyo/noxK3JJGQPAB1Gbm11vJA7OF7YRk6Afxr0uCDgnWfvLNO+Plo1ZfCGe7f2cgWW/c9YDcIKuKT+emIUHyNajtzOE5CkQ==</DQ><InverseQ>eUNvHgggBHUC5KnfS5fln34YNxJfDp69mzCKYgRnRxqvt6jBSGMaukdOWyfUzSJpAoHmfQb3/rED0CLEcYMpGOW7CAK3w9vIebe1lSv68GjCYxSceAE3hHTarWL2eOHtsDgyQFsVYM3z9xcVqheLCumHt+nDwxyVJZK1ff4+bayswFZuoNbIKhuJXnzsQqm2qC9Go+SdY3Njlb2+/o8XhtHCK2DFFm13pfZl6Gk2wzaT0Z5LsIgP+r1WyoxLmRD56bk9Mj2i+KmI9nUVJ5Hl0eiy7D1w4LmSfRA0kg5eTq/yH/MZI+MZgcXfpcBxpkmYs5gcU8v1R93v0oi9qryD7g==</InverseQ><D>Rb+3M2rtODQlPztKxmmAlTQIZX3BRjyC+Z8j+fRpf85YAHjHFxzNOp8ZPMJF9peuUPzcUFspMZmfG261MithspnzUcFnY1HN+AkpxKiD03kqCg3/hZJgxO9acwCUq3KL/Ue4018HY+DnwkmbflPSllZd1ShqMBpZUUGEo9rU0PWKUT11ELj22SWmljdLJJzQcHXuuEr5wQkyddC6R9k30vNsIvz/KjZl3k6gc4obicG1u3Bipgx4scs2FFGK4PfOb/i+MqOhDKvzHQayAMaIaeAgqkXnaMINuRC5uLxHtU89t+3PKc8IfgxaBnbDL4PGHLD3ysqMJ6g9gq9xfxAP0pOG5QcqUY6VKNJ3V1yBmq8JUZn7soVM001WtcOzmdZ3gxKQW+4iDIlfAkZ5679ug84UQuTSifD2445POj/k6xPhyAvCqwFXiJKCa1I9WPyGuXbjpoDTAVjDNORBlPux8h84RdrnIzWzSMO5afdE3xMgWLbqvwpAKq7OYu6VHqMe3IfOBNkkkl+jSN6AESyXcRXDMjTfiKhTB1iCEGqa7gNqMKNzWsM5CCRq8CZwgoUrN2sc9X59dZqYl+NFd8SYXRaRTkcR+RpvbHeAJPTIp3N5Nys9ifzK4GQM51nXoFZ5TAyukgQsCXeVSvoMHRMzGdgmJoXURGAwr0Pes4ZDNqE=</D></RSAParameters>");
            //we need a deserializer
            var xs = new System.Xml.Serialization.XmlSerializer(typeof(RSAParameters));
            //get the object back from the stream
            var privateKeys = (RSAParameters)xs.Deserialize(sr);
            // rsaProvider.ImportCspBlob(GetBytes(privateKey));

            rsaProvider.ImportParameters(privateKeys);

            byte[] plainBytes = rsaProvider.Decrypt(Convert.FromBase64String(data), false);

            string plainText = System.Text.Encoding.UTF8.GetString(plainBytes, 0, plainBytes.Length);

            return plainText;
        }
        public static string Decrypt2(string data)
        {
            CspParameters cspParams = new CspParameters { ProviderType = 1 };
            RSACryptoServiceProvider rsaProvider = new RSACryptoServiceProvider();

            //var privateKey = ConfigurationManager.AppSettings("encrp_key");
            var sr = new System.IO.StringReader("<RSAParameters xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><Exponent>AQAB</Exponent><Modulus>quiugN6mW6EsNIxDAVtFovN1yGHEaQNybzkgmBp+hbgfS5knFsMcPMRNE1NqM6fOLwnJue43PouBAIkdvVNfg6sKMeJpg2Lc8LyXjtSr0xnOR0JFxwHrPQGxw33G0oKdi7wFlhZYQvCdNNe59dS2uKuYx0PKgVJlcrdZdwYqdOdUTFcbt1U2WFLfjLdS5wph0CiNxMyfSbSoQzmTKsMeg4QKRO/ZZCVLjoOdhJdpAgrUL3nnLu5w90BDJDtR0AJoAbX0gi0daIh/XqU3+XRbLTPaWmpkHjGFpiN5PtOxwLr2uFrqw9sGH3aLUfGCNGGsdZKipacF5GcncRrv5rUFcQ==</Modulus> <P>zynFirf6vfGdtJlrkkbyNJ5tS3suOuD7xNWjMoKruzanihpLTNyPkxW6nGHogcaBomJLB1zyqemxt6xbLpgBN/WCLXDtJJEzONqOcPXNvqBRzqe0eAD8M4ugxfMjxYCt3hO0yRQhiHlZd1YuRvVBQiSGJy3zoi4Re51EPTMYZf0=</P> <Q>0zL6RWZAweFPfvl9PaH6g+YnIl2ude955urAsrEhBniNbNnlaXmIQRM1wh1qiid6AFMl8DDSSCBvhEz0twMX9rSVPh7UxBNH0y1Ka6A38qI4IyZ5WxLnz7c3rejPQKaEDdNImu7JPijl5QzoybewHckBdhRn6SEKTZWak41B/YU=</Q>  <DP>XXYsACR2xEEAdF0PEgRd+21KQ9aECd482BXGNeCMF79VoNGyDTAouiQAd9MYMYxcKeWMkfrWI+Ah5Iqm7IN5cUSbAWNEKc40PL8lqkLLGuh7X+97VPSk06B33TaPeehPCLT9SAaEBm0w9szzveGiGnQd7gkmNJHyI0HVaoLlzAU=</DP> <DQ>bE0856+qz4FBqcQ4hA13EIJKWSYfG50lLtP84uVQIShapZILQY4v3+cA7zz0cEoUFuyMjOIMQy5W4UoxR1QPytQJoCRhSPb2IwWbnxs29XZYQTYujxRfyTWUGNtExEtfdlN9bO28RuLkGRQIn8BRUMTNugZ2zqbByM1JyhZq250=</DQ> <InverseQ>itNwoZEbfOBY/NjioVNvZaTNmvkTRQMQ3EGA5sbeHJyC0VbfhomJb0GgTuVhn/0ygkAKg1qDCKFUT0LAjy6UJEILNfAQO0OnfG+cxUeHgOXepB5XCoo2d0T+VTbYVYVnh9alTDoT+y1KNP5VKtuYafo+6CZW8l+I+ptKgFXycC4=</InverseQ> <D>JA2bqkHNtCymx5sDE4kugnZ7VT8SkNiSTlYtwwhrwkeaCnePYGTeUw9R9w60q5rtisy0yk0vSDljiDpklKi+0GbHasiJW5cCZqJSEmZYrNqXwj5/u8By4Fa4KjYhOA0nsO+D+ipSiiR59UjAyNQLi59fRkHNuUQpdG6rJ8mcMTa3N4SiBPUApNlS0wq2ZWbabMAdj8b4dolL+UmcPimwYXUg7Pq1KWS72Cictb67J90goc66xjObu+e8ulgZZnwAhbRCzWjCI812lEvdx3bzzzXygYrRSewZ4lpUE4yzhlr7djkVkSPdMMvwUaCxLFILQvOYOl8Ux+OzSMukApJB8Q==</D></RSAParameters>");
            //var sr = new System.IO.StringReader("<RSAParameters xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><Exponent>AQAB</Exponent><Modulus>aX5NGCug5kdXhgO74P8UDM/slV4BwrJ8947iAvHJuvVDligc4LFcSR6Vvlvu0xpZZGPUVc4KCUrONSW58q/PTlsZ3pOl3yWNkp0s8PExBMkSAkfczzF+UKsv1tnTj2OBWtiEc8XDaa2m6gxJkO/q+vFFt7YHIMxs8P4gZVTBHqursoJbLGki7EOoLrtNxD8CXWVh7TXyQg6jFzg3HQLjF9WZRiD9wZXPVX9sK7X0krcQBf3NgDppNh9rBVUryYtEGa7lVWApsE6NOBJhRzZg4ciiIUb7nUAWR6GhTaAXjAH6tp0iyj6CLvlCZ6qmm4cz3oIJxTqnh1xa4eqIB23+o17WiAuqlC+hpHkrWccZtLdW0oPUbIg7Rd9cOkzkYgUGPj0brKGfrImvfNZDiEQyAqRq0ERUn4W9YrlclH7VWc0UPdTPvTOcWwNHYJSth7LwMyr77hrnGYF/IGjf76+yog1ppN99ebS65CcNlBedDUPI/Rx4TqKg92236pp4coPO3rPL6OVVxl7lEhLZRBADjt2fEzvoVaf/xXnVh0VEpHWV1lJWhsu0H3mEajIOvZC07afOUquAdBpXDcjCVGrVkgt0yQPXVz7RVrjy96mtLoZ4xYumdFGG1fDj7CT3Yx7DtIOhD86rJtPtd9Vmwh8doN/mjnPbMyRSjYHU4X9btV8=</Modulus><Exponent>AQAB</Exponent><P>uj/i/7S1qwxovGQrkB07cMHvWAwcK4PGHCOJLvC5PSbkQC6NxQFlm8h0CncPxhRpjbd6cErL5hHq4Vl49kvRhrPQFv2Qe1coGdTg5DGQBUPnx65Hevw70cHU9pks6H+vPczAvy9VtjiAh2ELVDOCIubYxXqMCd4q2t89x2lrE8guoLkzIkn8+G86cw3iRO6/QeawVGAQFqk/mkVE2syMP7oEloomC2OeiV009uvWoroCO2sCcBs7eDvODkzPIxvqtiUilzEGjyqxXx6iOuCVi+awVWl5Uyi3QYYiotLw8a26lpx/kxkeCSFFVPhrxJmx0Y1jAbepgyaXRTY8Qkunbw==</P><Q>kQAok48c4ileUDSgn9L2goq+10RBTXvgtknrRGGZKNmzRPdKjfWKU03pomZunkb7cpfkiShfWeElLwPInp7RrV2uj5w33Ly99+8KZ9RZmTigpIz7gJQO/X3SMxBVuHP6odjZ3/AAb1BgBpQhTFfb1/zjcdWjm/Y8Eds8HJJf6JyQc23zD/1PHXB4Ci4tfFv8lzX2FxxuAMPRMn9sC7JZjQq/DHXgo3YBbEAc3Tf87VHsZXGc9OnBTAgOjolsqsKqTKpWxrvIq2TiaR8k56NXLjbrIFzRPuPMoQysd1GrtrEEYJMpMtIDqpChII4mtybk6prZ2znQxWk+MvFNVuBZEQ==</Q><DP>XeYxurtPz/HMqBZUhC7ItfuAgMJyPVoNOkiMNDc3HOaLsvQFk6o1oQm5v0DxmerWoJU9THnZPKAR7BUg0AO/mgrzwXOLMTPqysMxsrpuIsluhJSQAyhBvGndxYnKQ1mEb0LYdksWCm2IFzjM7mGdnZ0G8uDq01rH/lsImY3DZ1DIeU2FwybMPDBPpov8ZMZ9dGsqwQ9BbTtdDpkXsrvnhYVyJLd3oMxTtGtidY7HQnlHAM/dhcmk/OQh6cG9uLSta7FjNBiKdwmOLSeToN1zZ/ohMp6fhVaEtas7sR1qTl5JMP+rrey+4Nl+S+2G37KhHMYMgWQoOS/umf1S+hWMTw==</DP><DQ>MncEqD6BxfCx42Y9lQJeSxawzsjxlV8M2USmvhjdrkr+Sn1qlDel2dJfAud1jl6T+tEEd/v2G5jxUQiXFSWfQiA9tbuf8ZI654RpcbOFL3924W4zxg9BnFXjB2SjANxUmWmYgojMDfHCSefaIvDdEbHxEthQ5eHwDCLqK+OBv7plx9a3ZpQ5qbxP+vMRX5vAMHxWVrrNSjTcpR+V4ghDhIP98/8+nIVgf2Vc5l0rCQmfJbtB7jdA0A5pyo/noxK3JJGQPAB1Gbm11vJA7OF7YRk6Afxr0uCDgnWfvLNO+Plo1ZfCGe7f2cgWW/c9YDcIKuKT+emIUHyNajtzOE5CkQ==</DQ><InverseQ>eUNvHgggBHUC5KnfS5fln34YNxJfDp69mzCKYgRnRxqvt6jBSGMaukdOWyfUzSJpAoHmfQb3/rED0CLEcYMpGOW7CAK3w9vIebe1lSv68GjCYxSceAE3hHTarWL2eOHtsDgyQFsVYM3z9xcVqheLCumHt+nDwxyVJZK1ff4+bayswFZuoNbIKhuJXnzsQqm2qC9Go+SdY3Njlb2+/o8XhtHCK2DFFm13pfZl6Gk2wzaT0Z5LsIgP+r1WyoxLmRD56bk9Mj2i+KmI9nUVJ5Hl0eiy7D1w4LmSfRA0kg5eTq/yH/MZI+MZgcXfpcBxpkmYs5gcU8v1R93v0oi9qryD7g==</InverseQ><D>Rb+3M2rtODQlPztKxmmAlTQIZX3BRjyC+Z8j+fRpf85YAHjHFxzNOp8ZPMJF9peuUPzcUFspMZmfG261MithspnzUcFnY1HN+AkpxKiD03kqCg3/hZJgxO9acwCUq3KL/Ue4018HY+DnwkmbflPSllZd1ShqMBpZUUGEo9rU0PWKUT11ELj22SWmljdLJJzQcHXuuEr5wQkyddC6R9k30vNsIvz/KjZl3k6gc4obicG1u3Bipgx4scs2FFGK4PfOb/i+MqOhDKvzHQayAMaIaeAgqkXnaMINuRC5uLxHtU89t+3PKc8IfgxaBnbDL4PGHLD3ysqMJ6g9gq9xfxAP0pOG5QcqUY6VKNJ3V1yBmq8JUZn7soVM001WtcOzmdZ3gxKQW+4iDIlfAkZ5679ug84UQuTSifD2445POj/k6xPhyAvCqwFXiJKCa1I9WPyGuXbjpoDTAVjDNORBlPux8h84RdrnIzWzSMO5afdE3xMgWLbqvwpAKq7OYu6VHqMe3IfOBNkkkl+jSN6AESyXcRXDMjTfiKhTB1iCEGqa7gNqMKNzWsM5CCRq8CZwgoUrN2sc9X59dZqYl+NFd8SYXRaRTkcR+RpvbHeAJPTIp3N5Nys9ifzK4GQM51nXoFZ5TAyukgQsCXeVSvoMHRMzGdgmJoXURGAwr0Pes4ZDNqE=</D></RSAParameters>");
            //we need a deserializer
            var xs = new System.Xml.Serialization.XmlSerializer(typeof(RSAParameters));
            //get the object back from the stream
            var privateKeys = (RSAParameters)xs.Deserialize(sr);
            // rsaProvider.ImportCspBlob(GetBytes(privateKey));

            rsaProvider.ImportParameters(privateKeys);

            byte[] plainBytes = rsaProvider.Decrypt(Convert.FromBase64String(data), false);

            string plainText = System.Text.Encoding.UTF8.GetString(plainBytes, 0, plainBytes.Length);

            return plainText;

        }

        public static string GetAppSettingsKey(string key)
        {
            try
            {
                var keyApp = ConfigurationManager.AppSettings[key];
                return keyApp;
            }
            catch (Exception ex)
            {

                return null;
            }
        }
      
        
        public static string GetUserIpAddress()
        {
            var context = HttpContext.Current;
            string ip = String.Empty;

            if (context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
                ip = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
            else if (!String.IsNullOrWhiteSpace(context.Request.UserHostAddress))
                ip = context.Request.UserHostAddress;

            if (ip == "::1")
                ip = "127.0.0.1";

            return ip;
        }
       
        public static string MaskMobile(string mobile)
        {
            return mobile.Substring(0, 3) + "*****" + mobile.Substring(8, 3);
        }
        public static string GetValue(string key)
        {
            return key.IsEmpty() ? null : ConfigurationManager.AppSettings[key].ToString(CultureInfo.InvariantCulture);
        }
        public static string MaskEmail(string email)
        {
            string result = Regex.Replace(email, @"(?<=[\w]{3})[\w-\._\+%]*(?=[\w]{3}@)", m => new string('*', m.Length));
            return result;
        }
        public static double ToRadians(double val)
        {
            return (Math.PI / 180) * val;
        }
        public static string GenerateString(int length)
        {
            const string chars = "0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string Encrypt(string jsonObject, string keys)
        {
            byte[] keyArray;
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(jsonObject);
            string key = string.IsNullOrEmpty(keys) ? GetValue("encrypt_key") : keys;
            if (Convert.ToBoolean(GetValue("useHashing")))
            {
                var hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                hashmd5.Clear();
            }
            else
            {
                keyArray = UTF8Encoding.UTF8.GetBytes(key);
            }


            var tdes = new TripleDESCryptoServiceProvider
            {
                Key = keyArray,
                Mode = CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };

            ICryptoTransform cTransform = tdes.CreateEncryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            tdes.Clear();
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }

        public static string CleanupMobileNumber(string mobileNumber)
        {
            mobileNumber = Regex.Replace(mobileNumber, @"\s+", "");
            if (mobileNumber.StartsWith("234"))
            {
                mobileNumber = "0" + mobileNumber.Substring(3);
                return mobileNumber;
            }
            if (mobileNumber.StartsWith("+234"))
            {
                mobileNumber = "0" + mobileNumber.Substring(4);
                return mobileNumber;
            }
            return mobileNumber;
        }

    }

}