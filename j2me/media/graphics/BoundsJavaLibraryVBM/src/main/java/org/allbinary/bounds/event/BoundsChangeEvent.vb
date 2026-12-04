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

    Public Class BoundsChangeEvent
        Inherits AllBinaryEventObject
    

        Public Sub New(ByVal rectangle_ As Rectangle)
            MyBase.New(rectangle_)
        
        End Sub
    

        Public Overridable Overloads Function getRectangle() As Rectangle
        Return CType(Me.getSource(), Rectangle)
        End Function
    End Class

End Namespace

