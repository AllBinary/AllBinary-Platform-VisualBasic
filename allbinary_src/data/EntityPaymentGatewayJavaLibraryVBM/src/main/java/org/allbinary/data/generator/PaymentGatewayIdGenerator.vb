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

    Public Class PaymentGatewayIdGenerator
        Inherits UniqueIdGenerator
        Public f_IDFILE As String

        Private Sub jfields_PaymentGatewayIdGenerator()
            Me.f_IDFILE = "paymentgatewayId"
        End Sub
    

        Public Sub New()
            Me.jfields_PaymentGatewayIdGenerator()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(URLGLOBALS.getMainPath())
        stringBuffer.append(PATH_GLOBALS.getInstance().f_INIT_PATH)
        stringBuffer.append(Me.f_IDFILE)
        stringBuffer.append(UniqueIdGenerator.f_EXT)
        MyBase.setFile(JR.toString(stringBuffer), Me.f_IDFILE)
        End Sub
    End Class

End Namespace

