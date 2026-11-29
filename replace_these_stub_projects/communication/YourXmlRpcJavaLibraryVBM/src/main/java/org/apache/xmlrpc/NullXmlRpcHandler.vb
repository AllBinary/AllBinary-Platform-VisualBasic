' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot 
'   
Namespace AllBinary

    Public Class NullXmlRpcHandler
        Implements XmlRpcHandler
        Public Shared f_NULL_XML_RPC_HANDLER As NullXmlRpcHandler

        Shared Sub New()
            NullXmlRpcHandler.f_NULL_XML_RPC_HANDLER = New NullXmlRpcHandler()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function execute(ByVal method As String, ByVal params As BasicArrayList) As Object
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

