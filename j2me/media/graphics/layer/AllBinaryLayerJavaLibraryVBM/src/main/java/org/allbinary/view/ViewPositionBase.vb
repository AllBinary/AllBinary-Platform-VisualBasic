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

    Public Class ViewPositionBase
        Inherits GPoint
        Public Shared f_NULL_VIEW_POSITION As ViewPositionBase

        Shared Sub New()
            ViewPositionBase.f_NULL_VIEW_POSITION = New ViewPositionBase(0, 0, 0)
        End Sub
    

        Public Sub New(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
            MyBase.New(x, y, z)
        
        End Sub
    

        Public Overridable Overloads Function getX2() As Integer
        Return Me.getX()
        End Function
    

        Public Overridable Overloads Function getY2() As Integer
        Return Me.getY()
        End Function
    

        Public Overridable Overloads Function getZ2() As Integer
        Return Me.getZ()
        End Function
    

        Public Overridable Overloads Sub setAllbinaryLayer(ByVal allbinaryLayer As Object)
        End Sub
    End Class

End Namespace

