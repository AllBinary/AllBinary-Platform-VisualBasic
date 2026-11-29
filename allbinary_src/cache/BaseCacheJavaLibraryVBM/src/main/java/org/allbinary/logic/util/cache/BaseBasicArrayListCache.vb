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

    Public Class BaseBasicArrayListCache
        Public f_list As BasicArrayList

        Public Sub New()
            Me.jfields_BaseBasicArrayListCache()
        End Sub

        Private Sub jfields_BaseBasicArrayListCache()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Function log() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("S: ")
        stringBuffer.appendint(Me.f_list.size())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

