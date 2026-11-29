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

    Public Class GameKey
        Inherits Input
        Public Shared f_NULL_GAME_KEY As GameKey

        Shared Sub New()
            GameKey.f_NULL_GAME_KEY = New GameKey(-1, StringUtil.getInstance().f_NULL_STRING)
        End Sub
    

        Public Sub New(ByVal key As Integer, ByVal name As String)
            MyBase.New(key, name)
        
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append("GameKey ").append(MyBase.ToString()))
        End Function
    End Class

End Namespace

