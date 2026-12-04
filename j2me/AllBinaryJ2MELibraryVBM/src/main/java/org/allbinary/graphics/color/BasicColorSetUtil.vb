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

    Public Class BasicColorSetUtil
        Public Shared f_instance As BasicColorSetUtil

        Shared Sub New()
            BasicColorSetUtil.f_instance = New BasicColorSetUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicColorSetUtil
        Return BasicColorSetUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub setBasicColorP(ByVal graphics_ As Graphics, ByVal basicColor_ As BasicColor)
        graphics_.setColor(basicColor_.intValue())
        End Sub
    

        Public Overridable Overloads Sub setBasicColorP3(ByVal graphics_ As Graphics, ByVal basicColor_ As BasicColor, ByVal value As Integer)
        graphics_.setColor(value)
        End Sub
    End Class

End Namespace

