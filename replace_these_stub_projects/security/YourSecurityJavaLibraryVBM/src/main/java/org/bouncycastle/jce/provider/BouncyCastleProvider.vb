' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class BouncyCastleProvider
        Inherits Provider
        Public Shared f_info As String
        Public Shared f_PROVIDER_NAME As String

        Shared Sub New()
            BouncyCastleProvider.f_info = "BouncyCastle Security Provider v1.41"
            BouncyCastleProvider.f_PROVIDER_NAME = "BC"
        End Sub
    

        Public Sub New()
            MyBase.New(BouncyCastleProvider.f_PROVIDER_NAME, 1.41R, BouncyCastleProvider.f_info)
        
        End Sub
    

        Public Overloads Sub setParameter(ByVal parameterName As String, ByVal parameter As Object)
        End Sub
    End Class

End Namespace

