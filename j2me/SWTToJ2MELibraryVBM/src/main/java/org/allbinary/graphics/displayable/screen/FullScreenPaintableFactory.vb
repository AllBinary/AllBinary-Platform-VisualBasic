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

    Public Class FullScreenPaintableFactory
        Public f_paintable As Paintable
        Public Shared f_instance As FullScreenPaintableFactory

        Shared Sub New()
            FullScreenPaintableFactory.f_instance = New FullScreenPaintableFactory()
        End Sub

        Public Sub New()
            Me.jfields_FullScreenPaintableFactory()
        End Sub

        Private Sub jfields_FullScreenPaintableFactory()
            Me.f_paintable = FullScreenPaintable.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As FullScreenPaintableFactory
        Return FullScreenPaintableFactory.f_instance
        End Function
    End Class

End Namespace

