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

    Public Class FontDebugFactory
        Public Shared f_instance As FontDebugFactory

        Shared Sub New()
            FontDebugFactory.f_instance = New FontDebugFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As FontDebugFactory
        Return FontDebugFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub setFont(ByVal font_ As Font, ByVal graphics_ As Graphics)
        graphics_.setFont(font_)
        End Sub
    End Class

End Namespace

