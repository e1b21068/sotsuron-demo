using System;
using System.DirectoryServices;
using System.DirectoryServices.Protocols;
using System.Net;

public class LdapAuthenticator
{
    private readonly string ldapPath;
    private readonly string searchBase;

    // LDAP�F�؃N���X�̃R���X�g���N�^
    public LdapAuthenticator(string server, int port, string searchBase)
    {
        // LDAP �T�[�o�[�� URL��ݒ�
        ldapPath = $"LDAP://{server}:{port}";
        this.searchBase = searchBase;
    }

    // ���[�U�[���ƃp�X���[�h���g����LDAP�F�؂��s�����\�b�h
    public bool Authenticate(string username, string password)
    {
        Console.WriteLine($"LDAP�F�؃��[�U: {username}");
        Console.WriteLine(ldapPath);
        try
        {
            // ���[�U�[ DN �̍\�z
            string userDn = username + "@(ドメイン))";

            // LDAP �T�[�o�[�ւ̐ڑ�
            using (var entry = new DirectoryEntry(ldapPath, userDn, password))
            {
                // �F�؂����݂�
                object obj = entry.NativeObject;

                // �F�؂����������ꍇ�ATrue ��Ԃ�
                return true;
            }
        }
        catch (DirectoryServicesCOMException ex)
        {
            // LDAP�T�[�o�[�Ƃ̒ʐM�G���[�܂��͔F�؎��s
            Console.WriteLine($"LDAP�F�؂Ɏ��s���܂���: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            // ���̑��̃G���[
            Console.WriteLine($"�G���[���������܂���: {ex.Message}");
            return false;
        }
    }
}
