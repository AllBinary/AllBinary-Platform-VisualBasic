' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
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

    Public Class Capital
        Public f_value As Integer
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getTotalMoney() As Integer
        Return Me.f_value
        End Function
    

        Public Overridable Overloads Sub removeMoney(ByVal points As Integer)
        Me.f_value = Me.f_value - points
        End Sub
    

        Public Overridable Overloads Sub addMoney(ByVal points As Integer)
        Me.f_value = Me.f_value + points
        End Sub
    End Class

End Namespace

