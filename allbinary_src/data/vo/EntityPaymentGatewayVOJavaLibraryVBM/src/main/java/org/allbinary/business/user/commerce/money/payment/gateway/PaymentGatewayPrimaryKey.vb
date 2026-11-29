' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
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

    Public Class PaymentGatewayPrimaryKey
        Implements Serializable
        Public f_storeName As String
        Public f_name As String
    

        Public Sub New(ByVal storeName As String, ByVal gatewayName As String)
        Me.setStoreName(storeName)
        Me.setName(gatewayName)
        End Sub
    

        Public Overridable Overloads Function getStoreName() As String
        Return Me.f_storeName
        End Function
    

        Public Overridable Overloads Sub setStoreName(ByVal storeName As String)
        Me.f_storeName = storeName
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("PaymentGatewayPrimaryKey")
        stringBuffer.append("StoreFront")
        stringBuffer.append(" =")
        stringBuffer.append(Me.getStoreName())
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append("PaymentGateway")
        stringBuffer.append("=")
        stringBuffer.append(Me.getName())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

