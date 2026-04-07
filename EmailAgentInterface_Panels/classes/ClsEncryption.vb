Imports System.Security.Cryptography

Public Class ClsEncryption
    Private Const EncryptionKey = "65253F50-D322-4249-95A6-809D292CD7B7"
    Private TripleDes As New TripleDESCryptoServiceProvider

    Public _EncryptorUsed As String = ConfigurationManager.AppSettings("EncryptorUsed")

    Public Function DecryptData(ByVal encryptedtext As String) As String


        If encryptedtext = "" Then Return ""

        If ConfigurationManager.AppSettings("IsEncryptionOn") = False Then 'Encryption is not enable
            Return encryptedtext
        End If

        If _EncryptorUsed.ToLower() = "newcc" Then
            Return NewCallCenterDecrypt(encryptedtext)
        Else
            Return New Utilities.Crypto().Decrypt(encryptedtext, EncryptionKey) 'Decrypt the pwd
        End If

    End Function

    Private Function NewCallCenterDecrypt(ByVal encryptedtext As String) As String
        Dim key As String = "zrgzrg123"
        TripleDes.Key = TruncateHash(key, TripleDes.KeySize \ 8)
        TripleDes.IV = TruncateHash("", TripleDes.BlockSize \ 8)
        ' Convert the encrypted text string to a byte array.
        Dim encryptedBytes() As Byte = Convert.FromBase64String(encryptedtext)

        ' Create the stream.
        Dim ms As New System.IO.MemoryStream
        ' Create the decoder to write to the stream.
        Dim decStream As New CryptoStream(ms,
                            TripleDes.CreateDecryptor(),
                            System.Security.Cryptography.CryptoStreamMode.Write)

        ' Use the crypto stream to write the byte array to the stream.
        decStream.Write(encryptedBytes, 0, encryptedBytes.Length)
        decStream.FlushFinalBlock()

        ' Convert the plaintext stream to a string.
        Return System.Text.Encoding.Unicode.GetString(ms.ToArray)
    End Function

    Public Function EncryptData(ByVal plaintext As String) As String

        If plaintext = "" Then Return ""

        If ConfigurationManager.AppSettings("IsEncryptionOn") = False Then 'Encryption is not enable
            Return plaintext
        End If

        If _EncryptorUsed.ToLower() = "newcc" Then

            Dim Key As String = "zrgzrg123"


            TripleDes.Key = TruncateHash(Key, TripleDes.KeySize \ 8)
            TripleDes.IV = TruncateHash("", TripleDes.BlockSize \ 8)
            Dim plaintextBytes() As Byte = System.Text.Encoding.Unicode.GetBytes(plaintext)

            ' Create the stream.
            Dim ms As New System.IO.MemoryStream
            ' Create the encoder to write to the stream.
            Dim encStream As New CryptoStream(ms, TripleDes.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write)

            ' Use the crypto stream to write the byte array to the stream.
            encStream.Write(plaintextBytes, 0, plaintextBytes.Length)
            encStream.FlushFinalBlock()

            ' Convert the encrypted stream to a printable string.
            Return Convert.ToBase64String(ms.ToArray)
        Else
            Return New Utilities.Crypto().Encrypt(plaintext, EncryptionKey)
        End If

    End Function

    Private Function TruncateHash(ByVal key As String, ByVal length As Integer) As Byte()

        Dim sha1 As New SHA1CryptoServiceProvider

        ' Hash the key.
        Dim keyBytes() As Byte = System.Text.Encoding.Unicode.GetBytes(key)
        Dim hash() As Byte = sha1.ComputeHash(keyBytes)

        ' Truncate or pad the hash.
        ReDim Preserve hash(length - 1)
        Return hash
    End Function


    Friend Function DecryptSQLPassword(ByVal SQLConnectionstring As String) As String
        Try
            If ConfigurationManager.AppSettings("IsEncryptionOn") = False Then 'Encryption is not enable
                Return SQLConnectionstring
            End If
            Dim Pos1 As Integer = SQLConnectionstring.ToLower.IndexOf("password")
            If Pos1 > -1 Then
                Dim Pos2 As Integer = SQLConnectionstring.ToLower.IndexOf(";", Pos1)
                Dim PWDKey As String = SQLConnectionstring.Substring(Pos1, Pos2 - Pos1)
                Dim PWD As String = PWDKey.Split("=", 2, StringSplitOptions.None)(1)
                Dim PWD1 As String = DecryptData(PWD)
                Dim PWDKey1 As String = PWDKey.Replace(PWD, PWD1)
                SQLConnectionstring = SQLConnectionstring.Replace(PWDKey, PWDKey1)
            End If
        Catch ex As Exception
        End Try
        Return SQLConnectionstring
    End Function
End Class

