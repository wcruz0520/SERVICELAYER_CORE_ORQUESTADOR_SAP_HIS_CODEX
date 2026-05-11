namespace Application.Interfaces;

public interface ISecretProtector
{
    string Decrypt(string encryptedValue);
    string Encrypt(string plainValue);
}

