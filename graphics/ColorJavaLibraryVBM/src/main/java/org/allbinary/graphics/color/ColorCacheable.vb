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

    Public Class ColorCacheable
        Implements CacheableInterface
        Public f_key As Object
        Public f_color As Color
    

        Public Sub New(ByVal key As Object)
        Me.f_key = key
        Me.f_color = New Color(JR.intValue((CObj(key))))
        End Sub
    

        Public Overridable Overloads Function getKey() As Object
        Return Me.f_key
        End Function
    

        Public Overridable Overloads Function getColor() As Color
        Return Me.f_color
        End Function
    

        Public Overridable Overloads Sub setColor(ByVal color_ As Color)
        Me.f_color = color_
        End Sub

        Private Function jimpl_CacheableInterface_getKey_1() As Object Implements CacheableInterface.getKey
            Return Me.getKey()
        End Function
    End Class

End Namespace

