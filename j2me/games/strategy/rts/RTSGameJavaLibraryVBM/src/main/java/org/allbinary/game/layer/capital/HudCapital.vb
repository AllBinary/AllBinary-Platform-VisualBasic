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

    Public Class HudCapital
        Inherits Capital
        Public f_capitalGraphic As NumberStringHud
    

        Public Sub New(ByVal moneyGraphic As NumberStringHud)
        Me.f_capitalGraphic = moneyGraphic
        End Sub
    

        Public Overloads Overrides Sub removeMoney(ByVal points As Integer)
        MyBase.removeMoney(points)
        Me.f_capitalGraphic.reduce(points)
        End Sub
    

        Public Overloads Overrides Function getTotalMoney() As Integer
        Return Me.f_capitalGraphic.[get]()
        End Function
    

        Public Overloads Overrides Sub addMoney(ByVal points As Integer)
        MyBase.addMoney(points)
        Me.f_capitalGraphic.add(points)
        End Sub
    End Class

End Namespace

