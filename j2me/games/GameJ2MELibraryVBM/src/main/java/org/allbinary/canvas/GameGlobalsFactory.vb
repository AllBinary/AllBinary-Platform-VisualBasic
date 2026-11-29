' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class GameGlobalsFactory
        Public f_newCanvas As Boolean
        Public f_newDisplaybleTime As Long
        Public f_point As GPoint
        Public Shared f_instance As GameGlobalsFactory

        Shared Sub New()
            GameGlobalsFactory.f_instance = New GameGlobalsFactory()
        End Sub

        Public Sub New()
            Me.jfields_GameGlobalsFactory()
        End Sub

        Private Sub jfields_GameGlobalsFactory()
            Me.f_newCanvas = True
            Me.f_newDisplaybleTime = CLng(JInteger.f_MIN_VALUE)
            Me.f_point = PointFactory.getInstance().f_ZERO_ZERO
        End Sub
    

        Public Shared Overloads Function getInstance() As GameGlobalsFactory
        Return GameGlobalsFactory.f_instance
        End Function
    End Class

End Namespace

