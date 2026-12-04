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

    Public Class LongUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function fillIn(ByVal [end] As String) As String
        Dim frameStringBuffer As StringMaker = New StringMaker()
        If frameStringBuffer.length() < LongData.f_MAX_LONG_LENGTH Then
            Dim commonPhoneStrings_ As CommonPhoneStrings = CommonPhoneStrings.getInstance()
            Dim size As Integer = LongData.f_MAX_LONG_LENGTH - frameStringBuffer.length()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                frameStringBuffer.append(commonPhoneStrings_.f_ZERO)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        frameStringBuffer.append([end])
        Return JR.toString(frameStringBuffer)
        End Function
    End Class

End Namespace

