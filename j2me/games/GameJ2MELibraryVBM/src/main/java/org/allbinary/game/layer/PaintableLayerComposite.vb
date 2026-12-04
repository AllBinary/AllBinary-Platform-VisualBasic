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

    Public Class PaintableLayerComposite
        Inherits Paintable
        Public f_paintableArray As Layer()
    

        Public Sub New(ByVal paintableArray As Layer())
        Me.f_paintableArray = paintableArray
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        If True Then
        Dim index As Integer = Me.f_paintableArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_paintableArray(index).paint(graphics_)
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub paintThreed(ByVal graphics_ As Graphics)
        Dim paintableInterface_ As PaintableInterface = Nothing
        If True Then
        Dim index As Integer = Me.f_paintableArray.Length
        Do While (JR.preDec(index)) >= 0
            paintableInterface_ = CType(Me.f_paintableArray(index), PaintableInterface)
            paintableInterface_.paintThreed(graphics_)
        jcontinue2:
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

