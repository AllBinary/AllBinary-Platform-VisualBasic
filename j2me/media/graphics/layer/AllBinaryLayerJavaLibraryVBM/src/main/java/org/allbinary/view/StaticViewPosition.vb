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

    Public Class StaticViewPosition
        Inherits ViewPosition
    

        Public Sub New(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
            MyBase.New(x, y, z)
        
        End Sub
    

        Public Overloads Overrides Function getX() As Integer
        Return Me.getRawX()
        End Function
    

        Public Overloads Overrides Function getY() As Integer
        Return Me.getRawY()
        End Function
    

        Public Overloads Overrides Function getZ() As Integer
        Return Me.getRawZ()
        End Function
    End Class

End Namespace

