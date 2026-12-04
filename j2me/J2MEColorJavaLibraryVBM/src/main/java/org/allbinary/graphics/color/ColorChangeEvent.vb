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

    Public Class ColorChangeEvent
        Inherits AllBinaryEventObject
        Public f_basicColor As BasicColor

        Private Sub jfields_ColorChangeEvent()
            Me.f_basicColor = BasicColorFactory.getInstance().f_WHITE
        End Sub
    

        Public Sub New(ByVal anyType As Object)
            MyBase.New(anyType)
            Me.jfields_ColorChangeEvent()
        
        End Sub
    

        Public Overridable Overloads Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_basicColor = basicColor_
        End Sub
    

        Public Overridable Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
        End Function
    End Class

End Namespace

