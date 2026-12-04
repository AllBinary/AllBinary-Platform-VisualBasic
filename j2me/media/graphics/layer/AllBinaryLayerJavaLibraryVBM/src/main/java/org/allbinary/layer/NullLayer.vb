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

    Public Class NullLayer
        Inherits Layer
        Public Shared f_instance As NullLayer

        Shared Sub New()
            NullLayer.f_instance = New NullLayer()
        End Sub
    

        Public Shared Overloads Function getInstance() As NullLayer
        Return NullLayer.f_instance
        End Function
    

        Public Sub New()
            MyBase.New(0, 0)
        
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        End Sub
    End Class

End Namespace

