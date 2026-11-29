' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class XmlRpcClient
        Implements XmlRpcHandler
        Public f_url As URL
    

        Public Sub New(ByVal url As String)
        Me.f_url = New URL(url)
        End Sub
    

        Public Overridable Overloads Function getURL() As URL
        Return Me.f_url
        End Function
    

        Public Overridable Overloads Sub setBasicAuthentication(ByVal user As String, ByVal password As String)
        End Sub
    

        Public Overridable Overloads Function execute(ByVal method As String, ByVal params As BasicArrayList) As Object
        Return NullUtil.getInstance().f_NULL_OBJECT
        End Function
    

        Public Overridable Overloads Function executeWithCrypt(ByVal method As String, ByVal params As BasicArrayList, ByVal cryptInterface As CryptInterface) As Object
        Return NullUtil.getInstance().f_NULL_OBJECT
        End Function

        Private Function jimpl_XmlRpcHandler_execute_1(ByVal jp0 As String, ByVal jp1 As BasicArrayList) As Object Implements XmlRpcHandler.execute
            Return Me.execute(jp0, jp1)
        End Function

        Private Function jimpl_XmlRpcHandler_execute_2(ByVal jp0 As String, ByVal jp1 As Vector) As Object Implements XmlRpcHandler.execute
            Return Me.execute(jp0, jp1)
        End Function
    End Class

End Namespace

